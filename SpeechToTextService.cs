using System.Globalization;
using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    public class SpeechToTextService : IDisposable
    {
        private SpeechRecognitionEngine? _recognizer;
        public bool IsListening { get; private set; }

        public event EventHandler<string>? TextRecognized;
        public event EventHandler<string>? StatusChanged;

        public List<string> GetAvailableLanguages()
        {
            return SpeechRecognitionEngine.InstalledRecognizers()
                .Select(r => $"{r.Culture.Name} - {r.Culture.DisplayName}")
                .ToList();
        }

        public void StartListening(string? cultureCode = null)
        {
            if (IsListening) return;

            var installed = SpeechRecognitionEngine.InstalledRecognizers();
            if (installed.Count == 0)
                throw new InvalidOperationException("Sistemde yüklü bir konuşma tanıma dili bulunamadı.");

            RecognizerInfo selectedInfo = installed[0];
            if (!string.IsNullOrWhiteSpace(cultureCode))
            {
                var match = installed.FirstOrDefault(r =>
                    r.Culture.Name.Equals(cultureCode, StringComparison.OrdinalIgnoreCase));
                if (match != null) selectedInfo = match;
            }

            _recognizer?.Dispose();
            _recognizer = new SpeechRecognitionEngine(selectedInfo);
            _recognizer.LoadGrammar(new DictationGrammar());
            _recognizer.SetInputToDefaultAudioDevice();

            _recognizer.SpeechRecognized += (s, e) =>
            {
                if (e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
                {
                    TextRecognized?.Invoke(this, e.Result.Text);
                }
            };

            _recognizer.RecognizeCompleted += (s, e) =>
            {
                IsListening = false;
                StatusChanged?.Invoke(this, "Dinleme durduruldu.");
            };

            _recognizer.RecognizeAsync(RecognizeMode.Multiple);
            IsListening = true;
            StatusChanged?.Invoke(this, $"Mikrofon dinleniyor ({selectedInfo.Culture.Name})...");
        }

        public void StopListening()
        {
            if (!IsListening || _recognizer == null) return;
            _recognizer.RecognizeAsyncStop();
            IsListening = false;
        }

        public void Dispose()
        {
            if (_recognizer != null)
            {
                if (IsListening) _recognizer.RecognizeAsyncCancel();
                _recognizer.Dispose();
                _recognizer = null;
            }
        }
    }
}