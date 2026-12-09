using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sample
{
    public partial class Form1 : Form
    {
        private bool paused = false;
        private bool running = false;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (running) return;

            running = true;
            paused = false;

            btnStart.Enabled = false;
            btnPause.Enabled = true;
            btnContinue.Enabled = false;

            this.WindowState = FormWindowState.Minimized;

            await Task.Run(() =>
            {
                for (int i = 1; i <= 60; i++)
                {
                    while (paused)
                    {
                        Thread.Sleep(100);
                    }

                    Thread.Sleep(1000);

                    this.Invoke(new Action(() =>
                    {
                        lblStatus.Text = i.ToString();
                    }));
                }
            });

            running = false;

            this.Invoke(new Action(() =>
            {
                lblStatus.Text = "Completed";
                btnStart.Enabled = true;
                btnPause.Enabled = false;
                btnContinue.Enabled = false;
                this.WindowState = FormWindowState.Maximized;
            }));
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            paused = true;
            btnPause.Enabled = false;
            btnContinue.Enabled = true;
            lblStatus.Text = "Paused";
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            paused = false;
            btnPause.Enabled = true;
            btnContinue.Enabled = false;
        }
    }

    //Anesh Anand Pawar
    updated
    updated 234
}
