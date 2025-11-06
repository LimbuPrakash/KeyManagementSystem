using System;
using System.Data;
using System.Data.OleDb;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class UsrFrmKy : UserControl
    {
        //For Timer
        private TimerManager timerManager;

        public UsrFrmKy()
        {
            InitializeComponent();

            ConfigureDataGridView();

            // Call the loadTodayData
            loadTodayData();

            // Initialize the ClearTimerManager with a 1-second interval and define the action to clear controls
            timerManager = new TimerManager(1000, clearControls);

            txtBxLenderCode.Focus();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            ConfigureDataGridView();
            loadTodayData();
        }

        public void clearControls() //Reset all controls
        {
            txtBxLenderCode.Text = "";
            lblLenderName.Text = "";
            txtBxKeyCode.Text = "";
            lblKeyName.Text = "";
            lblDateTime.Text = "";
            lblStatus.Text = "";
        }

        private async void lenderCodeEntered()
        {
            // Introduce a delay of 300 milliseconds (or adjust the delay based on your requirement)
            await Task.Delay(300);

            //SQL query to find the LenderName base on LenderCode
            string selectData = "SELECT * FROM TblLenders WHERE LenderCode = @lendcode";

            OleDbParameter[] selectParameters = new OleDbParameter[]
            {
                new OleDbParameter("@lendcode", txtBxLenderCode.Text)
            };

            DataTable dataTable = DatabaseConfig.Retrieve(selectData, selectParameters);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                //If a matching LenderCode is found, display the LenderName in lblLenderName
                lblLenderName.Text = dataTable.Rows[0]["LenderName"].ToString();
            }
            else
            {
                //If no matching LenderCode is found, display a message
                MessageBox.Show("スタッフ名前が見つかりませんでした。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //Reset the txtBxLenderCode
                clearControls();
                txtBxLenderCode.Focus();
                return;
            }
            txtBxKeyCode.Focus();
        }

        private async void keyCodeEntered()
        {
            // Introduce a delay of 300 milliseconds (or adjust the delay based on your requirement)
            await Task.Delay(300);

            // If txtBxLenderCode.Text is empty, show a message and exit
            if (string.IsNullOrEmpty(txtBxLenderCode.Text))
            {
                MessageBox.Show("最初にスタッフのQRコードをスキャンしてください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clearControls();
                txtBxLenderCode.Focus();
                return;
            }

            //SQL query to find the ************
            string searchData = "SELECT * FROM TblKeys WHERE KeyCode = @keycode";

            OleDbParameter[] searchParameters = new OleDbParameter[]
            {
                new OleDbParameter("@keycode", txtBxKeyCode.Text)
            };

            DataTable dataTable = DatabaseConfig.Retrieve(searchData, searchParameters);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                // If a matching KeyCode is found, display the KeyName and current time
                lblKeyName.Text = dataTable.Rows[0]["KeyName"].ToString();
                lblDateTime.Text = DateTime.Now.ToString("h:mm tt");
                // Call the data record method
                dataRecord();
                // Call the data refresh
                refreshData();
                // Call the timer (After 1 seconds clear all)
                timerManager.ResetTimer();
                txtBxLenderCode.Focus();
            }
            else
            {
                // If no matching KeyCode is found, display a message
                MessageBox.Show("キーコードが見つかりませんでした。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //If entered Key Code is error reset all
                clearControls();
                txtBxLenderCode.Focus();
            }
        }

        private void dataRecord()
        {
            //Query to find the most recent entry for the given key name with today's date
            string searchQuery = @"SELECT TOP 1 * FROM tblKeyRecord WHERE KeyName = @keyname AND EntryDate = @entrydate ORDER BY ID DESC"; //Newest records have the highest IDs

            OleDbParameter[] serchParameters = new OleDbParameter[]
            {
                new OleDbParameter("@keyname", lblKeyName.Text),
                new OleDbParameter("@entrydate", DateTime.Today.ToString("yyyy/MM/dd"))
            };

            DataTable dataTable = DatabaseConfig.Retrieve(searchQuery, serchParameters);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                // If a record for today exists, check its status
                string status = dataTable.Rows[0]["Status"].ToString();
                int recordId = (int)dataTable.Rows[0]["ID"]; // Get the ID of the record to update

                if (status == "Active")
                {
                    // Update the existing record to set ReturnTime and change Status to Inactive
                    string updateQuery = @"UPDATE tblKeyRecord SET ReturnTime = @retrntime, Status = 'Inactive' WHERE ID = @id";

                    OleDbParameter[] updateParameters = new OleDbParameter[]
                    {
                        new OleDbParameter("@retrntime", DateTime.Now.ToString("h:mm tt")),
                        new OleDbParameter("@id", recordId)
                    };

                    bool result = DatabaseConfig.Update(updateQuery, updateParameters);

                    if (!result)
                    {
                        MessageBox.Show("データの更新に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    lblStatus.Text = "返却";
                    return; // Exit after processing
                }
                else if (status == "Inactive")
                {
                    // Insert a new record since the current one is inactive
                    insertNewRecord();
                    return; // Exit after processing
                }
            }
            //If no record found for today; insert a new record
            insertNewRecord();
        }

        private void insertNewRecord()
        {
            string insertQuery = @"INSERT INTO tblKeyRecord (EntryDate, LenderName, KeyName, Status, LendTime) VALUES (@entrydate, @lendername, @keyname, 'Active', @lendtime)";

            OleDbParameter[] parameters = new OleDbParameter[]
            {
                new OleDbParameter("@entrydate", DateTime.Today.ToString("yyyy/MM/dd")),
                new OleDbParameter("@lendername", lblLenderName.Text),
                new OleDbParameter("@keyname", lblKeyName.Text),
                new OleDbParameter("@lendtime", DateTime.Now.ToString("h:mm tt"))
            };

            bool result = DatabaseConfig.Insert(insertQuery, parameters);

            if (!result)
            {
                MessageBox.Show("データの挿入に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // If the insert is successful, update the status label
            lblStatus.Text = "貸出";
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

        private void loadTodayData()
        {
            // Query to select today's data and sort by LendTime in ascending order
            string selectQuery = "SELECT EntryDate, LenderName, KeyName, LendTime, ReturnTime " +
                                 "FROM tblKeyRecord " +
                                 "WHERE EntryDate = @entrydate " +
                                 "ORDER BY LendTime ASC"; // Order by LendTime in ascending order

            OleDbParameter[] parameters = new OleDbParameter[]
            {
                new OleDbParameter("@entrydate", DateTime.Today.ToString("yyyy/MM/dd"))
            };

            DataTable dataTable = DatabaseConfig.Retrieve(selectQuery, parameters);

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                // Set the DataGridView data source to the DataTable
                dataGridView1.DataSource = dataTable;
            }
            else
            {
                // If no data found, clear the DataGridView
                dataGridView1.DataSource = null;
            }
        }

        private void txtBxLenderCode_TextChanged(object sender, EventArgs e)
        {
            //Check if the text lenght is exactly 6 characters
            if (txtBxLenderCode.Text.Length == 6)
            {
                //Validate if the text contains only capital letters or number
                if (System.Text.RegularExpressions.Regex.IsMatch(txtBxLenderCode.Text, "^[A-Z0-9]{6}$"))
                {
                    lenderCodeEntered(); //Trigger the event if valid
                }
                else
                {
                    MessageBox.Show("大文字または数字のみを入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    //Reset the txtBxLenderCode
                    clearControls();
                    txtBxLenderCode.Focus();
                }
            }
        }

        private void txtBxKeyCode_TextChanged(object sender, EventArgs e)
        {
            // Proceed only if the text length is exactly 6 characters
            if (txtBxKeyCode.Text.Length == 6)
            {
                // Validate the input format
                if (System.Text.RegularExpressions.Regex.IsMatch(txtBxKeyCode.Text, "^[A-Z0-9]{6}$"))
                {
                    keyCodeEntered(); // Call method if the format is correct
                }
                else
                {
                    MessageBox.Show("大文字または数字のみを入力してください。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    clearControls();
                    txtBxLenderCode.Focus();
                }
            }
        }
    }
}
