using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class UsrFrmLender : UserControl
    {
        public UsrFrmLender()
        {
            InitializeComponent();
        }

        private void btnAddLF_Click(object sender, EventArgs e)
        {
            if (txtBoxLenderNameLF.Text == "" || txtBoxLenderCodeLF.Text == "")
            {
                MessageBox.Show("全ての空白フィールドに入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clearControls(); // Call the clear controls
                return;
            }
            else if (txtBoxLenderCodeLF.Text.Length == 6) // Check if the text lenght of txtBoxLenderCodeLF is exactly 6 characters
            {
                //Validate if the text contains only capital letters or number
                if (System.Text.RegularExpressions.Regex.IsMatch(txtBoxLenderCodeLF.Text, "^[A-Z0-9]{6}$"))
                {
                    insertData(); //Trigger the event if valid

                    clearControls(); // Call the clear controls
                }
                else
                {
                    MessageBox.Show("大文字または数字のみを入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    clearControls(); // Call the clear controls
                    return;
                }
            }
            else
            {
                MessageBox.Show("大文字または数字を6つ入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

                clearControls(); // Call the clear controls
            }
        }

        private void insertData()
        {
            string insertCommand = "INSERT INTO tblLenders (LenderName, LenderCode, DateLender) VALUES (@lendername, @lendercode, @datelender)";

            OleDbParameter[] insertParameters = new OleDbParameter[]
            {
                new OleDbParameter("@lendername", txtBoxLenderNameLF.Text),
                new OleDbParameter("@lendercode", txtBoxLenderCodeLF.Text),
                new OleDbParameter("@datelender", DateTime.Today.ToString("yyyy/MM/dd"))
            };
            bool result = DatabaseConfig.Insert(insertCommand, insertParameters);
            if (result)
            {
                MessageBox.Show("スタッフ登録が完了しました。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("スタッフ登録に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearControls()
        {
            txtBoxLenderNameLF.Text = "";
            txtBoxLenderCodeLF.Text = "";
            txtBoxLenderNameLF.Focus();
        }
    }
}
