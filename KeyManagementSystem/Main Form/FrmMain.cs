using System;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class FrmMain : Form
    {
        public UsrFrmKy UsrFrmKyControl
        {
            get { return usrFrmKy1; }
        }

        public FrmMain()
        {
            InitializeComponent();

            // Subscribe to the FormClosing event
            this.FormClosing += MainForm_FormClosing;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            //Show Date and Time running
            lblDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
            lblTime.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();

            usrFrmKy1.txtBxLenderCode.Focus();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //For time running in lblTime
            lblTime.Text = DateTime.Now.ToLongTimeString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            usrFrmKy1.Visible = true;
            usrFrmProduct1.Visible = false;

            UsrFrmKy KyFrm = usrFrmKy1 as UsrFrmKy;

            if (KyFrm != null)
            {
                KyFrm.refreshData();
                KyFrm.clearControls();
            }
            usrFrmKy1.txtBxLenderCode.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmDateEntry frmDateEntry = new FrmDateEntry(this);
            frmDateEntry.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) // Event handler for FormClosing
        {
            // Show a confirmation message box
            DialogResult result = MessageBox.Show("終了してもよろしいでしょうか。", "終了確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Check the user's response
            if (result == DialogResult.No)
            {
                e.Cancel = true; // Cancel the close event
            }
            else
            {
                // If 'Yes' is selected, do nothing and let the form close
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            usrFrmProduct1.Visible = true;
            usrFrmKy1.Visible = false;

            UsrFrmProduct PrFrm = usrFrmProduct1 as UsrFrmProduct;

            if (PrFrm != null)
            {
                PrFrm.refreshData();
                PrFrm.clearControls();
            }
            usrFrmProduct1.txtBxNameCode.Focus();
        }
    }
}
