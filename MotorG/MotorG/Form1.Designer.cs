namespace MotorG
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnAdminLogin = new System.Windows.Forms.Button();
            this.lblSubBrand = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.picMotorcycle = new System.Windows.Forms.PictureBox();
            this.dgvMotorcycles = new System.Windows.Forms.DataGridView();
            this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDailyRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGridSubtitle = new System.Windows.Forms.Label();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.pnlRentForm = new System.Windows.Forms.Panel();
            this.btnRentNow = new System.Windows.Forms.Button();
            this.lblReceipt = new System.Windows.Forms.Label();
            this.lblTotalEstimate = new System.Windows.Forms.Label();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.lblDays = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblSelectedBike = new System.Windows.Forms.Label();
            this.lblSelectedCaption = new System.Windows.Forms.Label();
            this.lblRentSubtitle = new System.Windows.Forms.Label();
            this.lblRentTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMotorcycle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMotorcycles)).BeginInit();
            this.pnlRentForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(44)))));
            this.pnlHeader.Controls.Add(this.btnAdminLogin);
            this.pnlHeader.Controls.Add(this.lblSubBrand);
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnAdminLogin
            // 
            this.btnAdminLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdminLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnAdminLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdminLogin.FlatAppearance.BorderSize = 0;
            this.btnAdminLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnAdminLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.btnAdminLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdminLogin.ForeColor = System.Drawing.Color.White;
            this.btnAdminLogin.Location = new System.Drawing.Point(946, 15);
            this.btnAdminLogin.Name = "btnAdminLogin";
            this.btnAdminLogin.Size = new System.Drawing.Size(130, 40);
            this.btnAdminLogin.TabIndex = 3;
            this.btnAdminLogin.Text = "Admin Login";
            this.btnAdminLogin.UseVisualStyleBackColor = false;
            // 
            // lblSubBrand
            // 
            this.lblSubBrand.AutoSize = true;
            this.lblSubBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblSubBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSubBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.lblSubBrand.Location = new System.Drawing.Point(172, 22);
            this.lblSubBrand.Name = "lblSubBrand";
            this.lblSubBrand.Size = new System.Drawing.Size(151, 19);
            this.lblSubBrand.TabIndex = 2;
            this.lblSubBrand.Text = "— RENTAL SYSTEM —";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(82, 16);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(93, 30);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "MOTOR";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.picLogo.Location = new System.Drawing.Point(24, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(46, 46);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // pnlGrid
            // 
            this.pnlGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGrid.BackColor = System.Drawing.Color.White;
            this.pnlGrid.Controls.Add(this.picMotorcycle);
            this.pnlGrid.Controls.Add(this.dgvMotorcycles);
            this.pnlGrid.Controls.Add(this.lblGridSubtitle);
            this.pnlGrid.Controls.Add(this.lblGridTitle);
            this.pnlGrid.Location = new System.Drawing.Point(24, 94);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(712, 562);
            this.pnlGrid.TabIndex = 1;
            // 
            // picMotorcycle
            // 
            this.picMotorcycle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.picMotorcycle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMotorcycle.Location = new System.Drawing.Point(13, 90);
            this.picMotorcycle.Name = "picMotorcycle";
            this.picMotorcycle.Size = new System.Drawing.Size(264, 249);
            this.picMotorcycle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMotorcycle.TabIndex = 10;
            this.picMotorcycle.TabStop = false;
            // 
            // dgvMotorcycles
            // 
            this.dgvMotorcycles.AllowUserToAddRows = false;
            this.dgvMotorcycles.AllowUserToDeleteRows = false;
            this.dgvMotorcycles.AllowUserToResizeRows = false;
            this.dgvMotorcycles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMotorcycles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMotorcycles.BackgroundColor = System.Drawing.Color.White;
            this.dgvMotorcycles.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMotorcycles.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMotorcycles.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.dgvMotorcycles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvMotorcycles.ColumnHeadersHeight = 42;
            this.dgvMotorcycles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMotorcycles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colModel,
            this.colDailyRate,
            this.colStatus});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMotorcycles.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvMotorcycles.EnableHeadersVisualStyles = false;
            this.dgvMotorcycles.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(237)))), ((int)(((byte)(241)))));
            this.dgvMotorcycles.Location = new System.Drawing.Point(283, 70);
            this.dgvMotorcycles.MultiSelect = false;
            this.dgvMotorcycles.Name = "dgvMotorcycles";
            this.dgvMotorcycles.ReadOnly = true;
            this.dgvMotorcycles.RowHeadersVisible = false;
            this.dgvMotorcycles.RowTemplate.Height = 46;
            this.dgvMotorcycles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMotorcycles.Size = new System.Drawing.Size(426, 489);
            this.dgvMotorcycles.TabIndex = 2;
            // 
            // colModel
            // 
            this.colModel.FillWeight = 45F;
            this.colModel.HeaderText = "Model";
            this.colModel.Name = "colModel";
            this.colModel.ReadOnly = true;
            // 
            // colDailyRate
            // 
            this.colDailyRate.FillWeight = 30F;
            this.colDailyRate.HeaderText = "Daily Rate";
            this.colDailyRate.Name = "colDailyRate";
            this.colDailyRate.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 25F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // lblGridSubtitle
            // 
            this.lblGridSubtitle.AutoSize = true;
            this.lblGridSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGridSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblGridSubtitle.Location = new System.Drawing.Point(22, 44);
            this.lblGridSubtitle.Name = "lblGridSubtitle";
            this.lblGridSubtitle.Size = new System.Drawing.Size(213, 15);
            this.lblGridSubtitle.TabIndex = 1;
            this.lblGridSubtitle.Text = "Select a motorcycle to start your rental.";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblGridTitle.Location = new System.Drawing.Point(20, 16);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(205, 25);
            this.lblGridTitle.TabIndex = 0;
            this.lblGridTitle.Text = "Available Motorcycles";
            // 
            // pnlRentForm
            // 
            this.pnlRentForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRentForm.BackColor = System.Drawing.Color.White;
            this.pnlRentForm.Controls.Add(this.btnRentNow);
            this.pnlRentForm.Controls.Add(this.lblReceipt);
            this.pnlRentForm.Controls.Add(this.lblTotalEstimate);
            this.pnlRentForm.Controls.Add(this.numDays);
            this.pnlRentForm.Controls.Add(this.lblDays);
            this.pnlRentForm.Controls.Add(this.txtCustomerName);
            this.pnlRentForm.Controls.Add(this.lblCustomerName);
            this.pnlRentForm.Controls.Add(this.lblSelectedBike);
            this.pnlRentForm.Controls.Add(this.lblSelectedCaption);
            this.pnlRentForm.Controls.Add(this.lblRentSubtitle);
            this.pnlRentForm.Controls.Add(this.lblRentTitle);
            this.pnlRentForm.Location = new System.Drawing.Point(752, 94);
            this.pnlRentForm.Name = "pnlRentForm";
            this.pnlRentForm.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRentForm.Size = new System.Drawing.Size(324, 562);
            this.pnlRentForm.TabIndex = 2;
            // 
            // btnRentNow
            // 
            this.btnRentNow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnRentNow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRentNow.FlatAppearance.BorderSize = 0;
            this.btnRentNow.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnRentNow.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.btnRentNow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRentNow.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRentNow.ForeColor = System.Drawing.Color.White;
            this.btnRentNow.Location = new System.Drawing.Point(22, 404);
            this.btnRentNow.Name = "btnRentNow";
            this.btnRentNow.Size = new System.Drawing.Size(280, 48);
            this.btnRentNow.TabIndex = 2;
            this.btnRentNow.Text = "Rent Now";
            this.btnRentNow.UseVisualStyleBackColor = false;
            // 
            // lblReceipt
            // 
            this.lblReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.lblReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReceipt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblReceipt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblReceipt.Location = new System.Drawing.Point(22, 464);
            this.lblReceipt.Name = "lblReceipt";
            this.lblReceipt.Padding = new System.Windows.Forms.Padding(8);
            this.lblReceipt.Size = new System.Drawing.Size(280, 78);
            this.lblReceipt.TabIndex = 9;
            this.lblReceipt.Text = "Your receipt will appear here after you rent.";
            // 
            // lblTotalEstimate
            // 
            this.lblTotalEstimate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.lblTotalEstimate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalEstimate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblTotalEstimate.Location = new System.Drawing.Point(22, 320);
            this.lblTotalEstimate.Name = "lblTotalEstimate";
            this.lblTotalEstimate.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblTotalEstimate.Size = new System.Drawing.Size(280, 56);
            this.lblTotalEstimate.TabIndex = 8;
            this.lblTotalEstimate.Text = "Estimated Total: ₱0.00";
            this.lblTotalEstimate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numDays
            // 
            this.numDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numDays.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.numDays.Location = new System.Drawing.Point(22, 264);
            this.numDays.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDays.Name = "numDays";
            this.numDays.Size = new System.Drawing.Size(280, 27);
            this.numDays.TabIndex = 1;
            this.numDays.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblDays.Location = new System.Drawing.Point(22, 242);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(79, 17);
            this.lblDays.TabIndex = 6;
            this.lblDays.Text = "Rental Days";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.BackColor = System.Drawing.Color.White;
            this.txtCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.txtCustomerName.Location = new System.Drawing.Point(22, 194);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(280, 27);
            this.txtCustomerName.TabIndex = 0;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblCustomerName.Location = new System.Drawing.Point(22, 172);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(69, 17);
            this.lblCustomerName.TabIndex = 4;
            this.lblCustomerName.Text = "Full Name";
            // 
            // lblSelectedBike
            // 
            this.lblSelectedBike.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.lblSelectedBike.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedBike.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.lblSelectedBike.Location = new System.Drawing.Point(22, 112);
            this.lblSelectedBike.Name = "lblSelectedBike";
            this.lblSelectedBike.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblSelectedBike.Size = new System.Drawing.Size(280, 40);
            this.lblSelectedBike.TabIndex = 3;
            this.lblSelectedBike.Text = "None selected";
            this.lblSelectedBike.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedCaption
            // 
            this.lblSelectedCaption.AutoSize = true;
            this.lblSelectedCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblSelectedCaption.Location = new System.Drawing.Point(22, 90);
            this.lblSelectedCaption.Name = "lblSelectedCaption";
            this.lblSelectedCaption.Size = new System.Drawing.Size(129, 17);
            this.lblSelectedCaption.TabIndex = 2;
            this.lblSelectedCaption.Text = "Selected Motorcycle";
            // 
            // lblRentSubtitle
            // 
            this.lblRentSubtitle.AutoSize = true;
            this.lblRentSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRentSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblRentSubtitle.Location = new System.Drawing.Point(22, 44);
            this.lblRentSubtitle.Name = "lblRentSubtitle";
            this.lblRentSubtitle.Size = new System.Drawing.Size(178, 15);
            this.lblRentSubtitle.TabIndex = 1;
            this.lblRentSubtitle.Text = "Fill in your details to book a ride.";
            // 
            // lblRentTitle
            // 
            this.lblRentTitle.AutoSize = true;
            this.lblRentTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblRentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblRentTitle.Location = new System.Drawing.Point(20, 16);
            this.lblRentTitle.Name = "lblRentTitle";
            this.lblRentTitle.Size = new System.Drawing.Size(173, 25);
            this.lblRentTitle.TabIndex = 0;
            this.lblRentTitle.Text = "Rent a Motorcycle";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.pnlRentForm);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MOTOR RENTAL SYSTEM";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            this.pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMotorcycle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMotorcycles)).EndInit();
            this.pnlRentForm.ResumeLayout(false);
            this.pnlRentForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblSubBrand;
        private System.Windows.Forms.Button btnAdminLogin;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblGridSubtitle;
        private System.Windows.Forms.DataGridView dgvMotorcycles;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDailyRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Panel pnlRentForm;
        private System.Windows.Forms.Label lblRentTitle;
        private System.Windows.Forms.Label lblRentSubtitle;
        private System.Windows.Forms.Label lblSelectedCaption;
        private System.Windows.Forms.Label lblSelectedBike;
        private System.Windows.Forms.PictureBox picMotorcycle;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Label lblTotalEstimate;
        private System.Windows.Forms.Button btnRentNow;
        private System.Windows.Forms.Label lblReceipt;
    }
}