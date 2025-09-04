using System;
using System.Text;
using System.Runtime.InteropServices;
using System.Timers;
using System.Threading;
using System.Diagnostics;
using Microsoft.VisualBasic.Devices;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Net.NetworkInformation;

namespace Exam_blocker
{
    public partial class Form1 : Form
    {
        public string pass = "Vsganeo5";
        nclock c1 = new();
        private bool start = false;
        private bool statered = false;
        string device = "Wi-Fi";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                listBox1.Items.Add(nic.Name);
                if (nic.Name == "Wi-Fi")
                {
                    listBox1.SelectedIndex = listBox1.Items.Count - 1;
                    device = "Wi-Fi";

                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            c1.tickup();
            label1.Text = c1.ToString();

            int n = Process.GetProcessesByName("explorer").Length;
            if (n > 0)
            {
                Process.Start(@"C:\Windows\System32\taskkill.exe", @"/F /IM explorer.exe");
            }
            n = Process.GetProcessesByName("Taskmgr").Length;
            if (n > 0)
            {
                Process.Start(@"C:\Windows\System32\taskkill.exe", @"/F /IM Taskmgr.exe");
            }

        }
        private bool checkpass()
        {
            if (passopener.ShowDialog() == DialogResult.OK)
            {
                string text = File.ReadAllText(passopener.FileName, Encoding.UTF8);
                if (text == pass)
                {
                    return true;
                }
            }

            return false;
        }
        private bool getpass()
        {
            if (passopener.ShowDialog() == DialogResult.OK)
            {
                string text = File.ReadAllText(passopener.FileName, Encoding.UTF8);
                if (text != "")
                {
                    pass = text;
                    return true;
                }
            }

            return false;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (start)
            {
                if (checkpass())
                {
                    button1.Text = "Start";
                    this.ControlBox = true;
                    timer1.Stop();
                    turnonwifi();
                    recorrer.Hide();

                    this.Size = new Size(540, 500);
                    Process.Start("explorer.exe");
                    start = false;
                }

            }
            else
            {
                if (getpass())
                {

                    c1.restart();
                    timer1.Start();
                    turnoffwifi();
                    start = true;
                    button1.Text = "Stop";
                    this.Size = new Size(540, 240);
                    this.ControlBox = false;
                    recorrer.Show();


                }
            }

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (start)
            {
                e.Cancel = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Process.Start("C:\\Program Files\\SOLIDWORKS Corp\\SOLIDWORKS\\SLDWORKS.exe");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start($"C:\\Program Files\\ANSYS Inc\\ANSYS Student\\v{nansys.Value}\\ANSYS\\bin\\winx64\\launcher.exe", "-runae");
            }
            catch
            {
                MessageBox.Show("No se puede iniciar");
            }


        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start($"C:\\Program Files\\ANSYS Inc\\ANSYS Student\\v{nansys.Value}\\Framework\\bin\\Win64\\runwb2.exe");
            }
            catch
            {
                MessageBox.Show("No se puede iniciar");
            }
        }

        private void Form1_MouseLeave(object sender, EventArgs e)
        {
        }

        private void Form1_MouseEnter(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (statered)
            {
                this.Size = new Size(540, 240);

            }
            else
            {
                this.Size = new Size(540, 100);
            }
            statered = !statered;
        }

        private void turnoffwifi()
        {
            var scriptArguments = "netsh interface set interface \"" + device + "\" disable";
            var processStartInfo = new ProcessStartInfo("powershell.exe", scriptArguments);
            processStartInfo.RedirectStandardOutput = true;
            processStartInfo.RedirectStandardError = true;

            using var process = new Process();
            process.StartInfo = processStartInfo;
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
        }
        private void turnonwifi()
        {
            var scriptArguments = "netsh interface set interface \"" + device + "\" enable";
            var processStartInfo = new ProcessStartInfo("powershell.exe", scriptArguments);
            processStartInfo.RedirectStandardOutput = true;
            processStartInfo.RedirectStandardError = true;

            using var process = new Process();
            process.StartInfo = processStartInfo;
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Process.Start("C:\\ProgramData\\Microsoft\\Windows\\Start Menu\\Programs\\Ansys 2023 R2\\Mechanical APDL 2023 R2.lnk");
        }
    }
}