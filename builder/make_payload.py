import argparse

import bsdiff4
import hashlib
import json
from pathlib import Path
import shutil

parser = argparse.ArgumentParser(description="Generate Mac binary diffs and the installer manifest.")
parser.add_argument("original", type=Path)
parser.add_argument("patched", type=Path)
parser.add_argument("payload", type=Path)
args = parser.parse_args()
original, patched, payload = args.original, args.patched, args.payload

if not (payload / "translations.tsv").is_file() or not (
    payload / "fonts/XiaolaiSC-Regular.ttf"
).is_file() or not (payload / "fonts/OFL.txt").is_file():
    parser.error("payload must contain translations.tsv, fonts/XiaolaiSC-Regular.ttf and fonts/OFL.txt")

translation_file = payload / "translations.tsv"
extra = Path(__file__).with_name("extra-translations.tsv").read_text(encoding="utf-8").splitlines()
existing = translation_file.read_text(encoding="utf-8-sig").splitlines()
keys = {line.split("\t", 1)[0] for line in existing}
missing = [line for line in extra if line.split("\t", 1)[0] not in keys]
if missing:
    with translation_file.open("ab") as stream:
        if not translation_file.read_bytes().endswith(b"\n"):
            stream.write(b"\r\n")
        stream.write(("\r\n".join(missing) + "\r\n").encode("utf-8"))

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def compare(name):
    a, b = original / name, patched / name
    delta = payload / (name + ".bsdiff")
    bsdiff4.file_diff(str(a), str(b), str(delta))
    assert bsdiff4.patch(a.read_bytes(), delta.read_bytes()) == b.read_bytes()
    return {"original": sha(a), "patched": sha(b)}

files = {name: compare(name) for name in ("Assembly-CSharp.dll", "Unity.TextMeshPro.dll")}
shutil.copyfile(patched / "MilkiChinese.dll", payload / "MilkiChinese.dll")
manifest = {"files": files, "payload": {
    str(path.relative_to(payload)): sha(path)
    for path in sorted(payload.rglob("*")) if path.is_file() and path.name != "manifest.json"
}}
(payload / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")
