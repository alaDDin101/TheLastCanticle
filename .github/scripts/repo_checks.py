"""Lightweight repo checks. Run from anywhere inside the repo: python3 repo_checks.py [meta|size]"""
import os
import subprocess
import sys

MAX_BYTES = 25 * 1024 * 1024


def git(*args):
    return subprocess.run(["git", *args], check=True, capture_output=True).stdout.decode("utf-8")


def repo_files():
    # Tracked files plus new, non-ignored files, so local runs match CI.
    listed = git("ls-files", "-z", "--cached", "--others", "--exclude-standard").split("\0")
    return sorted({f for f in listed if f and os.path.isfile(f)})


def check_meta(files):
    paths = set()
    for f in files:
        if f.startswith("Assets/"):
            parts = f.split("/")
            paths.update("/".join(parts[:i]) for i in range(2, len(parts) + 1))
    if not paths:
        return ["No files found under Assets/"]

    errors = []
    for p in sorted(paths):
        if p.endswith(".meta"):
            if p[: -len(".meta")] not in paths:
                errors.append(f"Orphan .meta (no sibling file or folder): {p}")
        elif p + ".meta" not in paths:
            errors.append(f"Missing .meta: {p}")
    return errors


def check_size(files):
    return [f"Over 25 MB ({os.path.getsize(f)} bytes): {f}"
            for f in files if os.path.getsize(f) > MAX_BYTES]


def main():
    checks = {"meta": check_meta, "size": check_size}
    selected = sys.argv[1:] or list(checks)
    os.chdir(git("rev-parse", "--show-toplevel").strip())
    files = repo_files()
    failed = False
    for name in selected:
        errors = checks[name](files)
        for e in errors:
            print(e)
        print(f"{name}: {'FAIL' if errors else 'OK'} ({len(errors)} problem(s))")
        failed = failed or bool(errors)
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
