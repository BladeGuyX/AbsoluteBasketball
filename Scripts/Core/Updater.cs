using System;
using System.IO;
using System.Text.Json;
using Godot;

namespace AB;

/// <summary>
/// Atualização automática pelas Releases do GitHub (repositório público).
/// - Ao abrir o menu: consulta a última release; se a tag for mais nova que <see cref="GameVersion.Number"/>, o botão
///   "Atualizar" do menu avisa.
/// - Ao clicar: baixa o pacote da release do sistema atual para user:// (Windows: .zip; Linux: .tar.gz), escreve um
///   script (PowerShell no Windows, sh no Linux) que espera o jogo fechar, extrai por cima da pasta do executável
///   (guardando o tuning.json antigo como tuning.old.json, para os valores novos valerem) e abre o jogo de novo.
///   Só instala na build exportada (rodando pela Godot apenas verifica).
/// </summary>
public partial class Updater : Node
{
    public const string Repo = "BladeGuyX/AbsoluteBasketball";
    public const string WindowsAsset = "AbsoluteBasketball-windows.zip";
    public const string LinuxAsset = "AbsoluteBasketball-linux.tar.gz";
    static bool IsLinux => OS.GetName() is "Linux" or "FreeBSD";
    /// <summary>O pacote da release que serve para este sistema.</summary>
    public static string AssetName => IsLinux ? LinuxAsset : WindowsAsset;

    public enum St { Idle, Checking, UpToDate, Available, Downloading, Installing, Failed }

    public static Updater I { get; private set; }
    public St State { get; private set; } = St.Idle;
    public string Latest { get; private set; }
    public string Error { get; private set; }
    public float Progress { get; private set; }
    public event Action Changed;

    /// <summary>Só a build exportada (Windows ou Linux) se substitui; pela Godot apenas verifica.</summary>
    public static bool CanInstall => OS.HasFeature("template") && (OS.GetName() == "Windows" || IsLinux);

    HttpRequest _http;
    bool _downloading;
    string _assetUrl;
    long _assetSize;
    string ZipPath => ProjectSettings.GlobalizePath(IsLinux ? "user://update.tar.gz" : "user://update.zip");

    public override void _Ready()
    {
        I = this;
        ProcessMode = ProcessModeEnum.Always;
        _http = new HttpRequest { Timeout = 30, MaxRedirects = 8, UseThreads = true };
        AddChild(_http);
        _http.RequestCompleted += OnCompleted;
    }

    public override void _ExitTree() { if (I == this) I = null; }

    public override void _Process(double delta)
    {
        if (State != St.Downloading || _assetSize <= 0) return;
        float p = Mathf.Clamp((float)_http.GetDownloadedBytes() / _assetSize, 0, 1);
        if (Mathf.Abs(p - Progress) >= 0.01f) { Progress = p; Changed?.Invoke(); }
    }

    /// <summary>Teste automático (--update-test): instala sozinho e a cópia reaberta só imprime a versão e fecha.</summary>
    public bool Auto;

    void Set(St s, string err = null)
    {
        State = s;
        Error = err;
        Changed?.Invoke();
        if (!Auto) return;
        GD.Print($"[UPDATE-TEST] estado={s} atual=v{GameVersion.Number} última=v{Latest} {err}");
        if (s == St.Available && !CanInstall) GameRoot.QuitClean(this, 1);
        else if (s == St.Available) Callable.From(Activate).CallDeferred();
        else if (s is St.UpToDate or St.Failed) GameRoot.QuitClean(this, s == St.Failed ? 1 : 0);
    }

    public bool Busy => State is St.Checking or St.Downloading or St.Installing;

    /// <summary>Consulta a última release no GitHub.</summary>
    public void Check()
    {
        if (Busy) return;
        _downloading = false;
        Set(St.Checking);
        var err = _http.Request($"https://api.github.com/repos/{Repo}/releases/latest",
            new[] { "User-Agent: AbsoluteBasketball-Updater", "Accept: application/vnd.github+json" });
        if (err != Godot.Error.Ok) Set(St.Failed, $"sem conexão ({err})");
    }

    /// <summary>Botão do menu: verifica; se já tem versão nova, baixa e instala.</summary>
    public void Activate()
    {
        if (Busy) return;
        if (State == St.Available && CanInstall) Download();
        else Check();
    }

