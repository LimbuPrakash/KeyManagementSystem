using System;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class FrmSplash : Form
    {
        public FrmSplash()
        {
            InitializeComponent();
        }

        private void FrmSplash_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar.Value < 100)
            {
                progressBar.Value += 1;

                lblPercentage.Text = progressBar.Value.ToString() + "%";
            }
            else
            {
                timer1.Stop();

                FrmMain frmMain = new FrmMain();

                frmMain.Show();
                this.Hide();
            }
        }
    }
}
