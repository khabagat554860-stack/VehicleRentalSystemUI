namespace VehicleRentalSystem
{
    partial class VehicleControl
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
            this.lblTabTitle = new System.Windows.Forms.Label();
            this.pnlVehicleForm = new Guna.UI2.WinForms.Guna2Panel();
            this.lblFormHeader = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.txtVehicleId = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtBrandModel = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlateNo = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.txtRatePerDay = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblAvail = new System.Windows.Forms.Label();
            this.chkAvailable = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlInventory = new Guna.UI2.WinForms.Guna2Panel();
            this.lblInventoryHeader = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchId = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblSort = new System.Windows.Forms.Label();
            this.cmbSortBy = new System.Windows.Forms.ComboBox();
            this.btnSort = new System.Windows.Forms.Button();
            this.pnlVehicleForm.SuspendLayout();
            this.pnlInventory.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTabTitle
            // 
            this.lblTabTitle.AutoSize = true;
            this.lblTabTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTabTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblTabTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTabTitle.Name = "lblTabTitle";
            this.lblTabTitle.Size = new System.Drawing.Size(219, 20);
            this.lblTabTitle.TabIndex = 0;
            this.lblTabTitle.Text = "TAB: VEHICLE MANAGEMENT";
            // 
            // pnlVehicleForm
            // 
            this.pnlVehicleForm.BackColor = System.Drawing.Color.White;
            this.pnlVehicleForm.Controls.Add(this.btnClear);
            this.pnlVehicleForm.Controls.Add(this.btnDelete);
            this.pnlVehicleForm.Controls.Add(this.btnUpdate);
            this.pnlVehicleForm.Controls.Add(this.btnAdd);
            this.pnlVehicleForm.Controls.Add(this.chkAvailable);
            this.pnlVehicleForm.Controls.Add(this.lblAvail);
            this.pnlVehicleForm.Controls.Add(this.txtRatePerDay);
            this.pnlVehicleForm.Controls.Add(this.lblRate);
            this.pnlVehicleForm.Controls.Add(this.txtPlateNo);
            this.pnlVehicleForm.Controls.Add(this.lblPlate);
            this.pnlVehicleForm.Controls.Add(this.txtBrandModel);
            this.pnlVehicleForm.Controls.Add(this.lblModel);
            this.pnlVehicleForm.Controls.Add(this.txtVehicleId);
            this.pnlVehicleForm.Controls.Add(this.lblId);
            this.pnlVehicleForm.Controls.Add(this.lblFormHeader);
            this.pnlVehicleForm.Location = new System.Drawing.Point(20, 60);
            this.pnlVehicleForm.Name = "pnlVehicleForm";
            this.pnlVehicleForm.Size = new System.Drawing.Size(310, 540);
            this.pnlVehicleForm.TabIndex = 1;
            // 
            // lblFormHeader
            // 
            this.lblFormHeader.AutoSize = true;
            this.lblFormHeader.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormHeader.Location = new System.Drawing.Point(15, 15);
            this.lblFormHeader.Name = "lblFormHeader";
            this.lblFormHeader.Size = new System.Drawing.Size(110, 20);
            this.lblFormHeader.TabIndex = 0;
            this.lblFormHeader.Text = "Vehicle Details";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId.Location = new System.Drawing.Point(15, 60);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(57, 13);
            this.lblId.TabIndex = 1;
            this.lblId.Text = "Vehicle ID";
            // 
            // txtVehicleId
            // 
            this.txtVehicleId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtVehicleId.DefaultText = "";
            this.txtVehicleId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtVehicleId.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtVehicleId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtVehicleId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtVehicleId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtVehicleId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVehicleId.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtVehicleId.Location = new System.Drawing.Point(15, 88);
            this.txtVehicleId.Name = "txtVehicleId";
            this.txtVehicleId.PlaceholderText = "";
            this.txtVehicleId.SelectedText = "";
            this.txtVehicleId.Size = new System.Drawing.Size(275, 28);
            this.txtVehicleId.TabIndex = 2;
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModel.Location = new System.Drawing.Point(15, 130);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(75, 13);
            this.lblModel.TabIndex = 3;
            this.lblModel.Text = "Brand/Model";
            // 
            // txtBrandModel
            // 
            this.txtBrandModel.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBrandModel.DefaultText = "";
            this.txtBrandModel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtBrandModel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtBrandModel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBrandModel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBrandModel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtBrandModel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBrandModel.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtBrandModel.Location = new System.Drawing.Point(15, 156);
            this.txtBrandModel.Name = "txtBrandModel";
            this.txtBrandModel.PlaceholderText = "";
            this.txtBrandModel.SelectedText = "";
            this.txtBrandModel.Size = new System.Drawing.Size(275, 28);
            this.txtBrandModel.TabIndex = 4;
            // 
            // lblPlate
            // 
            this.lblPlate.AutoSize = true;
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlate.Location = new System.Drawing.Point(15, 200);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(50, 13);
            this.lblPlate.TabIndex = 5;
            this.lblPlate.Text = "Plate No";
            // 
            // txtPlateNo
            // 
            this.txtPlateNo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPlateNo.DefaultText = "";
            this.txtPlateNo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPlateNo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPlateNo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPlateNo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPlateNo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPlateNo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlateNo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPlateNo.Location = new System.Drawing.Point(15, 225);
            this.txtPlateNo.Name = "txtPlateNo";
            this.txtPlateNo.PlaceholderText = "";
            this.txtPlateNo.SelectedText = "";
            this.txtPlateNo.Size = new System.Drawing.Size(275, 28);
            this.txtPlateNo.TabIndex = 6;
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(15, 270);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(60, 13);
            this.lblRate.TabIndex = 7;
            this.lblRate.Text = "Rate / Day";
            // 
            // txtRatePerDay
            // 
            this.txtRatePerDay.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRatePerDay.DefaultText = "";
            this.txtRatePerDay.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtRatePerDay.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtRatePerDay.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtRatePerDay.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtRatePerDay.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtRatePerDay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRatePerDay.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtRatePerDay.Location = new System.Drawing.Point(15, 295);
            this.txtRatePerDay.Name = "txtRatePerDay";
            this.txtRatePerDay.PlaceholderText = "";
            this.txtRatePerDay.SelectedText = "";
            this.txtRatePerDay.Size = new System.Drawing.Size(275, 28);
            this.txtRatePerDay.TabIndex = 8;
            // 
            // lblAvail
            // 
            this.lblAvail.AutoSize = true;
            this.lblAvail.Location = new System.Drawing.Point(15, 340);
            this.lblAvail.Name = "lblAvail";
            this.lblAvail.Size = new System.Drawing.Size(50, 13);
            this.lblAvail.TabIndex = 9;
            this.lblAvail.Text = "Available";
            // 
            // chkAvailable
            // 
            this.chkAvailable.AutoSize = true;
            this.chkAvailable.Checked = true;
            this.chkAvailable.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.chkAvailable.CheckedState.BorderRadius = 0;
            this.chkAvailable.CheckedState.BorderThickness = 0;
            this.chkAvailable.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.chkAvailable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAvailable.Location = new System.Drawing.Point(15, 365);
            this.chkAvailable.Name = "chkAvailable";
            this.chkAvailable.Size = new System.Drawing.Size(50, 20);
            this.chkAvailable.TabIndex = 10;
            this.chkAvailable.Text = "Yes";
            this.chkAvailable.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.chkAvailable.UncheckedState.BorderRadius = 0;
            this.chkAvailable.UncheckedState.BorderThickness = 0;
            this.chkAvailable.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(18, 403);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(132, 36);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "+ Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(158, 403);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(132, 36);
            this.btnUpdate.TabIndex = 12;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(18, 466);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(132, 36);
            this.btnDelete.TabIndex = 13;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(158, 466);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(132, 36);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // pnlInventory
            // 
            this.pnlInventory.BackColor = System.Drawing.Color.White;
            this.pnlInventory.Controls.Add(this.btnSort);
            this.pnlInventory.Controls.Add(this.cmbSortBy);
            this.pnlInventory.Controls.Add(this.lblSort);
            this.pnlInventory.Controls.Add(this.btnSearch);
            this.pnlInventory.Controls.Add(this.txtSearchId);
            this.pnlInventory.Controls.Add(this.lblSearch);
            this.pnlInventory.Controls.Add(this.lblInventoryHeader);
            this.pnlInventory.Location = new System.Drawing.Point(345, 60);
            this.pnlInventory.Name = "pnlInventory";
            this.pnlInventory.Size = new System.Drawing.Size(565, 540);
            this.pnlInventory.TabIndex = 2;
            // 
            // lblInventoryHeader
            // 
            this.lblInventoryHeader.AutoSize = true;
            this.lblInventoryHeader.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInventoryHeader.Location = new System.Drawing.Point(15, 15);
            this.lblInventoryHeader.Name = "lblInventoryHeader";
            this.lblInventoryHeader.Size = new System.Drawing.Size(232, 20);
            this.lblInventoryHeader.TabIndex = 0;
            this.lblInventoryHeader.Text = "Vehicle Inventory & DSA Controls";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(15, 55);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(58, 13);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search ID:";
            // 
            // txtSearchId
            // 
            this.txtSearchId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchId.DefaultText = "";
            this.txtSearchId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchId.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchId.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchId.Location = new System.Drawing.Point(85, 52);
            this.txtSearchId.Name = "txtSearchId";
            this.txtSearchId.PlaceholderText = "";
            this.txtSearchId.SelectedText = "";
            this.txtSearchId.Size = new System.Drawing.Size(115, 25);
            this.txtSearchId.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(208, 50);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 29);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // lblSort
            // 
            this.lblSort.AutoSize = true;
            this.lblSort.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSort.Location = new System.Drawing.Point(295, 55);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(46, 13);
            this.lblSort.TabIndex = 4;
            this.lblSort.Text = "Sort By:";
            // 
            // cmbSortBy
            // 
            this.cmbSortBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortBy.FormattingEnabled = true;
            this.cmbSortBy.Items.AddRange(new object[] {
            "Price (Low to High)",
            "Vehicle ID"});
            this.cmbSortBy.Location = new System.Drawing.Point(350, 52);
            this.cmbSortBy.Name = "cmbSortBy";
            this.cmbSortBy.Size = new System.Drawing.Size(120, 21);
            this.cmbSortBy.TabIndex = 6;
            // 
            // btnSort
            // 
            this.btnSort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.btnSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSort.ForeColor = System.Drawing.Color.Black;
            this.btnSort.Location = new System.Drawing.Point(476, 50);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(75, 29);
            this.btnSort.TabIndex = 7;
            this.btnSort.Text = "Sort (DSA)";
            this.btnSort.UseVisualStyleBackColor = false;
            // 
            // VehicleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.pnlInventory);
            this.Controls.Add(this.pnlVehicleForm);
            this.Controls.Add(this.lblTabTitle);
            this.Name = "VehicleControl";
            this.Size = new System.Drawing.Size(930, 625);
            this.pnlVehicleForm.ResumeLayout(false);
            this.pnlVehicleForm.PerformLayout();
            this.pnlInventory.ResumeLayout(false);
            this.pnlInventory.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTabTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlVehicleForm;
        private Guna.UI2.WinForms.Guna2TextBox txtVehicleId;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblFormHeader;
        private System.Windows.Forms.Label lblModel;
        private Guna.UI2.WinForms.Guna2TextBox txtBrandModel;
        private System.Windows.Forms.Label lblRate;
        private Guna.UI2.WinForms.Guna2TextBox txtPlateNo;
        private System.Windows.Forms.Label lblPlate;
        private Guna.UI2.WinForms.Guna2TextBox txtRatePerDay;
        private Guna.UI2.WinForms.Guna2CheckBox chkAvailable;
        private System.Windows.Forms.Label lblAvail;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private Guna.UI2.WinForms.Guna2Panel pnlInventory;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchId;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblInventoryHeader;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.ComboBox cmbSortBy;
    }
}
