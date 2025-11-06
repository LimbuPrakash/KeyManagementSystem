using System;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class FrmDateEntry : Form
    {
        public DateTime FromDate { get; private set; }
        public DateTime ToDate { get; private set; }

        private FrmMain _frmMain;
        public FrmDateEntry(FrmMain frmMain)
        {
            InitializeComponent();
            _frmMain = frmMain;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            // Get the selected dates from the DateTimePickers controls
            FromDate = dateTimePicker1.Value;
            ToDate = dateTimePicker2.Value;

            // Create an instance of FrmDataDatewise and FrmDataProducts pass the dates
            FrmDataDatewise frmDataDatewise = new FrmDataDatewise();
            FrmDataProducts frmDataProducts = new FrmDataProducts();

            //UsrFrmKy KyFrm = usrFrmKy1 as UsrFrmKy;

            if (_frmMain.UsrFrmKyControl.Visible)
            {
                frmDataDatewise.ShowDataInRange(FromDate, ToDate);

                // Set the label values on FrmDataDatewise
                frmDataDatewise.showDateInLables(FromDate, ToDate);

                // Hide this form
                frmDataDatewise.Show();
                this.Hide();
            }
            else
            {
                frmDataProducts.ShowDataInRangePrdt(FromDate, ToDate);

                // Set the label values on frmDataProducts
                frmDataProducts.showDateInLablesPrdt(FromDate, ToDate);

                // Hide this form
                frmDataProducts.Show();
                this.Hide();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
