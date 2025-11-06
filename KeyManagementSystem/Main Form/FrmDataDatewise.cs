using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class FrmDataDatewise : Form
    {
        public FrmDataDatewise()
        {
            InitializeComponent();

            ConfigureDataGridView();
        }

        public void showDateInLables(DateTime fromDate, DateTime toDate)
        {
            // Set the text of the labels with the formatted dates
            lblFromDate.Text = fromDate.ToString("yyyy/MM/dd");
            lblToDate.Text = toDate.ToString("yyyy/MM/dd");
        }

        private void ConfigureDataGridView()
        {
            // Set AutoGenerateColumns to false to manually define columns
            dataGridView1.AutoGenerateColumns = false;

            // Clear existing columns
            dataGridView1.Columns.Clear();

            // Add only the required columns with the desired formats
            var entryDateColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EntryDate",
                HeaderText = "日付",
                DefaultCellStyle = { Format = "yyyy/MM/dd" } // Set date format
            };

            var lenderNameColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LenderName",
                HeaderText = "名前"
            };

            var keyNameColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "KeyName",
                HeaderText = "鍵名"
            };

            var lendTimeColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LendTime",
                HeaderText = "借時刻",
                DefaultCellStyle = { Format = "h:mm tt" } // Set time format
            };

            var returnTimeColumn = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ReturnTime",
                HeaderText = "返却時刻",
                DefaultCellStyle = { Format = "h:mm tt" } // Set time format
            };

            // Add columns to DataGridView
            dataGridView1.Columns.Add(entryDateColumn);
            dataGridView1.Columns.Add(lenderNameColumn);
            dataGridView1.Columns.Add(keyNameColumn);
            dataGridView1.Columns.Add(lendTimeColumn);
            dataGridView1.Columns.Add(returnTimeColumn);
        }

        public void ShowDataInRange(DateTime fromDate, DateTime toDate)
        {
            // Convert date values to strings in the format "yyyy/MM/dd"
            string fromDateString = fromDate.ToString("yyyy/MM/dd");
            string toDateString = toDate.ToString("yyyy/MM/dd");

            // SQL query to select data within the date range and order by EntryDate and LendTime
            string selectQuery = "SELECT EntryDate, LenderName, KeyName, LendTime, ReturnTime " +
                                 "FROM tblKeyRecord " +
                                 "WHERE EntryDate BETWEEN @fromDate AND @toDate " +
                                 "ORDER BY EntryDate ASC, LendTime ASC"; // Order by EntryDate and LendTime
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
                dataGridView1.DataSource = null;
                MessageBox.Show("選択した日付範囲内にデータが見つかりませんでした。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    for (int i = 0; i < dataGridView1.Columns.Count; i++)
                    {
                        msExcel.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText;
                    }

                    // Export data rows
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridView1.Columns.Count; j++)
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
                                if (dataGridView1.Columns[j].DataPropertyName == "EntryDate")
                                {
                                    // Export only the date part for EntryDate
                                    DateTime dateValue = Convert.ToDateTime(cellValue);
                                    msExcel.Cells[i + 2, j + 1] = dateValue.ToString("yyyy/MM/dd");
                                }
                                else if (dataGridView1.Columns[j].DataPropertyName == "LendTime" || dataGridView1.Columns[j].DataPropertyName == "ReturnTime")
                                {
                                    // Export only the time part for LendTime and ReturnTime
                                    DateTime timeValue = Convert.ToDateTime(cellValue);
                                    msExcel.Cells[i + 2, j + 1] = timeValue.ToString("h:mm tt");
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
