using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public class TextToSpeechService : IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;

        public event EventHandler<string>? StatusChanged;

        public TextToSpeechService()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SetOutputToDefaultAudioDevice();
            _synthesizer.SpeakCompleted += (s, e) =>
            {
                StatusChanged?.Invoke(this, e.Cancelled ? "Okuma durduruldu." : "Okuma tamamlandı.");
            };
        }

        public List<string> GetInstalledVoices()
        {
            return _synthesizer.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }

        public void SelectVoice(string voiceName)
        {
            if (!string.IsNullOrWhiteSpace(voiceName))
            {
                _synthesizer.SelectVoice(voiceName);
            }
        }

        public void SpeakAsync(string text, int rate, int volume)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Seslendirilecek metin boş olamaz.");

            Stop();
            _synthesizer.Rate = Math.Clamp(rate, -10, 10);
            _synthesizer.Volume = Math.Clamp(volume, 0, 100);
            _synthesizer.SpeakAsync(text);
            StatusChanged?.Invoke(this, "Metin seslendiriliyor...");
        }

        public void Pause()
        {
            if (_synthesizer.State == SynthesizerState.Speaking)
            {
                _synthesizer.Pause();
                StatusChanged?.Invoke(this, "Okuma duraklatıldı.");
            }
        }

        public void Resume()
        {
            if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
                StatusChanged?.Invoke(this, "Okumaya devam ediliyor...");
            }
        }

        public void Stop()
        {
            if (_synthesizer.State != SynthesizerState.Ready)
            {
                _synthesizer.SpeakAsyncCancelAll();
            }
        }

        public void SaveToWav(string text, string filePath, int rate, int volume)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Kaydedilecek metin boş olamaz.");

            Stop();
            _synthesizer.Rate = Math.Clamp(rate, -10, 10);
            _synthesizer.Volume = Math.Clamp(volume, 0, 100);
            _synthesizer.SetOutputToWaveFile(filePath);
            _synthesizer.Speak(text);
            _synthesizer.SetOutputToDefaultAudioDevice();
            StatusChanged?.Invoke(this, "Ses dosyası WAV olarak kaydedildi.");
        }

        public void Dispose()
        {
            Stop();
            _synthesizer.Dispose();
        }
    }
}