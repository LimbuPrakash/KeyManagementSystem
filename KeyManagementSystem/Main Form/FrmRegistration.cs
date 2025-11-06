using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void lblUserLogin_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Hide();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            txtBoxPasswordReg.PasswordChar = checkBox2.Checked ? '\0' : '*';
            txtBoxRepassReg.PasswordChar = checkBox2.Checked ? '\0' : '*';
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            if (txtBoxUserNameReg.Text == "" || txtBoxPasswordReg.Text == "" || txtBoxRepassReg.Text == "")
            {
                MessageBox.Show("全ての空白フィールドに入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clearControls();
                txtBoxUserNameReg.Focus();
                return;
            }

            // Check if the username you want to register is already exist
            string selectUsername = "SELECT * FROM tblUsers WHERE UserName = @username";

            OleDbParameter[] parameters = new OleDbParameter[]
            {
                new OleDbParameter("@username", txtBoxUserNameReg.Text.Trim())
            };
            DataTable dataTable = DatabaseConfig.Retrieve(selectUsername, parameters);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                string tempuser = txtBoxUserNameReg.Text.Substring(0, 1).ToUpper() + txtBoxUserNameReg.Text.Substring(1);
                MessageBox.Show(tempuser + " はすでに存在しています。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

                clearControls();
                txtBoxUserNameReg.Focus();
                return;
            }
            else if (txtBoxPasswordReg.Text != txtBoxRepassReg.Text)
            {
                MessageBox.Show("パスワードが一致しません。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

                clearControls();
                txtBoxUserNameReg.Focus();
                return;
            }
            else
            {
                string insertData = "INSERT INTO tblUsers (UserName, [Password], DateUser) VALUES (@username, @password, @dateuser)";

                OleDbParameter[] parameter = new OleDbParameter[]
                {
                    new OleDbParameter("@username", txtBoxUserNameReg.Text.Trim()),
                    new OleDbParameter("@password", txtBoxPasswordReg.Text.Trim()),
                    new OleDbParameter("@dateuser", DateTime.Today.ToString("yyyy/MM/dd"))
                };

                bool result = DatabaseConfig.Insert(insertData, parameter);

                if (result)
                {
                    MessageBox.Show("ユーザー登録が完了しました。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clearControls(); // Call clearControls
                }
                else
                {
                    MessageBox.Show("ユーザー登録に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    clearControls(); // Call clearControls
                }

                txtBoxUserNameReg.Focus();
            }
        }

        private void clearControls()
        {
            txtBoxUserNameReg.Text = "";
            txtBoxPasswordReg.Text = "";
            txtBoxRepassReg.Text = "";
            checkBox2.Checked = false;
        }
    }
}
