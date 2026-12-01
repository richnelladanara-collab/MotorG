namespace MotorG
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblAdminTag = new System.Windows.Forms.Label();
            this.lblSubBrand = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvAdminBikes = new System.Windows.Forms.DataGridView();
            this.colModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDailyRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRenter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGridSubtitle = new System.Windows.Forms.Label();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.pnlManage = new System.Windows.Forms.Panel();
            this.btnMarkReturned = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.numDailyRate = new System.Windows.Forms.NumericUpDown();
            this.lblDailyRate = new System.Windows.Forms.Label();
            this.lblSelectedBike = new System.Windows.Forms.Label();
            this.lblSelectedCaption = new System.Windows.Forms.Label();
            this.lblManageSubtitle = new System.Windows.Forms.Label();
            this.lblManageTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminBikes)).BeginInit();
            this.pnlManage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDailyRate)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(34)))), ((int)(((byte)(44)))));
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblAdminTag);
            this.pnlHeader.Controls.Add(this.lblSubBrand);
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(966, 15);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(110, 40);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblAdminTag
            // 
            this.lblAdminTag.AutoSize = true;
            this.lblAdminTag.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminTag.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdminTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(188)))), ((int)(((byte)(198)))));
            this.lblAdminTag.Location = new System.Drawing.Point(330, 24);
            this.lblAdminTag.Name = "lblAdminTag";
            this.lblAdminTag.Size = new System.Drawing.Size(126, 15);
            this.lblAdminTag.TabIndex = 3;
            this.lblAdminTag.Text = "ADMIN DASHBOARD";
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
            this.picLogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picLogo.BackgroundImage")));
            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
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
            this.pnlGrid.Controls.Add(this.dgvAdminBikes);
            this.pnlGrid.Controls.Add(this.lblGridSubtitle);
            this.pnlGrid.Controls.Add(this.lblGridTitle);
            this.pnlGrid.Location = new System.Drawing.Point(24, 94);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(712, 562);
            this.pnlGrid.TabIndex = 1;
            // 
            // dgvAdminBikes
            // 
            this.dgvAdminBikes.AllowUserToAddRows = false;
            this.dgvAdminBikes.AllowUserToDeleteRows = false;
            this.dgvAdminBikes.AllowUserToResizeRows = false;
            this.dgvAdminBikes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAdminBikes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdminBikes.BackgroundColor = System.Drawing.Color.White;
            this.dgvAdminBikes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAdminBikes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAdminBikes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.dgvAdminBikes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAdminBikes.ColumnHeadersHeight = 42;
            this.dgvAdminBikes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAdminBikes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colModel,
            this.colDailyRate,
            this.colStatus,
            this.colRenter,
            this.colDays});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAdminBikes.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAdminBikes.EnableHeadersVisualStyles = false;
            this.dgvAdminBikes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(237)))), ((int)(((byte)(241)))));
            this.dgvAdminBikes.Location = new System.Drawing.Point(20, 78);
            this.dgvAdminBikes.MultiSelect = false;
            this.dgvAdminBikes.Name = "dgvAdminBikes";
            this.dgvAdminBikes.ReadOnly = true;
            this.dgvAdminBikes.RowHeadersVisible = false;
            this.dgvAdminBikes.RowTemplate.Height = 46;
            this.dgvAdminBikes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdminBikes.Size = new System.Drawing.Size(672, 464);
            this.dgvAdminBikes.TabIndex = 2;
            // 
            // colModel
            // 
            this.colModel.FillWeight = 28F;
            this.colModel.HeaderText = "Model";
            this.colModel.Name = "colModel";
            this.colModel.ReadOnly = true;
            // 
            // colDailyRate
            // 
            this.colDailyRate.FillWeight = 20F;
            this.colDailyRate.HeaderText = "Daily Rate";
            this.colDailyRate.Name = "colDailyRate";
            this.colDailyRate.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 20F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colRenter
            // 
            this.colRenter.FillWeight = 22F;
            this.colRenter.HeaderText = "Renter";
            this.colRenter.Name = "colRenter";
            this.colRenter.ReadOnly = true;
            // 
            // colDays
            // 
            this.colDays.FillWeight = 10F;
            this.colDays.HeaderText = "Days";
            this.colDays.Name = "colDays";
            this.colDays.ReadOnly = true;
            // 
            // lblGridSubtitle
            // 
            this.lblGridSubtitle.AutoSize = true;
            this.lblGridSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGridSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblGridSubtitle.Location = new System.Drawing.Point(22, 44);
            this.lblGridSubtitle.Name = "lblGridSubtitle";
            this.lblGridSubtitle.Size = new System.Drawing.Size(259, 15);
            this.lblGridSubtitle.TabIndex = 1;
            this.lblGridSubtitle.Text = "Select a motorcycle to manage its rate or status.";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblGridTitle.Location = new System.Drawing.Point(20, 16);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(269, 25);
            this.lblGridTitle.TabIndex = 0;
            this.lblGridTitle.Text = "Motorcycles && Active Rentals";
            // 
            // pnlManage
            // 
            this.pnlManage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlManage.BackColor = System.Drawing.Color.White;
            this.pnlManage.Controls.Add(this.btnMarkReturned);
            this.pnlManage.Controls.Add(this.btnUpdate);
            this.pnlManage.Controls.Add(this.cmbStatus);
            this.pnlManage.Controls.Add(this.lblStatus);
            this.pnlManage.Controls.Add(this.numDailyRate);
            this.pnlManage.Controls.Add(this.lblDailyRate);
            this.pnlManage.Controls.Add(this.lblSelectedBike);
            this.pnlManage.Controls.Add(this.lblSelectedCaption);
            this.pnlManage.Controls.Add(this.lblManageSubtitle);
            this.pnlManage.Controls.Add(this.lblManageTitle);
            this.pnlManage.Location = new System.Drawing.Point(752, 94);
            this.pnlManage.Name = "pnlManage";
            this.pnlManage.Size = new System.Drawing.Size(324, 562);
            this.pnlManage.TabIndex = 2;
            // 
            // btnMarkReturned
            // 
            this.btnMarkReturned.BackColor = System.Drawing.Color.White;
            this.btnMarkReturned.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkReturned.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnMarkReturned.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(232)))), ((int)(((byte)(249)))));
            this.btnMarkReturned.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(244)))), ((int)(((byte)(253)))));
            this.btnMarkReturned.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkReturned.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMarkReturned.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnMarkReturned.Location = new System.Drawing.Point(22, 392);
            this.btnMarkReturned.Name = "btnMarkReturned";
            this.btnMarkReturned.Size = new System.Drawing.Size(280, 48);
            this.btnMarkReturned.TabIndex = 3;
            this.btnMarkReturned.Text = "Mark as Returned";
            this.btnMarkReturned.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(22, 332);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(280, 48);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Update Motorcycle";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.White;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Available",
            "Rented",
            "Maintenance"});
            this.cmbStatus.Location = new System.Drawing.Point(22, 264);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(280, 28);
            this.cmbStatus.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblStatus.Location = new System.Drawing.Point(22, 242);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(46, 17);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status";
            // 
            // numDailyRate
            // 
            this.numDailyRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numDailyRate.DecimalPlaces = 2;
            this.numDailyRate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numDailyRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.numDailyRate.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numDailyRate.Location = new System.Drawing.Point(22, 194);
            this.numDailyRate.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numDailyRate.Name = "numDailyRate";
            this.numDailyRate.Size = new System.Drawing.Size(280, 27);
            this.numDailyRate.TabIndex = 0;
            this.numDailyRate.ThousandsSeparator = true;
            // 
            // lblDailyRate
            // 
            this.lblDailyRate.AutoSize = true;
            this.lblDailyRate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDailyRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblDailyRate.Location = new System.Drawing.Point(22, 172);
            this.lblDailyRate.Name = "lblDailyRate";
            this.lblDailyRate.Size = new System.Drawing.Size(88, 17);
            this.lblDailyRate.TabIndex = 4;
            this.lblDailyRate.Text = "Daily Rate (₱)";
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
            // lblManageSubtitle
            // 
            this.lblManageSubtitle.AutoSize = true;
            this.lblManageSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblManageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblManageSubtitle.Location = new System.Drawing.Point(22, 44);
            this.lblManageSubtitle.Name = "lblManageSubtitle";
            this.lblManageSubtitle.Size = new System.Drawing.Size(198, 15);
            this.lblManageSubtitle.TabIndex = 1;
            this.lblManageSubtitle.Text = "Update the rate or availability status.";
            // 
            // lblManageTitle
            // 
            this.lblManageTitle.AutoSize = true;
            this.lblManageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblManageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(43)))));
            this.lblManageTitle.Location = new System.Drawing.Point(20, 16);
            this.lblManageTitle.Name = "lblManageTitle";
            this.lblManageTitle.Size = new System.Drawing.Size(189, 25);
            this.lblManageTitle.TabIndex = 0;
            this.lblManageTitle.Text = "Manage Motorcycle";
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.pnlManage);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MOTOR RENTAL SYSTEM - Admin";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            this.pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminBikes)).EndInit();
            this.pnlManage.ResumeLayout(false);
            this.pnlManage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDailyRate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblSubBrand;
        private System.Windows.Forms.Label lblAdminTag;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblGridSubtitle;
        private System.Windows.Forms.DataGridView dgvAdminBikes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDailyRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRenter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDays;
        private System.Windows.Forms.Panel pnlManage;
        private System.Windows.Forms.Label lblManageTitle;
        private System.Windows.Forms.Label lblManageSubtitle;
        private System.Windows.Forms.Label lblSelectedCaption;
        private System.Windows.Forms.Label lblSelectedBike;
        private System.Windows.Forms.Label lblDailyRate;
        private System.Windows.Forms.NumericUpDown numDailyRate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnMarkReturned;
    }
}