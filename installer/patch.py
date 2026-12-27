import argparse
import fcntl
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

PACKAGE = Path(__file__).resolve().parent / "payload"
DEFAULT_GAME = Path.home() / "Library/Application Support/Steam/steamapps/common/Milki Delivery"
LIBRARIES = ("Assembly-CSharp.dll", "Unity.TextMeshPro.dll")
PLUGIN = "MilkiChinese.dll"


def digest(path):
    if not path.is_file():
        return None
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest() if hasattr(
            hashlib, "file_digest"
        ) else hashlib.sha256(stream.read()).hexdigest()


def replace_file(source, dest):
    with tempfile.TemporaryDirectory(prefix=".milki-", dir=dest.parent) as temporary:
        temp = Path(temporary) / dest.name
        shutil.copy2(source, temp)
        os.replace(temp, dest)


def update(action, root):
    manifest = json.loads((PACKAGE / "manifest.json").read_text())
    data = root / "Contents/Resources/Data"
    managed = data / "Managed"
    files = manifest["files"]
    backup = root.parent / f".{root.name}.zh-backup"
    resources = data / "MilkiChinese"
    plugin = managed / PLUGIN
    if not managed.is_dir():
        raise ValueError(f"找不到 Steam 游戏的 Managed 目录：{managed}")
    game = root / "Contents/MacOS/MilkiDelivery"
    active = subprocess.check_output(["/bin/ps", "-ax", "-o", "comm="], text=True)
    if any(Path(line.strip()).name == game.name for line in active.splitlines()):
        raise ValueError("请退出《哞琪牛奶屋》，再运行补丁。")

    with (root.parent / f".{root.name}.zh.lock").open("a") as lock:
        fcntl.flock(lock, fcntl.LOCK_EX)
        for name in LIBRARIES:
            original = files[name]["original"]
            patched = files[name]["patched"]
            current = digest(managed / name)
            saved = digest(backup / name)
            if current not in (original, patched):
                raise ValueError(f"{name} 与已验证的 Build 27170940 不匹配。")
            if saved not in (None, original) or (current == patched and saved != original):
                raise ValueError(f"{name} 的原版备份缺失或损坏。")
        if digest(plugin) not in (None, manifest["payload"][PLUGIN]):
            raise ValueError(f"游戏内已有另一份 {PLUGIN}。")
        resource_files = {name: sha for name, sha in manifest["payload"].items() if "/" in name or name == "translations.tsv"}
        if resources.exists():
            if not resources.is_dir() or resources.is_symlink():
                raise ValueError(f"资源目录已被占用：{resources}")
            existing = {p.relative_to(resources).as_posix(): digest(p)
                        for p in resources.rglob("*") if not p.is_dir()}
            if existing != resource_files:
                raise ValueError(f"资源目录与本补丁不一致：{resources}")
        if action == "restore":
            for name in LIBRARIES:
                if digest(managed / name) == files[name]["patched"]:
                    replace_file(backup / name, managed / name)
            plugin.unlink(missing_ok=True)
            if resources.exists():
                shutil.rmtree(resources)
            print("英文原版已恢复。原文件备份保留在 Steam 库。")
            return

        for name, expected in manifest["payload"].items():
            if digest(PACKAGE / name) != expected:
                raise ValueError(f"补丁包内的文件缺失或损坏：{name}")
        backup.mkdir(exist_ok=True)
        for name in LIBRARIES:
            if not (backup / name).exists():
                replace_file(managed / name, backup / name)
        with tempfile.TemporaryDirectory(prefix=".milki-stage-", dir=data) as temporary:
            stage = Path(temporary)
            for name in LIBRARIES:
                subprocess.run([
                    "/usr/bin/bspatch", str(backup / name), str(stage / name),
                    str(PACKAGE / (name + ".bsdiff")),
                ], check=True)
                if digest(stage / name) != files[name]["patched"]:
                    raise ValueError(f"生成的 {name} 未通过校验。")
                shutil.copymode(backup / name, stage / name)
            if not resources.exists():
                staged_resources = stage / "resources"
                for name in resource_files:
                    destination = staged_resources / name
                    destination.parent.mkdir(parents=True, exist_ok=True)
                    shutil.copy2(PACKAGE / name, destination)
                os.replace(staged_resources, resources)
            replace_file(PACKAGE / PLUGIN, plugin)
            for name in LIBRARIES:
                os.replace(stage / name, managed / name)
        print("简中补丁已安装。请从 Steam 启动游戏。")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("action", choices=("install", "restore"))
    parser.add_argument("game", type=Path, nargs="?", default=DEFAULT_GAME)
    arguments = parser.parse_args()
    try:
        update(arguments.action, arguments.game.expanduser().resolve())
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        print(f"操作未完成：{error}", file=sys.stderr)
        sys.exit(1)
