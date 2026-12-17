using YMH219_Chatbot.Services;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatService _chatService;

        private RichTextBox rtbChat = null!;
        private TextBox txtMessage = null!;
        private Button btnSend = null!;
        private Button btnClear = null!;
        private Button btnSave = null!;
        private Button btnLoad = null!;
        private ComboBox cmbModel = null!;
        private Label lblStatus = null!;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomUI();
            _chatService = new ChatService(cmbModel.SelectedItem?.ToString() ?? "llama3.2");
        }

        private void InitializeCustomUI()
        {
            this.Text = "YMH 219 - LLM Sohbet Botu";
            this.Size = new Size(760, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(8) };

            Label lblModel = new Label { Text = "Model:", AutoSize = true, Left = 10, Top = 14 };
            cmbModel = new ComboBox { Left = 60, Top = 10, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbModel.Items.AddRange(new object[] { "llama3.2", "mistral", "gemma2", "qwen2.5" });
            cmbModel.SelectedIndex = 0;
            cmbModel.SelectedIndexChanged += (s, e) => _chatService.SetModel(cmbModel.SelectedItem?.ToString() ?? "llama3.2");

            btnClear = new Button { Text = "Geçmişi Temizle", Left = 220, Top = 9, Width = 120, Height = 27 };
            btnClear.Click += BtnClear_Click;

            btnSave = new Button { Text = "Kaydet", Left = 350, Top = 9, Width = 80, Height = 27 };
            btnSave.Click += BtnSave_Click;

            btnLoad = new Button { Text = "Yükle", Left = 440, Top = 9, Width = 80, Height = 27 };
            btnLoad.Click += BtnLoad_Click;

            topPanel.Controls.AddRange(new Control[] { lblModel, cmbModel, btnClear, btnSave, btnLoad });

            rtbChat = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            Panel bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 75, Padding = new Padding(8) };

            txtMessage = new TextBox
            {
                Left = 10,
                Top = 10,
                Width = 610,
                Height = 32,
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Mesajınızı yazın ve Enter'a basın..."
            };
            txtMessage.KeyDown += TxtMessage_KeyDown;

            btnSend = new Button { Text = "Gönder", Left = 630, Top = 9, Width = 100, Height = 30 };
            btnSend.Click += async (s, e) => await SendMessageAsync();

            lblStatus = new Label { Text = "Hazır", Left = 10, Top = 48, AutoSize = true, ForeColor = Color.Gray };

            bottomPanel.Controls.AddRange(new Control[] { txtMessage, btnSend, lblStatus });

            this.Controls.Add(rtbChat);
            this.Controls.Add(topPanel);
            this.Controls.Add(bottomPanel);
        }

        private async void TxtMessage_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            string message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            AppendMessage("Siz", message, Color.DarkBlue);
            txtMessage.Clear();
            SetUIEnabled(false);
            lblStatus.Text = "Bot düşünüyor...";

            try
            {
                string reply = await _chatService.SendMessageAsync(message);
                AppendMessage("Asistan", reply, Color.DarkGreen);
                lblStatus.Text = "Hazır";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Hata oluştu.";
            }
            finally
            {
                SetUIEnabled(true);
                txtMessage.Focus();
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            _chatService.ClearHistory();
            rtbChat.Clear();
            lblStatus.Text = "Konuşma geçmişi temizlendi.";
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON Dosyası|*.json", FileName = "sohbet_gecmisi.json" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                await _chatService.SaveHistoryToFileAsync(sfd.FileName);
                lblStatus.Text = "Geçmiş kaydedildi.";
            }
        }

        private async void BtnLoad_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON Dosyası|*.json" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    await _chatService.LoadHistoryFromFileAsync(ofd.FileName);
                    rtbChat.Clear();
                    foreach (var msg in _chatService.History)
                    {
                        if (msg.Role == "system") continue;
                        string senderName = msg.Role == "user" ? "Siz" : "Asistan";
                        Color color = msg.Role == "user" ? Color.DarkBlue : Color.DarkGreen;
                        AppendMessage(senderName, msg.Content, color);
                    }
                    lblStatus.Text = "Geçmiş yüklendi.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AppendMessage(string sender, string text, Color color)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionColor = color;
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
            rtbChat.AppendText($"{sender}: ");

            rtbChat.SelectionColor = Color.Black;
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
            rtbChat.AppendText($"{text}{Environment.NewLine}{Environment.NewLine}");
            rtbChat.ScrollToCaret();
        }

        private void SetUIEnabled(bool enabled)
        {
            txtMessage.Enabled = enabled;
            btnSend.Enabled = enabled;
            cmbModel.Enabled = enabled;
            btnClear.Enabled = enabled;
        }
    }
}
