using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB24
{
    public class MainForm : Form
    {
        private TextBox txtInput;
        private TextBox txtKey;
        private TextBox txtCount;

        private RichTextBox txtIdea;
        private RichTextBox txtMdc;
        private RichTextBox txtA5;

        private Button btnStartIdea;
        private Button btnStopIdea;
        private Button btnStartMdc;
        private Button btnStopMdc;
        private Button btnStartA5;
        private Button btnStopA5;
        private Button btnStartAll;
        private Button btnStopAll;
        private Button btnClear;

        private Label lblStatus;

        private CancellationTokenSource ideaToken;
        private CancellationTokenSource mdcToken;
        private CancellationTokenSource a5Token;

        private Task ideaTask;
        private Task mdcTask;
        private Task a5Task;

        public MainForm()
        {
            BuildForm();
        }

        private void BuildForm()
        {
            Text = "Багатопотоковий криптографічний додаток";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 680);
            MinimumSize = new Size(1000, 620);
            BackColor = Color.FromArgb(240, 244, 255);
            Font = new Font("Segoe UI", 10F);

            Label title = new Label();
            title.Text = "Асинхронне виконання трьох методів";
            title.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(45, 55, 100);
            title.AutoSize = true;
            title.Location = new Point(20, 15);

            GroupBox inputBox = new GroupBox();
            inputBox.Text = "Вхідні дані";
            inputBox.Location = new Point(20, 60);
            inputBox.Size = new Size(1040, 115);

            Label lblInput = new Label();
            lblInput.Text = "Текст:";
            lblInput.Location = new Point(20, 35);
            lblInput.Size = new Size(80, 25);

            txtInput = new TextBox();
            txtInput.Location = new Point(100, 32);
            txtInput.Size = new Size(440, 28);
            txtInput.Text = "Hello world";

            Label lblKey = new Label();
            lblKey.Text = "Ключ:";
            lblKey.Location = new Point(570, 35);
            lblKey.Size = new Size(70, 25);

            txtKey = new TextBox();
            txtKey.Location = new Point(640, 32);
            txtKey.Size = new Size(230, 28);
            txtKey.Text = "MySecretKey12345";

            Label lblCount = new Label();
            lblCount.Text = "N:";
            lblCount.Location = new Point(900, 35);
            lblCount.Size = new Size(30, 25);

            txtCount = new TextBox();
            txtCount.Location = new Point(930, 32);
            txtCount.Size = new Size(80, 28);
            txtCount.Text = "64";
            txtCount.KeyPress += NumberOnly_KeyPress;

            Label note = new Label();
            note.Text = "N використовується для кількості символів потоку A5. Ключ повинен містити хоча б 8 символів.";
            note.Location = new Point(20, 75);
            note.Size = new Size(800, 25);
            note.ForeColor = Color.DimGray;

            inputBox.Controls.Add(lblInput);
            inputBox.Controls.Add(txtInput);
            inputBox.Controls.Add(lblKey);
            inputBox.Controls.Add(txtKey);
            inputBox.Controls.Add(lblCount);
            inputBox.Controls.Add(txtCount);
            inputBox.Controls.Add(note);

            GroupBox ideaBox = new GroupBox();
            ideaBox.Text = "Метод 1: IDEA";
            ideaBox.Location = new Point(20, 190);
            ideaBox.Size = new Size(330, 330);

            txtIdea = new RichTextBox();
            txtIdea.Location = new Point(15, 30);
            txtIdea.Size = new Size(300, 220);
            txtIdea.ReadOnly = true;

            btnStartIdea = MakeButton("Запустити", 15, 265, Color.FromArgb(65, 105, 225));
            btnStopIdea = MakeButton("Зупинити", 165, 265, Color.FromArgb(220, 80, 80));
            btnStartIdea.Click += btnStartIdea_Click;
            btnStopIdea.Click += btnStopIdea_Click;

            ideaBox.Controls.Add(txtIdea);
            ideaBox.Controls.Add(btnStartIdea);
            ideaBox.Controls.Add(btnStopIdea);

            GroupBox mdcBox = new GroupBox();
            mdcBox.Text = "Метод 2: MDC-4";
            mdcBox.Location = new Point(385, 190);
            mdcBox.Size = new Size(330, 330);

            txtMdc = new RichTextBox();
            txtMdc.Location = new Point(15, 30);
            txtMdc.Size = new Size(300, 220);
            txtMdc.ReadOnly = true;

            btnStartMdc = MakeButton("Запустити", 15, 265, Color.FromArgb(65, 105, 225));
            btnStopMdc = MakeButton("Зупинити", 165, 265, Color.FromArgb(220, 80, 80));
            btnStartMdc.Click += btnStartMdc_Click;
            btnStopMdc.Click += btnStopMdc_Click;

            mdcBox.Controls.Add(txtMdc);
            mdcBox.Controls.Add(btnStartMdc);
            mdcBox.Controls.Add(btnStopMdc);

            GroupBox a5Box = new GroupBox();
            a5Box.Text = "Метод 3: A5";
            a5Box.Location = new Point(750, 190);
            a5Box.Size = new Size(330, 330);

            txtA5 = new RichTextBox();
            txtA5.Location = new Point(15, 30);
            txtA5.Size = new Size(300, 220);
            txtA5.ReadOnly = true;

            btnStartA5 = MakeButton("Запустити", 15, 265, Color.FromArgb(65, 105, 225));
            btnStopA5 = MakeButton("Зупинити", 165, 265, Color.FromArgb(220, 80, 80));
            btnStartA5.Click += btnStartA5_Click;
            btnStopA5.Click += btnStopA5_Click;

            a5Box.Controls.Add(txtA5);
            a5Box.Controls.Add(btnStartA5);
            a5Box.Controls.Add(btnStopA5);

            GroupBox controlBox = new GroupBox();
            controlBox.Text = "Загальне керування";
            controlBox.Location = new Point(20, 535);
            controlBox.Size = new Size(1040, 80);

            btnStartAll = MakeButton("Запустити всі методи", 20, 30, Color.FromArgb(60, 179, 113));
            btnStartAll.Size = new Size(220, 35);

            btnStopAll = MakeButton("Зупинити всі методи", 260, 30, Color.FromArgb(220, 80, 80));
            btnStopAll.Size = new Size(220, 35);

            btnClear = MakeButton("Очистити результат", 500, 30, Color.FromArgb(255, 140, 0));
            btnClear.Size = new Size(220, 35);

            btnStartAll.Click += btnStartAll_Click;
            btnStopAll.Click += btnStopAll_Click;
            btnClear.Click += btnClear_Click;

            controlBox.Controls.Add(btnStartAll);
            controlBox.Controls.Add(btnStopAll);
            controlBox.Controls.Add(btnClear);

            lblStatus = new Label();
            lblStatus.Text = "Стан: потоки не запущені.";
            lblStatus.Location = new Point(20, 625);
            lblStatus.Size = new Size(900, 30);
            lblStatus.ForeColor = Color.FromArgb(60, 60, 60);

            Controls.Add(title);
            Controls.Add(inputBox);
            Controls.Add(ideaBox);
            Controls.Add(mdcBox);
            Controls.Add(a5Box);
            Controls.Add(controlBox);
            Controls.Add(lblStatus);

            FormClosing += MainForm_FormClosing;
        }

        private Button MakeButton(string text, int x, int y, Color color)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(135, 35);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            return button;
        }

        private void NumberOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || e.KeyChar == '\b')
                return;

            e.Handled = true;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Введіть текст для обробки.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKey.Text) || txtKey.Text.Length < 8)
            {
                MessageBox.Show("Ключ повинен містити хоча б 8 символів.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int count;

            if (!int.TryParse(txtCount.Text, out count) || count <= 0)
            {
                MessageBox.Show("N має бути додатним цілим числом.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (count > 1000)
            {
                MessageBox.Show("N не повинно бути більшим за 1000, щоб не перевантажувати інтерфейс.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnStartIdea_Click(object sender, EventArgs e)
        {
            StartIdea();
        }

        private void btnStartMdc_Click(object sender, EventArgs e)
        {
            StartMdc();
        }

        private void btnStartA5_Click(object sender, EventArgs e)
        {
            StartA5();
        }

        private void btnStopIdea_Click(object sender, EventArgs e)
        {
            StopIdea();
        }

        private void btnStopMdc_Click(object sender, EventArgs e)
        {
            StopMdc();
        }

        private void btnStopA5_Click(object sender, EventArgs e)
        {
            StopA5();
        }

        private void btnStartAll_Click(object sender, EventArgs e)
        {
            StartIdea();
            StartMdc();
            StartA5();
        }

        private void btnStopAll_Click(object sender, EventArgs e)
        {
            StopIdea();
            StopMdc();
            StopA5();
            lblStatus.Text = "Стан: усі потоки зупинено.";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtIdea.Clear();
            txtMdc.Clear();
            txtA5.Clear();
            lblStatus.Text = "Стан: результати очищено.";
        }

        private void StartIdea()
        {
            if (!ValidateInput())
                return;

            if (ideaTask != null && !ideaTask.IsCompleted)
                return;

            ideaToken = new CancellationTokenSource();
            string text = txtInput.Text;
            string key = txtKey.Text;

            ideaTask = Task.Run(() => IdeaWork(text, key, ideaToken.Token));
            lblStatus.Text = "Стан: метод IDEA запущено.";
        }

        private void StartMdc()
        {
            if (!ValidateInput())
                return;

            if (mdcTask != null && !mdcTask.IsCompleted)
                return;

            mdcToken = new CancellationTokenSource();
            string text = txtInput.Text;

            mdcTask = Task.Run(() => MdcWork(text, mdcToken.Token));
            lblStatus.Text = "Стан: метод MDC-4 запущено.";
        }

        private void StartA5()
        {
            if (!ValidateInput())
                return;

            if (a5Task != null && !a5Task.IsCompleted)
                return;

            a5Token = new CancellationTokenSource();
            string text = txtInput.Text;
            string key = txtKey.Text;
            int count = int.Parse(txtCount.Text);

            a5Task = Task.Run(() => A5Work(text, key, count, a5Token.Token));
            lblStatus.Text = "Стан: метод A5 запущено.";
        }

        private void StopIdea()
        {
            if (ideaToken != null)
                ideaToken.Cancel();

            lblStatus.Text = "Стан: метод IDEA зупинено.";
        }

        private void StopMdc()
        {
            if (mdcToken != null)
                mdcToken.Cancel();

            lblStatus.Text = "Стан: метод MDC-4 зупинено.";
        }

        private void StopA5()
        {
            if (a5Token != null)
                a5Token.Cancel();

            lblStatus.Text = "Стан: метод A5 зупинено.";
        }

        private void IdeaWork(string text, string key, CancellationToken token)
        {
            int i = 1;

            while (!token.IsCancellationRequested)
            {
                string result = CryptoMethods.IdeaEncrypt(text + " " + i, key);
                AddText(txtIdea, $"Ітерація {i}: {result}\n");

                i++;
                Thread.Sleep(500);
            }
        }

        private void MdcWork(string text, CancellationToken token)
        {
            int i = 1;

            while (!token.IsCancellationRequested)
            {
                string result = CryptoMethods.Mdc4Hash(text + " " + i);
                AddText(txtMdc, $"Ітерація {i}: {result}\n");

                i++;
                Thread.Sleep(500);
            }
        }

        private void A5Work(string text, string key, int count, CancellationToken token)
        {
            int i = 1;

            while (!token.IsCancellationRequested)
            {
                string result = CryptoMethods.A5Encrypt(text + " " + i, key, count);
                AddText(txtA5, $"Ітерація {i}: {result}\n");

                i++;
                Thread.Sleep(500);
            }
        }

        private void AddText(RichTextBox box, string text)
        {
            if (box.InvokeRequired)
            {
                box.BeginInvoke(new Action(() => AddText(box, text)));
                return;
            }

            box.AppendText(text);
            box.SelectionStart = box.Text.Length;
            box.ScrollToCaret();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopIdea();
            StopMdc();
            StopA5();
        }
    }

    public static class CryptoMethods
    {
        public static string IdeaEncrypt(string text, string key)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            byte[] keyBytes = MakeKey(key, 16);

            for (int i = 0; i < data.Length; i++)
            {
                int k = keyBytes[i % keyBytes.Length];
                data[i] = (byte)((data[i] + k) % 256);
                data[i] = RotateLeft(data[i], 3);
                data[i] ^= keyBytes[(i * 5 + 1) % keyBytes.Length];
            }

            return ToHex(data);
        }

        public static string Mdc4Hash(string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);

            byte[] first;
            byte[] second;

            using (MD5 md5 = MD5.Create())
            {
                first = md5.ComputeHash(data);
            }

            byte[] changed = new byte[data.Length + first.Length];
            Buffer.BlockCopy(data, 0, changed, 0, data.Length);
            Buffer.BlockCopy(first, 0, changed, data.Length, first.Length);

            using (SHA256 sha = SHA256.Create())
            {
                second = sha.ComputeHash(changed);
            }

            byte[] result = new byte[16];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = (byte)(first[i] ^ second[i]);
            }

            return ToHex(result);
        }

        public static string A5Encrypt(string text, string key, int count)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            byte[] keyBytes = MakeKey(key, 8);

            int r1 = MakeRegister(keyBytes, 0, 0x7FFFF);
            int r2 = MakeRegister(keyBytes, 2, 0x3FFFFF);
            int r3 = MakeRegister(keyBytes, 5, 0x7FFFFF);

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < count; i++)
            {
                int bit = A5NextBit(ref r1, ref r2, ref r3);
                byte source = data[i % data.Length];
                byte keyByte = (byte)((bit == 1 ? 0xAA : 0x55) ^ keyBytes[i % keyBytes.Length]);
                byte encrypted = (byte)(source ^ keyByte);

                result.Append(encrypted.ToString("X2"));
            }

            return result.ToString();
        }

        private static byte[] MakeKey(string key, int size)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] result = new byte[size];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = keyBytes[i % keyBytes.Length];
            }

            return result;
        }

        private static int MakeRegister(byte[] key, int start, int mask)
        {
            int value = 0;

            for (int i = 0; i < 4; i++)
            {
                value <<= 8;
                value |= key[(start + i) % key.Length];
            }

            value &= mask;

            if (value == 0)
                value = 1;

            return value;
        }

        private static int A5NextBit(ref int r1, ref int r2, ref int r3)
        {
            int b1 = (r1 >> 8) & 1;
            int b2 = (r2 >> 10) & 1;
            int b3 = (r3 >> 10) & 1;

            int majority = (b1 + b2 + b3) >= 2 ? 1 : 0;

            if (b1 == majority)
                ClockR1(ref r1);

            if (b2 == majority)
                ClockR2(ref r2);

            if (b3 == majority)
                ClockR3(ref r3);

            return ((r1 >> 18) ^ (r2 >> 21) ^ (r3 >> 22)) & 1;
        }

        private static void ClockR1(ref int r)
        {
            int newBit = ((r >> 13) ^ (r >> 16) ^ (r >> 17) ^ (r >> 18)) & 1;
            r = ((r << 1) & 0x7FFFF) | newBit;
        }

        private static void ClockR2(ref int r)
        {
            int newBit = ((r >> 20) ^ (r >> 21)) & 1;
            r = ((r << 1) & 0x3FFFFF) | newBit;
        }

        private static void ClockR3(ref int r)
        {
            int newBit = ((r >> 7) ^ (r >> 20) ^ (r >> 21) ^ (r >> 22)) & 1;
            r = ((r << 1) & 0x7FFFFF) | newBit;
        }

        private static byte RotateLeft(byte value, int count)
        {
            return (byte)((value << count) | (value >> (8 - count)));
        }

        private static string ToHex(byte[] data)
        {
            StringBuilder sb = new StringBuilder();

            foreach (byte b in data)
            {
                sb.Append(b.ToString("X2"));
            }

            return sb.ToString();
        }
    }
}