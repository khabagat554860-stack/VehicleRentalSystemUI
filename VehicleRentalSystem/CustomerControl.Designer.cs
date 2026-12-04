namespace VehicleRentalSystem
{
    partial class CustomerControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCustomerTabTitle = new System.Windows.Forms.Label();
            this.grpCustomerDetails = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblCustId = new System.Windows.Forms.Label();
            this.txtCustId = new Guna.UI2.WinForms.Guna2TextBox();
            this.SuspendLayout();
            // 
            // lblCustomerTabTitle
            // 
            this.lblCustomerTabTitle.AutoSize = true;
            this.lblCustomerTabTitle.Location = new System.Drawing.Point(20, 15);
            this.lblCustomerTabTitle.Name = "lblCustomerTabTitle";
            this.lblCustomerTabTitle.Size = new System.Drawing.Size(175, 13);
            this.lblCustomerTabTitle.TabIndex = 0;
            this.lblCustomerTabTitle.Text = "TAB: CUSTOMER MANAGEMENT";
            // 
            // grpCustomerDetails
            // 
            this.grpCustomerDetails.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpCustomerDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.grpCustomerDetails.Location = new System.Drawing.Point(177, 83);
            this.grpCustomerDetails.Name = "grpCustomerDetails";
            this.grpCustomerDetails.Size = new System.Drawing.Size(301, 86);
            this.grpCustomerDetails.TabIndex = 1;
            this.grpCustomerDetails.Text = "Customer Details";
            // 
            // lblCustId
            // 
            this.lblCustId.AutoSize = true;
            this.lblCustId.Location = new System.Drawing.Point(222, 250);
            this.lblCustId.Name = "lblCustId";
            this.lblCustId.Size = new System.Drawing.Size(65, 13);
            this.lblCustId.TabIndex = 2;
            this.lblCustId.Text = "Customer ID";
            // 
            // txtCustId
            // 
            this.txtCustId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCustId.DefaultText = "";
            this.txtCustId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCustId.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCustId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustId.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustId.Location = new System.Drawing.Point(294, 299);
            this.txtCustId.Name = "txtCustId";
            this.txtCustId.PlaceholderText = "";
            this.txtCustId.SelectedText = "";
            this.txtCustId.Size = new System.Drawing.Size(109, 46);
            this.txtCustId.TabIndex = 3;
            // 
            // CustomerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.txtCustId);
            this.Controls.Add(this.lblCustId);
            this.Controls.Add(this.grpCustomerDetails);
            this.Controls.Add(this.lblCustomerTabTitle);
            this.Name = "CustomerControl";
            this.Size = new System.Drawing.Size(920, 610);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCustomerTabTitle;
        private Guna.UI2.WinForms.Guna2GroupBox grpCustomerDetails;
        private System.Windows.Forms.Label lblCustId;
        private Guna.UI2.WinForms.Guna2TextBox txtCustId;
    }
}
