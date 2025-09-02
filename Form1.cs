using System;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;

namespace HelDeskTools
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private string RunCommand(string command)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            ProcessStartInfo processStartInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c " + command,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.GetEncoding("IBM850"),
                StandardErrorEncoding = Encoding.GetEncoding("IBM850"),
            };

            using (Process process = Process.Start(processStartInfo))
            {
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                string errors = process.StandardError.ReadToEnd();
                process.WaitForExit();

                return string.IsNullOrWhiteSpace(errors) ? output : errors;
            }
        }

        // Metodo para executar quando o botão for clicado
        private void btnVerifiyIp_Click(object sender, EventArgs e)
        {
            string output = RunCommand("ipconfig");

            ShellOutput shellOutput = new ShellOutput();
            shellOutput.OutputText = output; // usando a propriedade que você criou
            shellOutput.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPing_Click(object sender, EventArgs e)
        {
            string output = RunCommand("ping google.com");

            ShellOutput shellOutput = new ShellOutput();
            shellOutput.OutputText = output;
            shellOutput.ShowDialog();
        }
    }
}