    void Download()
    {
        _downloading = true;
        Progress = 0;
        if (File.Exists(ZipPath)) File.Delete(ZipPath);
        _http.DownloadFile = ZipPath;
        Set(St.Downloading);
        var err = _http.Request(_assetUrl, new[] { "User-Agent: AbsoluteBasketball-Updater", "Accept: application/octet-stream" });
        if (err != Godot.Error.Ok) { _http.DownloadFile = ""; Set(St.Failed, $"não deu para baixar ({err})"); }
    }

    void OnCompleted(long result, long code, string[] headers, byte[] body)
    {
        if (_downloading)
        {
            _downloading = false;
            _http.DownloadFile = "";
            long size = File.Exists(ZipPath) ? new FileInfo(ZipPath).Length : 0;
            if (result != (long)HttpRequest.Result.Success || code != 200 || size == 0 || (_assetSize > 0 && size != _assetSize))
            {
                Set(St.Failed, $"download incompleto (HTTP {code}, {size / 1048576f:0.0} MB)");
                return;
            }
            Install();
            return;
        }

        if (result != (long)HttpRequest.Result.Success) { Set(St.Failed, "sem conexão com o GitHub"); return; }
        if (code == 404) { Set(St.UpToDate); return; } // ainda não há nenhuma release
        if (code != 200) { Set(St.Failed, $"GitHub respondeu {code}"); return; }
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            Latest = root.GetProperty("tag_name").GetString()?.TrimStart('v', 'V');
            _assetUrl = null;
            foreach (var a in root.GetProperty("assets").EnumerateArray())
                if (a.GetProperty("name").GetString() == AssetName)
                {
                    _assetUrl = a.GetProperty("browser_download_url").GetString();
                    _assetSize = a.GetProperty("size").GetInt64();
                }
            if (!IsNewer(Latest, GameVersion.Number)) { Set(St.UpToDate); return; }
            if (_assetUrl == null) { Set(St.Failed, $"a v{Latest} não tem o arquivo {AssetName}"); return; }
            GD.Print($"[UPDATE] versão nova: v{Latest} ({_assetSize / 1048576f:0.0} MB)");
            Set(St.Available);
        }
        catch (Exception e) { Set(St.Failed, "resposta inválida do GitHub: " + e.Message); }
    }

    /// <summary>"0.13" &gt; "0.12"? Compara número a número (0.10 &gt; 0.9).</summary>
    public static bool IsNewer(string latest, string current)
    {
        static int[] P(string s) => Array.ConvertAll((s ?? "0").Split('.'),
            x => int.TryParse(new string(System.Linq.Enumerable.ToArray(System.Linq.Enumerable.TakeWhile(x, char.IsDigit))), out var n) ? n : 0);
        var a = P(latest); var b = P(current);
        for (int i = 0; i < Math.Max(a.Length, b.Length); i++)
        {
            int x = i < a.Length ? a[i] : 0, y = i < b.Length ? b[i] : 0;
            if (x != y) return x > y;
        }
        return false;
    }

    void Install()
    {
        Set(St.Installing);
        try
        {
            string exe = OS.GetExecutablePath();
            string dir = Path.GetDirectoryName(exe);
            int pid = OS.GetProcessId();
            GD.Print($"[UPDATE] instalando v{Latest} em {dir}");
            if (IsLinux) { InstallLinux(exe, dir, pid); return; }
            string script = ProjectSettings.GlobalizePath("user://update.ps1");
            File.WriteAllText(script, Script, new System.Text.UTF8Encoding(true));
            // Nunca passar argumento vazio: a Godot não põe aspas em "" e ele some da linha de comando — o PowerShell
            // via "-ExeArgs" sem valor, dava erro e fechava sem instalar nada (bug da v0.12 à v0.29).
            var args = new System.Collections.Generic.List<string>
            {
                "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", script,
                "-ProcId", pid.ToString(), "-Zip", ZipPath, "-Dir", dir, "-Exe", exe,
            };
            if (!string.IsNullOrEmpty(Latest)) { args.Add("-Version"); args.Add(Latest); }
            if (Auto) { args.Add("-ExeArgs"); args.Add("--print-version"); }
            int child = OS.CreateProcess("powershell.exe", args.ToArray());
            if (child <= 0) { Set(St.Failed, "não consegui iniciar o instalador"); return; }
            GameRoot.QuitClean(this);
        }
        catch (Exception e) { Set(St.Failed, e.Message); }
    }

    /// <summary>Linux: o mesmo instalador em sh (tar e kill estão em toda distribuição).</summary>
    void InstallLinux(string exe, string dir, int pid)
    {
        string script = ProjectSettings.GlobalizePath("user://update.sh");
        // o .cs pode ter fim de linha CRLF; o sh do Linux não aceita \r
        File.WriteAllText(script, ScriptSh.Replace("\r", ""), new System.Text.UTF8Encoding(false));
        var args = new System.Collections.Generic.List<string> { script, pid.ToString(), ZipPath, dir, exe, Latest ?? "?" };
        if (Auto) args.Add("--print-version");
        int child = OS.CreateProcess("/bin/sh", args.ToArray());
        if (child <= 0) { Set(St.Failed, "não consegui iniciar o instalador"); return; }
        GameRoot.QuitClean(this);
    }

    /// <summary>Instalador do Linux: $1 = pid do jogo, $2 = .tar.gz, $3 = pasta, $4 = executável, $5 = versão, $6 = args.
    /// O .tar.gz tem a pasta AbsoluteBasketball/ na raiz (por isso o --strip-components=1).</summary>
    const string ScriptSh = """
#!/bin/sh
PID="$1"; ARC="$2"; DIR="$3"; EXE="$4"; VER="$5"; EXTRA="$6"
LOG="${TMPDIR:-/tmp}/AbsoluteBasketball-update.log"
i=0
while kill -0 "$PID" 2>/dev/null && [ $i -lt 120 ]; do sleep 0.5; i=$((i+1)); done
sleep 1
[ -f "$DIR/tuning.json" ] && mv -f "$DIR/tuning.json" "$DIR/tuning.old.json"
if tar -xzf "$ARC" -C "$DIR" --strip-components=1; then
    echo "OK v$VER $(date)" > "$LOG"
    rm -f "$ARC"
else
    echo "ERRO $(date): falhou ao extrair $ARC" > "$LOG"
fi
chmod +x "$EXE" "$DIR/AbsoluteBasketball.sh" 2>/dev/null
cd "$DIR" || exit 1
if [ -n "$EXTRA" ]; then nohup "$EXE" -- "$EXTRA" >/dev/null 2>&1 &
else nohup "$EXE" >/dev/null 2>&1 &
fi
""";

    /// <summary>Instalador: espera o jogo fechar, extrai por cima, guarda o tuning.json antigo e reabre o jogo.</summary>
    const string Script = """
param([int]$ProcId, [string]$Zip, [string]$Dir, [string]$Exe, [string]$Version, [string]$ExeArgs = "")
$Host.UI.RawUI.WindowTitle = "Absolute Basketball - atualizando"
$log = Join-Path $env:TEMP "AbsoluteBasketball-update.log"
Write-Host "Atualizando Absolute Basketball para a v$Version..." -ForegroundColor Cyan
try {
    Wait-Process -Id $ProcId -Timeout 60 -ErrorAction SilentlyContinue
    Start-Sleep -Milliseconds 700
    $tmp = Join-Path $env:TEMP ("ab_update_" + [guid]::NewGuid().ToString("N"))
    Write-Host "Extraindo..."
    Expand-Archive -LiteralPath $Zip -DestinationPath $tmp -Force
    $tj = Join-Path $Dir "tuning.json"
    if (Test-Path $tj) { Move-Item $tj (Join-Path $Dir "tuning.old.json") -Force }
    Write-Host "Copiando arquivos..."
    $ok = $false
    for ($i = 0; $i -lt 10 -and -not $ok; $i++) {
        try { Copy-Item -Path (Join-Path $tmp "*") -Destination $Dir -Recurse -Force -ErrorAction Stop; $ok = $true }
        catch { Start-Sleep -Seconds 1 }
    }
    if (-not $ok) { throw "nao consegui substituir os arquivos (o jogo ainda esta aberto?)" }
    Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item $Zip -Force -ErrorAction SilentlyContinue
    "OK v$Version $(Get-Date)" | Out-File $log
    Write-Host "Pronto! Abrindo o jogo." -ForegroundColor Green
} catch {
    "ERRO $(Get-Date): $_" | Out-File $log
    Write-Host "Erro na atualizacao: $_" -ForegroundColor Red
    Write-Host "Baixe manualmente em https://github.com/BladeGuyX/AbsoluteBasketball/releases"
    Start-Sleep -Seconds 8
}
if ($ExeArgs) { Start-Process -FilePath $Exe -WorkingDirectory $Dir -ArgumentList @("--", $ExeArgs) }
else { Start-Process -FilePath $Exe -WorkingDirectory $Dir }
""";
}
