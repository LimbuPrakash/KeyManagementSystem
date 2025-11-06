using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class UsrFrmPrdtReg : UserControl
    {
        public UsrFrmPrdtReg()
        {
            InitializeComponent();
        }

        private void btnAddPrdt_Click(object sender, EventArgs e)
        {
            if (txtBoxPrdtName.Text == "" || txtBoxPrdtCode.Text == "")
            {
                MessageBox.Show("全ての空白フィールドに入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clearControls(); // Call the clear controls
                return;
            }
            else
            {
                insertData(); // Insert data in to TblProduct

                clearControls(); // Clear fields
            }
        }

        private void insertData()
        {
            string insertCommand = "INSERT INTO TblProduct (ProductName, ProductCode, DateProduct) VALUES (@productname, @productcode, @dateproduct)";
            OleDbParameter[] insertParameters = new OleDbParameter[]
            {
                new OleDbParameter("@productname", txtBoxPrdtName.Text),
                new OleDbParameter("@productcode", txtBoxPrdtCode.Text),
                new OleDbParameter("@dateproduct", DateTime.Today.ToString("yyyy/MM/dd"))
            };

            bool result = DatabaseConfig.Insert(insertCommand, insertParameters);

            if (result)
            {
                MessageBox.Show("品物登録が完了しました。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("品物登録に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBoxPrdtCode_TextChanged_1(object sender, EventArgs e)
        {
            string input = txtBoxPrdtCode.Text;

            // Convert to half-width characters if the input contains full-width characters
            string convertedText = ConvertToHalfWidth(input);

            // Update the textbox with the converted value if any conversion took place
            if (input != convertedText)
            {
                txtBoxPrdtCode.Text = convertedText;
                // Optionally, move the cursor to the end of the text after updating
                txtBoxPrdtCode.SelectionStart = txtBoxPrdtCode.Text.Length;
            }
        }

        private string ConvertToHalfWidth(string input)
        {
            char[] result = new char[input.Length];

            for (int i = 0; i < input.Length; i++)
            {
                char ch = input[i];

                // Full-width characters range: 0xFF01-0xFF5E
                if (ch >= 0xFF01 && ch <= 0xFF5E)
                {
                    // Convert full-width characters to half-width by subtracting the offset
                    result[i] = (char)(ch - 0xFEE0);
                }
                else if (ch == 0x3000) // Convert full-width space (0x3000) to half-width space (0x0020)
                {
                    result[i] = (char)0x0020;
                }
                else
                {
                    // Leave the character unchanged if it’s not full-width
                    result[i] = ch;
                }
            }

            return new string(result);
        }

        private void clearControls()
        {
            txtBoxPrdtName.Text = "";
            txtBoxPrdtCode.Text = "";
            txtBoxPrdtName.Focus();
        }
    }
}
