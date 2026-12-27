#!/bin/bash
set -eu
cd -- "$(dirname -- "$0")"
/usr/bin/python3 patch.py restore "$@"
