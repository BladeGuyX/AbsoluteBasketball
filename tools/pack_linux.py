"""Empacota Build/linux em dist/AbsoluteBasketball-linux.tar.gz (pasta AbsoluteBasketball/ na raiz).

O .zip feito no Windows perde a permissão de execução dos arquivos; o .tar.gz guarda (0755 no executável,
no lançador .sh e nas bibliotecas .so). Uso: python tools/pack_linux.py [pasta_build] [saida.tar.gz]
"""
import os
import sys
import tarfile

src = sys.argv[1] if len(sys.argv) > 1 else os.path.join("Build", "linux")
out = sys.argv[2] if len(sys.argv) > 2 else os.path.join("dist", "AbsoluteBasketball-linux.tar.gz")
SKIP = {"tuning.json", "tuning.old.json", "tuning.defaults.json", ".gdignore"}
EXEC = (".x86_64", ".sh", ".so")

if not os.path.isfile(os.path.join(src, "AbsoluteBasketball.x86_64")):
    sys.exit(f"faltando {src}/AbsoluteBasketball.x86_64 (rode o tools\build.ps1)")
os.makedirs(os.path.dirname(out) or ".", exist_ok=True)


def fix(ti: tarfile.TarInfo):
    name = os.path.basename(ti.name)
    if ti.isfile() and name in SKIP and ti.name.count("/") == 1:
        return None
    ti.uid = ti.gid = 0
    ti.uname = ti.gname = ""
    if ti.isdir():
        ti.mode = 0o755
    elif name.endswith(EXEC) or ".so." in name:
        ti.mode = 0o755
    else:
        ti.mode = 0o644
    return ti


with tarfile.open(out, "w:gz", compresslevel=9) as tar:
    tar.add(src, arcname="AbsoluteBasketball", filter=fix)
print(f"tar.gz: {os.path.getsize(out) / 1048576:.1f} MB -> {out}")
