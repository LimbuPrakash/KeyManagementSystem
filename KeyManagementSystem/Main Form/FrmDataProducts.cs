using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class FrmDataProducts : Form
    {
        public FrmDataProducts()
        {
            InitializeComponent();

            ConfigureDataGridView();  // Configure dataGridView1
        }

        public void showDateInLablesPrdt(DateTime fromDate, DateTime toDate)
        {
            // Set the text of the labels with the formatted dates
            lblFromDatePrdt.Text = fromDate.ToString("yyyy/MM/dd");
            lblToDatePrdt.Text = toDate.ToString("yyyy/MM/dd");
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

        public void ShowDataInRangePrdt(DateTime fromDate, DateTime toDate)
        {
            // Convert date values to strings in the format "yyyy/MM/dd"
            string fromDateString = fromDate.ToString("yyyy/MM/dd");
            string toDateString = toDate.ToString("yyyy/MM/dd");

            // SQL query to select data within the date range and order by DateProduct
            string selectQuery = "SELECT DateProduct, ProductName, Quantity, PersonName, Department " +
                                 "FROM TblProductReg " +
                                 "WHERE DateProduct BETWEEN @fromDate AND @toDate " +
                                 "ORDER BY DateProduct ASC"; // Order by DateProduct
            OleDbParameter[] parameters = new OleDbParameter[]
            {
                new OleDbParameter("@fromDate", fromDateString),
                new OleDbParameter("@toDate", toDateString)
            };
            DataTable dataTable = DatabaseConfig.Retrieve(selectQuery, parameters);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                dataGridView1.DataSource = dataTable;
            }
            else
            {
                MessageBox.Show("選択した日付範囲内にデータが見つかりませんでした。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = null;
            }
        }

        private void ExportToExcel()
        {
            try
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    Microsoft.Office.Interop.Excel.Application msExcel = new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook workbook = msExcel.Workbooks.Add(Type.Missing);
                    Microsoft.Office.Interop.Excel.Worksheet worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets[1];

                    // Export column headers
                    for (int i = 1; i < dataGridView1.Columns.Count; i++)
                    {
                        msExcel.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText;
                    }

                    // Export data rows
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        for (int j = 1; j < dataGridView1.Columns.Count; j++)
                        {
                            var cellValue = dataGridView1.Rows[i].Cells[j].Value;

                            // Handle Null or DBNull values safely
                            if (cellValue == null || cellValue == DBNull.Value)
                            {
                                msExcel.Cells[i + 2, j + 1] = ""; // Assign an empty string for DBNull values
                            }
                            else
                            {
                                // Handle specific formatting for different columns
                                if (dataGridView1.Columns[j].DataPropertyName == "DateProduct")
                                {
                                    // Export only the date part for EntryDate
                                    DateTime dateValue = Convert.ToDateTime(cellValue);
                                    msExcel.Cells[i + 2, j + 1] = dateValue.ToString("yyyy/MM/dd");
                                }
                                else
                                {
                                    // For other columns, export the raw value
                                    msExcel.Cells[i + 2, j + 1] = cellValue?.ToString();
                                }
                            }
                        }
                    }
                    // Formatting the Excel sheet
                    msExcel.Columns.AutoFit();
                    msExcel.Rows.AutoFit();
                    msExcel.Columns.Font.Size = 11;

                    // Make Excel visible
                    msExcel.Visible = true;

                    // Release COM objects
                    ReleaseObject(worksheet);
                    ReleaseObject(workbook);
                    ReleaseObject(msExcel);
                }
                else
                {
                    MessageBox.Show("データが見つかりませんでした。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("データをエクセルに出力中にエラーが発生しました: " + ex.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReleaseObject(object obj) // Helper method to release COM objects
        {
            try
            {
                if (obj != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                    obj = null;
                }
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Error releasing object: " + ex.Message);
            }
            finally
            {
                GC.Collect();
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }
    }
}
