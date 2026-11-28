namespace YMH219_SpeechApp
{
    public partial class MainForm : Form
    {
        private readonly TextToSpeechService _ttsService;
        private readonly SpeechToTextService _sttService;

        public MainForm()
        {
            InitializeComponent();
            _ttsService = new TextToSpeechService();
            _sttService = new SpeechToTextService();

            _ttsService.StatusChanged += (s, msg) => UpdateStatus(msg);
            _sttService.StatusChanged += (s, msg) => UpdateStatus(msg);
            _sttService.TextRecognized += (s, text) =>
            {
                if (InvokeRequired)
                {
                    Invoke(() => AppendRecognizedText(text));
                }
                else
                {
                    AppendRecognizedText(text);
                }
            };

            LoadSystemOptions();
        }

        private void LoadSystemOptions()
        {
            var voices = _ttsService.GetInstalledVoices();
            if (voices.Count > 0)
            {
                cmbVoices.Items.AddRange(voices.ToArray());
                cmbVoices.SelectedIndex = 0;
            }
            else
            {
                cmbVoices.Items.Add("Yüklü ses bulunamadı");
                cmbVoices.SelectedIndex = 0;
                btnSpeak.Enabled = false;
            }

            var languages = _sttService.GetAvailableLanguages();
            if (languages.Count > 0)
            {
                cmbLanguages.Items.AddRange(languages.ToArray());
                cmbLanguages.SelectedIndex = 0;
            }
            else
            {
                cmbLanguages.Items.Add("Yüklü tanıma dili yok");
                cmbLanguages.SelectedIndex = 0;
                btnStartListen.Enabled = false;
            }
        }

        private void UpdateStatus(string message)
        {
            if (InvokeRequired)
            {
                Invoke(() => lblStatus.Text = $"Durum: {message}");
            }
            else
            {
                lblStatus.Text = $"Durum: {message}";
            }
        }

        private void AppendRecognizedText(string text)
        {
            txtSttOutput.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
        }

        private void trkRate_Scroll(object? sender, EventArgs e)
        {
            lblRate.Text = $"Hız: {trkRate.Value}";
        }

        private void trkVolume_Scroll(object? sender, EventArgs e)
        {
            lblVolume.Text = $"Ses: {trkVolume.Value}";
        }

        private void btnSpeak_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbVoices.SelectedItem is string voiceName && !voiceName.StartsWith("Yüklü"))
                {
                    _ttsService.SelectVoice(voiceName);
                }
                _ttsService.SpeakAsync(txtTtsInput.Text, trkRate.Value, trkVolume.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPause_Click(object? sender, EventArgs e) => _ttsService.Pause();

        private void btnResume_Click(object? sender, EventArgs e) => _ttsService.Resume();

        private void btnStop_Click(object? sender, EventArgs e) => _ttsService.Stop();
        private void btnClearTts_Click(object? sender, EventArgs e) => txtTtsInput.Clear();
        private void btnSaveWav_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog sfd = new()
            {
                Filter = "WAV Ses Dosyası (*.wav)|*.wav",
                FileName = "seslendirme.wav"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (cmbVoices.SelectedItem is string voiceName && !voiceName.StartsWith("Yüklü"))
                    {
                        _ttsService.SelectVoice(voiceName);
                    }
                    _ttsService.SaveToWav(txtTtsInput.Text, sfd.FileName, trkRate.Value, trkVolume.Value);
                    MessageBox.Show("Ses dosyası başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnStartListen_Click(object? sender, EventArgs e)
        {
            try
            {
                string? selectedLang = cmbLanguages.SelectedItem?.ToString();
                string? cultureCode = selectedLang?.Split(" - ")[0];
                _sttService.StartListening(cultureCode);
                btnStartListen.Enabled = false;
                btnStopListen.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnStopListen_Click(object? sender, EventArgs e)
        {
            _sttService.StopListening();
            btnStartListen.Enabled = true;
            btnStopListen.Enabled = false;
        }

        private void btnClearStt_Click(object? sender, EventArgs e)
        {
            txtSttOutput.Clear();
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _ttsService.Dispose();
            _sttService.Dispose();
        }
    }
}