using System;
using System.Data;
using System.Data.OleDb;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class UsrFrmProduct : UserControl
    {
        public UsrFrmProduct()
        {
            InitializeComponent();

            txtBxProductCode.KeyDown += txtBxProductCode_KeyDown;

            ConfigureDataGridView();
            FillcmbBxProductWithData();
            FillcmbBxDepartWithData();
            displayData();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            ConfigureDataGridView();
            FillcmbBxProductWithData();
            displayData();
        }

        public void clearControls()
        {
            txtBxNameCode.Text = "";
            lblLenderNamePrdct.Text = "";
            txtBxProductCode.Text = "";
            cmbBxProduct.Text = "";
            txtBxNumber.Text = "";
            cmbBxDepart.Text = "";
        }

        private void txtBxNameCode_TextChanged(object sender, EventArgs e)
        {
            //Check if the text lenght is exactly 6 characters
            if (txtBxNameCode.Text.Length == 6)
            {
                //Validate if the text contains only capital letters or number
                if (System.Text.RegularExpressions.Regex.IsMatch(txtBxNameCode.Text, "^[A-Z0-9]{6}$"))
                {
                    txtBxNameCodeEntered(); //Trigger the event if valid
                }
                else
                {
                    MessageBox.Show("大文字または数字のみを入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    //Reset the txtBxLenderCode
                    clearControls();
                    txtBxNameCode.Focus();
                }
            }
        }

        private async void txtBxNameCodeEntered()
        {
            // Introduce a delay of 300 milliseconds (or adjust the delay based on your requirement)
            await Task.Delay(300);

            //SQL query to find the LenderName base on LenderCode
            string selectData = "SELECT * FROM TblLenders WHERE LenderCode = @lendcode";

            OleDbParameter[] selectParameters = new OleDbParameter[]
            {
                new OleDbParameter("@lendcode", txtBxNameCode.Text)
            };
            DataTable dataTable = DatabaseConfig.Retrieve(selectData, selectParameters);
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                // If a matching LenderCode is found, display the LenderName in lblLenderName
                lblLenderNamePrdct.Text = dataTable.Rows[0]["LenderName"].ToString();
            }
            else
            {
                // If no matching LenderCode is found, display a message
                MessageBox.Show("スタッフ名前が見つかりませんでした。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Reset the txtBxLenderCode
                clearControls();
                txtBxNameCode.Focus();
                return;
            }
            txtBxProductCode.Focus();
        }

        private void txtBxProductCode_KeyDown(object sender, KeyEventArgs e)
        {
            // Check if the barcode scan is completed (usually enter key or return)
            if (e.KeyCode == Keys.Enter)
            {
                string productCode = txtBxProductCode.Text.Trim();

                if (!string.IsNullOrEmpty(productCode))
                {
                    SearchProductAndAddToComboBox(productCode);
                }
            }
        }

        private void SearchProductAndAddToComboBox(string productCode)
        {
            string selectQuery = "SELECT ProductName FROM TblProduct WHERE ProductCode = @productCode";

            OleDbParameter[] selectParameters = new OleDbParameter[]
            {
                new OleDbParameter("@productCode", productCode)
            };

            DataTable dataTable = DatabaseConfig.Retrieve(selectQuery, selectParameters);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                string productName = dataTable.Rows[0]["ProductName"].ToString();
                // Check if the product name is already in the ComboBox
                if (!cmbBxProduct.Items.Contains(productName))
                {
                    cmbBxProduct.Items.Add(productName);
                }
                // Select the added item
                cmbBxProduct.SelectedItem = productName;
                txtBxNumber.Focus();
            }
            else
            {
                MessageBox.Show("品物が見つかりませんでした.", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clearControls();
                txtBxNameCode.Focus();
            }
        }

        private void txtBxProductCode_TextChanged(object sender, EventArgs e)
        {
            string input = txtBxProductCode.Text;

            // Convert to half-width characters if the input contains full-width characters
            string convertedText = ConvertToHalfWidth(input);

            // Update the textbox with the converted value if any conversion took place
            if (input != convertedText)
            {
                txtBxProductCode.Text = convertedText;
                // Optionally, move the cursor to the end of the text after updating
                txtBxProductCode.SelectionStart = txtBxProductCode.Text.Length;
            }
        }

        private void FillcmbBxProductWithData()
        {
            // Clear existing items in the ComboBox
            cmbBxProduct.Items.Clear();

            // SQL query to get the new data (assuming from a database)
            string selectQuery = "SELECT ProductName FROM TblProduct";

            DataTable dataTable = DatabaseConfig.Retrieve(selectQuery, null);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                // Loop through the result set and add items to the ComboBox
                foreach (DataRow row in dataTable.Rows)
                {
                    cmbBxProduct.Items.Add(row["ProductName"].ToString());
                }
            }
            else
            {
                MessageBox.Show("品物が見つかりませんでした。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillcmbBxDepartWithData()
        {
            // Clear existing items in the ComboBox
            cmbBxDepart.Items.Clear();

            // SQL query to get the new data (assuming from a database)
            string selectQuery = "SELECT DepartName FROM TblDepart";

            DataTable dataTable = DatabaseConfig.Retrieve(selectQuery, null);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                // Loop through the result set and add items to the ComboBox
                foreach (DataRow row in dataTable.Rows)
                {
                    cmbBxDepart.Items.Add(row["DepartName"].ToString());
                }
            }
            else
            {
                MessageBox.Show("部署が見つかりませんでした。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            // Set AutoGenerateColumns to false to manually define columns
            dataGridView1.AutoGenerateColumns = false;

            // Clear existing columns
            dataGridView1.Columns.Clear();

            // Ensure the DataGridView is set to not automatically adjust column sizes
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // Add only the required columns with the desired formats
            var IDcolumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ID",
                HeaderText = "ID",
                Width = 0
            };

            var dateProductcolumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DateProduct",
                HeaderText = "日付",
                DefaultCellStyle = { Format = "yyyy/MM/dd" }, // Set date format
                Width = 100
            };

            var productNameColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "品物",
                Width = 150
            };

            var quantityColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "個数",
                Width = 60
            };

            var personNameColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PersonName",
                HeaderText = "名前",
                Width = 109
            };

            var departmentColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Department",
                HeaderText = "部署",
                Width = 108
            };

            // Add columns to DataGridView
            dataGridView1.Columns.Add(IDcolumn);
            dataGridView1.Columns.Add(dateProductcolumn);
            dataGridView1.Columns.Add(productNameColumn);
            dataGridView1.Columns.Add(quantityColumn);
            dataGridView1.Columns.Add(personNameColumn);
            dataGridView1.Columns.Add(departmentColumn);

            dataGridView1.Columns[0].Visible = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (lblLenderNamePrdct.Text == "" || cmbBxProduct.SelectedIndex == -1 || txtBxNumber.Text == "" || cmbBxDepart.SelectedIndex == -1)
            {
                MessageBox.Show("全ての空白フィールドに入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string insertQuery = "INSERT INTO TblProductReg (DateProduct, ProductName, Quantity, PersonName, Department) VALUES (@DtPrdct, @PrdctName, @Qnty, @PrsnName, @DprtMent)";

                OleDbParameter[] insertParameters = new OleDbParameter[]
                {
                    new OleDbParameter("@DtPrdct", DateTime.Today.ToString("yyyy/MM/dd")), // Use current date
                    new OleDbParameter("@PrdctName", cmbBxProduct.SelectedItem),
                    new OleDbParameter("@Qnty", txtBxNumber.Text),
                    new OleDbParameter("@PrsnName", lblLenderNamePrdct.Text),
                    new OleDbParameter("@DprtMent", cmbBxDepart.SelectedItem)
                };

                bool result = DatabaseConfig.Insert(insertQuery, insertParameters);

                if (result)
                {
                    displayData();
                    // Clear controls
                    clearControls();
                    //MessageBox.Show("データは正常に登録されました。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    displayData();
                    // Clear controls 
                    clearControls();
                    MessageBox.Show("データの登録に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            txtBxNameCode.Focus();
        }

        private void displayData()
        {
            string selectQuery = "SELECT * FROM TblProductReg WHERE MONTH(DateProduct) = @dtProduct ORDER BY DateProduct ASC";

            OleDbParameter[] selectParameters = new OleDbParameter[]
            {
                new OleDbParameter("@dtProduct", DateTime.Now.Month.ToString())
            };
            DataTable dataTable = DatabaseConfig.Retrieve(selectQuery, selectParameters);
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                // Set the DataGridView data source to the DataTable
                dataGridView1.DataSource = dataTable;
            }
            else
            {
                // Clear the DataGridView if no data is found
                dataGridView1.DataSource = null;
            }
        }

        // Variable to store the selected ID for update/delete operations
        private int selectedID = 0;

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                selectedID = (int)selectedRow.Cells[0].Value;

                cmbBxProduct.Text = selectedRow.Cells[2].Value.ToString();
                txtBxNumber.Text = selectedRow.Cells[3].Value.ToString();
                lblLenderNamePrdct.Text = selectedRow.Cells[4].Value.ToString();
                cmbBxDepart.Text = selectedRow.Cells[5].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Check if required fields are filled
            if (lblLenderNamePrdct.Text == "" || cmbBxProduct.SelectedIndex == -1 || txtBxNumber.Text == "" || cmbBxDepart.SelectedIndex == -1)
            {
                MessageBox.Show("最初に更新される項目を選択してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FrmPWordConfirm frmPWordConfirm = new FrmPWordConfirm();
            frmPWordConfirm.ShowDialog();

            // Check if the password exists in the TblUsers table
            if (frmPWordConfirm.IsPasswordValid)
            {
                 string updateQuery = "UPDATE TblProductReg SET DateProduct = @DtPrdct, ProductName = @PrdctName, Quantity = @Qnty, PersonName = @PrsnName, Department = @DprtMent WHERE ID = @id";

                OleDbParameter[] updateParameters = new OleDbParameter[]
                {
                    new OleDbParameter("@DtPrdct", DateTime.Today.ToString("yyyy/MM/dd")), // Use current date
                    new OleDbParameter("@PrdctName", cmbBxProduct.SelectedItem),
                    new OleDbParameter("@Qnty", txtBxNumber.Text),
                    new OleDbParameter("@PrsnName", lblLenderNamePrdct.Text),
                    new OleDbParameter("@DprtMent", cmbBxDepart.SelectedItem),
                    new OleDbParameter("@id", selectedID)
                };
                bool result = DatabaseConfig.Update(updateQuery, updateParameters);
                if (result)
                {
                    displayData();
                    // Clear controls
                    clearControls();
                    MessageBox.Show("選択したデータを更新されました。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    displayData();
                    // Clear controls 
                    clearControls();
                    MessageBox.Show("データの更新に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                txtBxNameCode.Focus();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Check if required fields are filled
            if (lblLenderNamePrdct.Text == "" || cmbBxProduct.SelectedIndex == -1 || txtBxNumber.Text == "" || cmbBxDepart.SelectedIndex == -1)
            {
                MessageBox.Show("最初に削除される項目を選択してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FrmPWordConfirm frmPWordConfirm = new FrmPWordConfirm();
            frmPWordConfirm.ShowDialog();

            // Check if the password exists in the TblUsers table
            if (frmPWordConfirm.IsPasswordValid)
            {
                string deleteQuery = "DELETE FROM TblProductReg WHERE ID = @id";

                OleDbParameter[] deleteParameters = new OleDbParameter[]
                {
                    new OleDbParameter("@id", selectedID)
                };
                bool result = DatabaseConfig.Delete(deleteQuery, deleteParameters);
                if (result)
                {
                    displayData();
                    // Clear controls 
                    clearControls();
                    MessageBox.Show("選択したデータを削除されました。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    displayData();
                    // Clear controls 
                    clearControls();
                    MessageBox.Show("データの削除に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                txtBxNameCode.Focus();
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
    }
}
