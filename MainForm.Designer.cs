namespace YMH219_SpeechApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl = new TabControl();
            tabTts = new TabPage();
            lblVoice = new Label();
            cmbVoices = new ComboBox();
            lblRate = new Label();
            trkRate = new TrackBar();
            lblVolume = new Label();
            trkVolume = new TrackBar();
            txtTtsInput = new TextBox();
            btnSpeak = new Button();
            btnPause = new Button();
            btnResume = new Button();
            btnStop = new Button();
            btnClearTts = new Button();
            btnSaveWav = new Button();
            tabStt = new TabPage();
            lblLanguage = new Label();
            cmbLanguages = new ComboBox();
            btnStartListen = new Button();
            btnStopListen = new Button();
            btnClearStt = new Button();
            txtSttOutput = new TextBox();
            lblStatus = new Label();
            tabControl.SuspendLayout();
            tabTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkVolume).BeginInit();
            tabStt.SuspendLayout();
            SuspendLayout();

            // tabControl
            tabControl.Controls.Add(tabTts);
            tabControl.Controls.Add(tabStt);
            tabControl.Location = new Point(12, 12);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(640, 410);
            tabControl.TabIndex = 0;

            // tabTts
            tabTts.Controls.Add(lblVoice);
            tabTts.Controls.Add(cmbVoices);
            tabTts.Controls.Add(lblRate);
            tabTts.Controls.Add(trkRate);
            tabTts.Controls.Add(lblVolume);
            tabTts.Controls.Add(trkVolume);
            tabTts.Controls.Add(txtTtsInput);
            tabTts.Controls.Add(btnSpeak);
            tabTts.Controls.Add(btnPause);
            tabTts.Controls.Add(btnResume);
            tabTts.Controls.Add(btnStop);
            tabTts.Controls.Add(btnClearTts);
            tabTts.Controls.Add(btnSaveWav);
            tabTts.Location = new Point(4, 24);
            tabTts.Name = "tabTts";
            tabTts.Padding = new Padding(3);
            tabTts.Size = new Size(632, 382);
            tabTts.Text = "Metinden Sese (Text-to-Speech)";
            tabTts.UseVisualStyleBackColor = true;

            lblVoice.AutoSize = true;
            lblVoice.Location = new Point(15, 18);
            lblVoice.Text = "Ses Seçimi:";

            cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVoices.Location = new Point(95, 14);
            cmbVoices.Size = new Size(240, 23);

            lblRate.AutoSize = true;
            lblRate.Location = new Point(350, 18);
            lblRate.Text = "Hız: 0";

            trkRate.Location = new Point(405, 12);
            trkRate.Maximum = 10;
            trkRate.Minimum = -10;
            trkRate.Size = new Size(210, 45);
            trkRate.TickFrequency = 2;
            trkRate.Scroll += trkRate_Scroll;

            lblVolume.AutoSize = true;
            lblVolume.Location = new Point(350, 56);
            lblVolume.Text = "Ses: 100";

            trkVolume.Location = new Point(405, 50);
            trkVolume.Maximum = 100;
            trkVolume.Size = new Size(210, 45);
            trkVolume.TickFrequency = 10;
            trkVolume.Value = 100;
            trkVolume.Scroll += trkVolume_Scroll;

            txtTtsInput.Font = new Font("Segoe UI", 10.5F);
            txtTtsInput.Location = new Point(15, 95);
            txtTtsInput.Multiline = true;
            txtTtsInput.ScrollBars = ScrollBars.Vertical;
            txtTtsInput.Size = new Size(600, 220);
            txtTtsInput.Text = "Merhaba, bu metin YMH 219 Nesne Tabanlı Programlama dersi konuşma sentezleme uygulaması tarafından seslendirilmektedir.";

            btnSpeak.Location = new Point(15, 330);
            btnSpeak.Size = new Size(92, 34);
            btnSpeak.Text = "Seslendir";
            btnSpeak.Click += btnSpeak_Click;

            btnPause.Location = new Point(113, 330);
            btnPause.Size = new Size(85, 34);
            btnPause.Text = "Duraklat";
            btnPause.Click += btnPause_Click;

            btnResume.Location = new Point(204, 330);
            btnResume.Size = new Size(88, 34);
            btnResume.Text = "Devam Et";
            btnResume.Click += btnResume_Click;

            btnStop.Location = new Point(298, 330);
            btnStop.Size = new Size(82, 34);
            btnStop.Text = "Durdur";
            btnStop.Click += btnStop_Click;

            btnClearTts.Location = new Point(386, 330);
            btnClearTts.Size = new Size(82, 34);
            btnClearTts.Text = "Temizle";
            btnClearTts.Click += btnClearTts_Click;

            btnSaveWav.Location = new Point(474, 330);
            btnSaveWav.Size = new Size(141, 34);
            btnSaveWav.Text = "WAV Olarak Kaydet";
            btnSaveWav.Click += btnSaveWav_Click;

            // tabStt
            tabStt.Controls.Add(lblLanguage);
            tabStt.Controls.Add(cmbLanguages);
            tabStt.Controls.Add(btnStartListen);
            tabStt.Controls.Add(btnStopListen);
            tabStt.Controls.Add(btnClearStt);
            tabStt.Controls.Add(txtSttOutput);
            tabStt.Location = new Point(4, 24);
            tabStt.Name = "tabStt";
            tabStt.Padding = new Padding(3);
            tabStt.Size = new Size(632, 382);
            tabStt.Text = "Sesten Metne (Speech-to-Text)";
            tabStt.UseVisualStyleBackColor = true;

            lblLanguage.AutoSize = true;
            lblLanguage.Location = new Point(15, 20);
            lblLanguage.Text = "Tanıma Dili:";

            cmbLanguages.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLanguages.Location = new Point(95, 16);
            cmbLanguages.Size = new Size(250, 23);

            btnStartListen.Location = new Point(360, 14);
            btnStartListen.Size = new Size(115, 30);
            btnStartListen.Text = "Dinlemeyi Başlat";
            btnStartListen.Click += btnStartListen_Click;

            btnStopListen.Enabled = false;
            btnStopListen.Location = new Point(482, 14);
            btnStopListen.Size = new Size(75, 30);
            btnStopListen.Text = "Durdur";
            btnStopListen.Click += btnStopListen_Click;

            btnClearStt.Location = new Point(563, 14);
            btnClearStt.Size = new Size(55, 30);
            btnClearStt.Text = "Temizle";
            btnClearStt.Click += btnClearStt_Click;

            txtSttOutput.Font = new Font("Segoe UI", 10.5F);
            txtSttOutput.Location = new Point(15, 58);
            txtSttOutput.Multiline = true;
            txtSttOutput.ReadOnly = true;
            txtSttOutput.ScrollBars = ScrollBars.Vertical;
            txtSttOutput.Size = new Size(603, 305);

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblStatus.Location = new Point(16, 430);
            lblStatus.Text = "Durum: Hazır";

            // MainForm
            ClientSize = new Size(664, 460);
            Controls.Add(tabControl);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Speech Uygulaması";
            FormClosing += MainForm_FormClosing;
            tabControl.ResumeLayout(false);
            tabTts.ResumeLayout(false);
            tabTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVolume).EndInit();
            tabStt.ResumeLayout(false);
            tabStt.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private TabControl tabControl;
        private TabPage tabTts;
        private TabPage tabStt;
        private Label lblVoice;
        private ComboBox cmbVoices;
        private Label lblRate;
        private TrackBar trkRate;
        private Label lblVolume;
        private TrackBar trkVolume;
        private TextBox txtTtsInput;
        private Button btnSpeak;
        private Button btnPause;
        private Button btnResume;
        private Button btnStop;
        private Button btnClearTts;
        private Button btnSaveWav;
        private Label lblLanguage;
        private ComboBox cmbLanguages;
        private Button btnStartListen;
        private Button btnStopListen;
        private Button btnClearStt;
        private TextBox txtSttOutput;
        private Label lblStatus;
    }
}