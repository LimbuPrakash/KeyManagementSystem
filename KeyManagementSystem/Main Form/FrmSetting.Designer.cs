namespace KeyManagementSystem
{
    partial class FrmSetting
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSetting));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnKey = new System.Windows.Forms.Button();
            this.btnLender = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bttnPrdt = new System.Windows.Forms.Button();
            this.usrFrmPrdtReg1 = new KeyManagementSystem.UsrFrmPrdtReg();
            this.usrFrmKey1 = new KeyManagementSystem.UsrFrmKey();
            this.usrFrmLender1 = new KeyManagementSystem.UsrFrmLender();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(65)))), ((int)(((byte)(51)))));
            this.panel1.Controls.Add(this.bttnPrdt);
            this.panel1.Controls.Add(this.btnKey);
            this.panel1.Controls.Add(this.btnLender);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(175, 290);
            this.panel1.TabIndex = 1;
            // 
            // btnKey
            // 
            this.btnKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(65)))), ((int)(((byte)(51)))));
            this.btnKey.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKey.FlatAppearance.BorderSize = 0;
            this.btnKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKey.Font = new System.Drawing.Font("Meiryo", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKey.ForeColor = System.Drawing.Color.White;
            this.btnKey.Location = new System.Drawing.Point(8, 108);
            this.btnKey.Name = "btnKey";
            this.btnKey.Size = new System.Drawing.Size(161, 36);
            this.btnKey.TabIndex = 2;
            this.btnKey.Text = "キー";
            this.btnKey.UseVisualStyleBackColor = false;
            this.btnKey.Click += new System.EventHandler(this.btnKey_Click);
            // 
            // btnLender
            // 
            this.btnLender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(65)))), ((int)(((byte)(51)))));
            this.btnLender.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLender.FlatAppearance.BorderSize = 0;
            this.btnLender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLender.Font = new System.Drawing.Font("Meiryo", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLender.ForeColor = System.Drawing.Color.White;
            this.btnLender.Location = new System.Drawing.Point(8, 51);
            this.btnLender.Name = "btnLender";
            this.btnLender.Size = new System.Drawing.Size(161, 36);
            this.btnLender.TabIndex = 1;
            this.btnLender.Text = "スタッフ";
            this.btnLender.UseVisualStyleBackColor = false;
            this.btnLender.Click += new System.EventHandler(this.btnLender_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.usrFrmLender1);
            this.panel2.Controls.Add(this.usrFrmKey1);
            this.panel2.Controls.Add(this.usrFrmPrdtReg1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(175, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(460, 290);
            this.panel2.TabIndex = 0;
            // 
            // bttnPrdt
            // 
            this.bttnPrdt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(65)))), ((int)(((byte)(51)))));
            this.bttnPrdt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bttnPrdt.FlatAppearance.BorderSize = 0;
            this.bttnPrdt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bttnPrdt.Font = new System.Drawing.Font("Meiryo", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttnPrdt.ForeColor = System.Drawing.Color.White;
            this.bttnPrdt.Location = new System.Drawing.Point(8, 165);
            this.bttnPrdt.Name = "bttnPrdt";
            this.bttnPrdt.Size = new System.Drawing.Size(161, 36);
            this.bttnPrdt.TabIndex = 3;
            this.bttnPrdt.Text = "品物";
            this.bttnPrdt.UseVisualStyleBackColor = false;
            this.bttnPrdt.Click += new System.EventHandler(this.bttnPrdt_Click);
            // 
            // usrFrmPrdtReg1
            // 
            this.usrFrmPrdtReg1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(202)))), ((int)(((byte)(190)))));
            this.usrFrmPrdtReg1.Location = new System.Drawing.Point(0, 0);
            this.usrFrmPrdtReg1.Name = "usrFrmPrdtReg1";
            this.usrFrmPrdtReg1.Size = new System.Drawing.Size(460, 290);
            this.usrFrmPrdtReg1.TabIndex = 0;
            // 
            // usrFrmKey1
            // 
            this.usrFrmKey1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(202)))), ((int)(((byte)(190)))));
            this.usrFrmKey1.Location = new System.Drawing.Point(0, 0);
            this.usrFrmKey1.Name = "usrFrmKey1";
            this.usrFrmKey1.Size = new System.Drawing.Size(460, 290);
            this.usrFrmKey1.TabIndex = 1;
            // 
            // usrFrmLender1
            // 
            this.usrFrmLender1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(202)))), ((int)(((byte)(190)))));
            this.usrFrmLender1.Location = new System.Drawing.Point(0, 0);
            this.usrFrmLender1.Name = "usrFrmLender1";
            this.usrFrmLender1.Size = new System.Drawing.Size(460, 290);
            this.usrFrmLender1.TabIndex = 2;
            // 
            // FrmSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(202)))), ((int)(((byte)(190)))));
            this.ClientSize = new System.Drawing.Size(635, 290);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FrmSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "鍵管理システム";
            this.Load += new System.EventHandler(this.FrmSetting_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnKey;
        private System.Windows.Forms.Button btnLender;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button bttnPrdt;
        private UsrFrmPrdtReg usrFrmPrdtReg1;
        private UsrFrmKey usrFrmKey1;
        private UsrFrmLender usrFrmLender1;
    }
}