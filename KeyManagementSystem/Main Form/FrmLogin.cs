using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;


namespace KeyManagementSystem
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void lblRegistration_Click(object sender, EventArgs e)
        {
            FrmRegistration frmRegistration = new FrmRegistration();

            frmRegistration.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtBoxPassword.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }

        public static string username;
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // SQL query to select user with the provided username and password
            string selectData = "SELECT * FROM tblUsers WHERE UserName = @username AND Password = @password";

            OleDbParameter[] parameters = new OleDbParameter[]
            {
                new OleDbParameter("@username", txtBoxUserName.Text.Trim()),
                new OleDbParameter("@password", txtBoxPassword.Text.Trim())
            };
            DataTable dataTable = DatabaseConfig.Retrieve(selectData, parameters);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                username = txtBoxUserName.Text;
                FrmSetting frmSetting = new FrmSetting();
                frmSetting.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("ユーザー名またはパスワードが間違いがあります。。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBoxUserName.Text = "";
                txtBoxPassword.Text = "";
                checkBox1.Checked = false;
                txtBoxUserName.Focus();
            }
        }
    }
}
