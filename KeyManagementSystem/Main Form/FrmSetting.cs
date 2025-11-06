using System;
using System.Windows.Forms;

namespace KeyManagementSystem
{
    public partial class FrmSetting : Form
    {
        public FrmSetting()
        {
            InitializeComponent();
        }

        private void btnLender_Click(object sender, EventArgs e)
        {
            usrFrmLender1.Visible = true;
            usrFrmKey1.Visible = false;
            usrFrmPrdtReg1.Visible = false;

            usrFrmLender1.txtBoxLenderNameLF.Focus();
        }

        private void btnKey_Click(object sender, EventArgs e)
        {
            usrFrmKey1.Visible = true;
            usrFrmLender1.Visible = false;
            usrFrmPrdtReg1.Visible = false;

            usrFrmKey1.txtBoxKeyNameKF.Focus();
        }

        private void FrmSetting_Load(object sender, EventArgs e)
        {
            btnLender_Click(sender, e);
        }

        private void bttnPrdt_Click(object sender, EventArgs e)
        {
            usrFrmPrdtReg1.Visible = true;
            usrFrmLender1.Visible = false;
            usrFrmKey1.Visible = false;

            usrFrmPrdtReg1.txtBoxPrdtName.Focus();
        }
    }
}
