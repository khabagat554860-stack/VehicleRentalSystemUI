namespace VehicleRentalSystem
{
    partial class Form1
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
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.btnNavExit = new System.Windows.Forms.Button();
            this.btnNavSettings = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.btnNavRentals = new System.Windows.Forms.Button();
            this.btnNavCustomers = new System.Windows.Forms.Button();
            this.btnNavVehicles = new System.Windows.Forms.Button();
            this.pnlContent = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(38)))), ((int)(((byte)(59)))));
            this.pnlHeader.Controls.Add(this.lblDbStatus);
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1134, 55);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblDbStatus
            // 
            this.lblDbStatus.AutoSize = true;
            this.lblDbStatus.BackColor = System.Drawing.Color.White;
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDbStatus.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblDbStatus.Location = new System.Drawing.Point(929, 19);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.Size = new System.Drawing.Size(159, 17);
            this.lblDbStatus.TabIndex = 1;
            this.lblDbStatus.Text = "[  Status: DB Connected]";
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppTitle.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblAppTitle.Location = new System.Drawing.Point(28, 19);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(322, 21);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "VEHICLE RENTAL MANAGEMENT SYSTEM";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(50)))), ((int)(((byte)(72)))));
            this.pnlSidebar.Controls.Add(this.btnNavExit);
            this.pnlSidebar.Controls.Add(this.btnNavSettings);
            this.pnlSidebar.Controls.Add(this.btnNavReports);
            this.pnlSidebar.Controls.Add(this.btnNavRentals);
            this.pnlSidebar.Controls.Add(this.btnNavCustomers);
            this.pnlSidebar.Controls.Add(this.btnNavVehicles);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 55);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 606);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnNavExit
            // 
            this.btnNavExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavExit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavExit.ForeColor = System.Drawing.Color.White;
            this.btnNavExit.Location = new System.Drawing.Point(0, 561);
            this.btnNavExit.Name = "btnNavExit";
            this.btnNavExit.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavExit.Size = new System.Drawing.Size(200, 45);
            this.btnNavExit.TabIndex = 5;
            this.btnNavExit.Text = "Exit";
            this.btnNavExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavExit.UseVisualStyleBackColor = true;
            // 
            // btnNavSettings
            // 
            this.btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavSettings.ForeColor = System.Drawing.Color.White;
            this.btnNavSettings.Location = new System.Drawing.Point(0, 219);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavSettings.Size = new System.Drawing.Size(200, 45);
            this.btnNavSettings.TabIndex = 4;
            this.btnNavSettings.Text = "Settings";
            this.btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSettings.UseVisualStyleBackColor = true;
            // 
            // btnNavReports
            // 
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavReports.ForeColor = System.Drawing.Color.White;
            this.btnNavReports.Location = new System.Drawing.Point(0, 168);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavReports.Size = new System.Drawing.Size(200, 45);
            this.btnNavReports.TabIndex = 3;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.UseVisualStyleBackColor = true;
            // 
            // btnNavRentals
            // 
            this.btnNavRentals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRentals.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavRentals.ForeColor = System.Drawing.Color.White;
            this.btnNavRentals.Location = new System.Drawing.Point(0, 117);
            this.btnNavRentals.Name = "btnNavRentals";
            this.btnNavRentals.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavRentals.Size = new System.Drawing.Size(200, 45);
            this.btnNavRentals.TabIndex = 2;
            this.btnNavRentals.Text = "Rentals";
            this.btnNavRentals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRentals.UseVisualStyleBackColor = true;
            // 
            // btnNavCustomers
            // 
            this.btnNavCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCustomers.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavCustomers.ForeColor = System.Drawing.Color.White;
            this.btnNavCustomers.Location = new System.Drawing.Point(0, 66);
            this.btnNavCustomers.Name = "btnNavCustomers";
            this.btnNavCustomers.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavCustomers.Size = new System.Drawing.Size(200, 45);
            this.btnNavCustomers.TabIndex = 1;
            this.btnNavCustomers.Text = "Customers";
            this.btnNavCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCustomers.UseVisualStyleBackColor = true;
            // 
            // btnNavVehicles
            // 
            this.btnNavVehicles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavVehicles.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavVehicles.ForeColor = System.Drawing.Color.White;
            this.btnNavVehicles.Location = new System.Drawing.Point(0, 15);
            this.btnNavVehicles.Name = "btnNavVehicles";
            this.btnNavVehicles.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavVehicles.Size = new System.Drawing.Size(200, 45);
            this.btnNavVehicles.TabIndex = 0;
            this.btnNavVehicles.Text = "Vehicles";
            this.btnNavVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavVehicles.UseVisualStyleBackColor = true;
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(200, 55);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(934, 606);
            this.pnlContent.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1134, 661);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.Label lblAppTitle;
        private Guna.UI2.WinForms.Guna2GradientPanel pnlSidebar;
        private System.Windows.Forms.Button btnNavVehicles;
        private System.Windows.Forms.Button btnNavExit;
        private System.Windows.Forms.Button btnNavSettings;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnNavRentals;
        private System.Windows.Forms.Button btnNavCustomers;
        private Guna.UI2.WinForms.Guna2Panel pnlContent;
    }
}

