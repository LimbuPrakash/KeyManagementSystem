using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class FrmPWordConfirm : Form
    {
        public bool IsPasswordValid { get; private set; } // To store if the password is valid

        public FrmPWordConfirm()
        {
            InitializeComponent();
            txtBoxPword.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            IsPasswordValid = false; // Default to false until validated

            string inputPassword = txtBoxPword.Text;

            // SQL query to check if the password exists in TblUsers table
            string passwordCheckQuery = "SELECT COUNT(*) FROM TblUsers WHERE Password = @password";

            OleDbParameter[] parameters = new OleDbParameter[]
            {
                new OleDbParameter("@password", inputPassword)
            };

            object result = DatabaseConfig.ExecuteScalar(passwordCheckQuery, parameters);

            if (result != null && Convert.ToInt32(result) > 0)
            {
                // Password is valid
                IsPasswordValid = true;
                this.Close(); // Close the form after successful validation
            }
            else
            {
                this.Close();
                MessageBox.Show("パスワードが正しくありません。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
