using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Asinxron5
{
    public partial class Form1 : Form
    {
        int total = 0;
        int done = 0;

        Stopwatch sw = new Stopwatch();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;

            if (!Directory.Exists(path))
            {
                MessageBox.Show("Папка не найдена");
                return;
            }

            listBox1.Items.Clear();

            string[] files = Directory.GetFiles(path, "*.txt", SearchOption.AllDirectories);

            total = files.Length;
            done = 0;

            progressBar1.Maximum = total;
            progressBar1.Value = 0;

            sw.Restart();

            foreach (var file in files)
            {
                ThreadPool.QueueUserWorkItem(async _ =>
                {
                    Log($"Старт: {file}");

                    await ProcessFileAsync(file);

                    Interlocked.Increment(ref done);

                    UpdateUI();

                    if (done == total)
                    {
                        sw.Stop();
                        Log($"Готово за {sw.Elapsed}");
                    }
                });
            }
        }

        async Task ProcessFileAsync(string path)
        {
            string text = File.ReadAllText(path);
            string encrypted = Encrypt(text);

            await File.WriteAllTextAsync(path + ".enc", encrypted);
        }

        void Log(string msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(Log), msg);
                return;
            }

            listBox1.Items.Add(msg);
        }

        void UpdateUI()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(UpdateUI));
                return;
            }

            progressBar1.Value = done;
        }

        string Encrypt(string input)
        {
            var sb = new StringBuilder();

            foreach (char c in input)
            {
                sb.Append((char)(c + 2)); 
            }

            return sb.ToString();
        }
    }
}