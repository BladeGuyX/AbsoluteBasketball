# Publica uma versão nova no GitHub (os amigos recebem pelo botão "Atualizar" do menu).
# Uso:  powershell -ExecutionPolicy Bypass -File tools\release.ps1 [-Notes "o que mudou"] [-SkipBuild]
#
# 1. Lê a versão de Scripts\Core\GameVersion.cs (Number) -> tag "v<Number>". Suba o número antes de publicar.
# 2. Roda o tools\build.ps1 (compila, testa, exporta), a menos que -SkipBuild.
# 3. Compacta Build\ (sem tuning.json) em dist\AbsoluteBasketball-windows.zip e Build\linux em dist\AbsoluteBasketball-linux.tar.gz.
# 4. git push e cria a release com os dois pacotes (gh release create).
param([string]$Notes = "", [switch]$SkipBuild)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$m = Select-String -Path "Scripts\Core\GameVersion.cs" -Pattern 'Number = "([^"]+)"'
if (-not $m) { throw "versão não encontrada em GameVersion.cs" }
$ver = $m.Matches[0].Groups[1].Value
$tag = "v$ver"
Write-Host "== release $tag" -ForegroundColor Cyan

$prev = $ErrorActionPreference; $ErrorActionPreference = "Continue"
gh release view $tag *> $null
$exists = $LASTEXITCODE -eq 0
$ErrorActionPreference = $prev
if ($exists) { throw "a release $tag já existe — suba GameVersion.Number antes de publicar" }

if (-not $SkipBuild) {
    & powershell -ExecutionPolicy Bypass -File tools\build.ps1
    if ($LASTEXITCODE -ne 0) { throw "build falhou" }
}
if (-not (Test-Path "Build\AbsoluteBasketball.exe")) { throw "Build\AbsoluteBasketball.exe não existe" }

New-Item -ItemType Directory -Force dist | Out-Null
$zip = "dist\AbsoluteBasketball-windows.zip"
if (Test-Path $zip) { Remove-Item $zip }
$items = Get-ChildItem Build -Force | Where-Object { $_.Name -notin @("tuning.json", "tuning.old.json", "tuning.defaults.json", ".gdignore", "linux") }
Compress-Archive -Path $items.FullName -DestinationPath $zip -CompressionLevel Optimal
Write-Host ("zip: {0:0.0} MB" -f ((Get-Item $zip).Length / 1MB))

# Linux: .tar.gz (guarda a permissão de execução, que o .zip do Windows perde)
if (-not (Test-Path "Build\linux\AbsoluteBasketball.x86_64")) { throw "Build\linux\AbsoluteBasketball.x86_64 não existe" }
$tgz = "dist\AbsoluteBasketball-linux.tar.gz"
if (Test-Path $tgz) { Remove-Item $tgz }
python tools\pack_linux.py Build\linux $tgz
if ($LASTEXITCODE -ne 0) { throw "pacote linux falhou" }

if (-not $Notes) { $Notes = "Absolute Basketball $tag. Quem já tem o jogo: menu principal -> Atualizar." }
$Notes += "`n`nPrimeira vez — Windows: baixe AbsoluteBasketball-windows.zip, extraia e abra AbsoluteBasketball.exe. Linux: baixe AbsoluteBasketball-linux.tar.gz, extraia (tar -xzf AbsoluteBasketball-linux.tar.gz) e rode AbsoluteBasketball/AbsoluteBasketball.sh. Para jogar online pela Steam, deixe a Steam aberta."
git push origin HEAD
if ($LASTEXITCODE -ne 0) { throw "git push falhou" }
gh release create $tag $zip $tgz --title "Absolute Basketball $tag" --notes $Notes --target (git rev-parse HEAD)
if ($LASTEXITCODE -ne 0) { throw "gh release create falhou" }
Write-Host "Publicado: https://github.com/BladeGuyX/AbsoluteBasketball/releases/tag/$tag" -ForegroundColor Green
