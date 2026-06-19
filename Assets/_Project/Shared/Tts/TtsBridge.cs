using System.Diagnostics;
using System.IO;
using System.Threading;
using UnityEngine;

namespace CoachChess.Tts
{
    public class TtsBridge : MonoBehaviour
    {
        static TtsBridge _instance;
        public static TtsBridge Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<TtsBridge>();
                    if (_instance == null)
                    {
                        var go = new GameObject("TtsBridge (auto)");
                        _instance = go.AddComponent<TtsBridge>();
                    }
                }
                return _instance;
            }
        }

        [SerializeField] string voiceCulture = "fr-FR";
        [SerializeField] int rate = 0;
        [SerializeField] int volume = 90;

        Process _current;

        void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Speak(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            new Thread(() => RunPiperOrFallback(text)) { IsBackground = true }.Start();
        }

        void RunPiperOrFallback(string text)
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string piperExe = Path.Combine(projectRoot, "Tools", "piper", "piper", "piper.exe");
            string voiceModel = Path.Combine(projectRoot, "Tools", "piper", "piper", "fr_FR-siwis-medium.onnx");

            if (File.Exists(piperExe) && File.Exists(voiceModel))
                RunPiper(text, piperExe, voiceModel);
            else
                RunSapi(text);
        }

        void RunPiper(string text, string piperExe, string voiceModel)
        {
            string wavPath = Path.Combine(Path.GetTempPath(), $"coach_tts_{System.Guid.NewGuid():N}.wav");
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = piperExe,
                    Arguments = $"--model \"{voiceModel}\" --output_file \"{wavPath}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardInput = true,
                    RedirectStandardError = true,
                    WorkingDirectory = Path.GetDirectoryName(piperExe),
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                Stop();
                _current = Process.Start(psi);
                _current.StandardInput.WriteLine(text);
                _current.StandardInput.Close();
                _current.WaitForExit();

                if (!File.Exists(wavPath))
                {
                    UnityEngine.Debug.LogWarning("[TTS] Piper produced no wav, falling back to SAPI");
                    RunSapi(text);
                    return;
                }

                PlayWavBlocking(wavPath);
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogWarning($"[TTS] Piper failed: {e.Message}");
                RunSapi(text);
            }
            finally
            {
                try { if (File.Exists(wavPath)) File.Delete(wavPath); } catch { }
            }
        }

        void PlayWavBlocking(string wavPath)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -NonInteractive -Command \"(New-Object Media.SoundPlayer '{wavPath}').PlaySync()\"",
                CreateNoWindow = true,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            using var proc = Process.Start(psi);
            proc?.WaitForExit();
        }

        public void Stop()
        {
            try
            {
                if (_current != null && !_current.HasExited) _current.Kill();
            }
            catch { }
            _current = null;
        }

        void RunSapi(string text)
        {
            string textFile = Path.Combine(Path.GetTempPath(), "coach_tts.txt");
            string scriptFile = Path.Combine(Path.GetTempPath(), "coach_tts.ps1");

            try
            {
                File.WriteAllText(textFile, text, new System.Text.UTF8Encoding(false));

                string script =
                    "Add-Type -AssemblyName System.Speech\n" +
                    $"$txt = Get-Content -Raw -Encoding UTF8 '{textFile}'\n" +
                    "$s = New-Object System.Speech.Synthesis.SpeechSynthesizer\n" +
                    "$s.SetOutputToDefaultAudioDevice()\n" +
                    "$voices = $s.GetInstalledVoices() | Where-Object { $_.Enabled }\n" +
                    "Write-Host \"Voices available: $($voices.Count)\"\n" +
                    "foreach ($v in $voices) { Write-Host (\"  - \" + $v.VoiceInfo.Name + \" / \" + $v.VoiceInfo.Culture) }\n" +
                    $"$frVoice = $voices | Where-Object {{ $_.VoiceInfo.Culture.Name -like '{voiceCulture}*' }} | Select-Object -First 1\n" +
                    "if ($frVoice) { $s.SelectVoice($frVoice.VoiceInfo.Name); Write-Host \"Selected FR voice: $($frVoice.VoiceInfo.Name)\" }\n" +
                    "else { Write-Host \"No FR voice, using default\" }\n" +
                    $"$s.Rate = {rate}\n" +
                    $"$s.Volume = {volume}\n" +
                    "Write-Host (\"Speaking: \" + $txt)\n" +
                    "$s.Speak($txt)\n" +
                    "$s.Dispose()\n" +
                    "Write-Host \"Done\"\n";

                File.WriteAllText(scriptFile, script, new System.Text.UTF8Encoding(false));

                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{scriptFile}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                Stop();
                _current = Process.Start(psi);
                string stdout = _current.StandardOutput.ReadToEnd();
                string stderr = _current.StandardError.ReadToEnd();
                _current.WaitForExit();

                if (!string.IsNullOrEmpty(stdout)) UnityEngine.Debug.Log($"[TTS] {stdout.Trim()}");
                if (!string.IsNullOrEmpty(stderr)) UnityEngine.Debug.LogWarning($"[TTS][err] {stderr.Trim()}");
                if (_current.ExitCode != 0) UnityEngine.Debug.LogWarning($"[TTS] PowerShell exit code {_current.ExitCode}");
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogWarning($"[TTS] Failed: {e.Message}");
            }
        }

        void OnApplicationQuit() => Stop();
    }
}
