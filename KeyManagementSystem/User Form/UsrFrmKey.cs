using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class UsrFrmKey : UserControl
    {
        public UsrFrmKey()
        {
            InitializeComponent();
        }

        private void btnAddKF_Click(object sender, EventArgs e)
        {
            if (txtBoxKeyNameKF.Text == "" || txtBoxKeyCodeKF.Text == "")
            {
                MessageBox.Show("全ての空白フィールドに入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clearControls(); // Call the clear controls
                return;
            }
            else if (txtBoxKeyCodeKF.Text.Length == 6) // Check if the text lenght of txtBoxLenderCodeLF is exactly 6 characters
            {
                //Validate if the text contains only capital letters or number
                if (System.Text.RegularExpressions.Regex.IsMatch(txtBoxKeyCodeKF.Text, "^[A-Z0-9]{6}$"))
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
            string insertCommand = "INSERT INTO tblKeys (KeyName, KeyCode, DateKey) VALUES (@keyname, @keycode, @datekey)";

            OleDbParameter[] parameters = new OleDbParameter[]
            {
                new OleDbParameter("@keyname", txtBoxKeyNameKF.Text),
                new OleDbParameter("@keycode", txtBoxKeyCodeKF.Text),
                new OleDbParameter("@datekey", DateTime.Today.ToString("yyyy/MM/dd"))
            };

            bool result = DatabaseConfig.Insert(insertCommand, parameters);

            if (result)
            {
                MessageBox.Show("キー登録が完了しました。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("キー登録に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearControls()
        {
            txtBoxKeyNameKF.Text = "";
            txtBoxKeyCodeKF.Text = "";
            txtBoxKeyNameKF.Focus();
        }
    }
}
