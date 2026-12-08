namespace SCMS_WinForms.Forms;

partial class DashboardControl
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

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSub = new Label();
        pnlBody = new Panel();
        tblCards = new TableLayoutPanel();
        pnlRecentCard = new Panel();
        gridRecentVisits = new DataGridView();
        colVisitCode = new DataGridViewTextBoxColumn();
        colPatientName = new DataGridViewTextBoxColumn();
        colComplaint = new DataGridViewTextBoxColumn();
        colDisposition = new DataGridViewTextBoxColumn();
        colTime = new DataGridViewTextBoxColumn();
        pnlRecentHeader = new Panel();
        lblRecentHint = new Label();
        lblRecentHeader = new Label();
        pnlStockCard = new Panel();
        gridLowStock = new DataGridView();
        colMedBrand = new DataGridViewTextBoxColumn();
        colMedStock = new DataGridViewTextBoxColumn();
        colMedReorder = new DataGridViewTextBoxColumn();
        pnlStockHeader = new Panel();
        lblStockHeader = new Label();
        pnlActions = new FlowLayoutPanel();
        btnNewConsult = new Button();
        btnNewPatient = new Button();
        btnRestock = new Button();
        pnlCards = new FlowLayoutPanel();
        pnlKpi1 = new Panel();
        lblTotalPatients = new Label();
        lblTitleKpi1 = new Label();
        pnlKpi2 = new Panel();
        lblVisitsToday = new Label();
        lblTitleKpi2 = new Label();
        pnlKpi3 = new Panel();
        lblResting = new Label();
        lblTitleKpi3 = new Label();
        pnlKpi4 = new Panel();
        lblLowStock = new Label();
        lblTitleKpi4 = new Label();
        pnlHeader.SuspendLayout();
        pnlBody.SuspendLayout();
        tblCards.SuspendLayout();
        pnlRecentCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRecentVisits).BeginInit();
        pnlRecentHeader.SuspendLayout();
        pnlStockCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridLowStock).BeginInit();
        pnlStockHeader.SuspendLayout();
        pnlActions.SuspendLayout();
        pnlCards.SuspendLayout();
        pnlKpi1.SuspendLayout();
        pnlKpi2.SuspendLayout();
        pnlKpi3.SuspendLayout();
        pnlKpi4.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(248, 250, 252);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(28, 24);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1044, 65);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitle.Location = new Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(299, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Clinic Dashboard & Overview";
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new Font("Segoe UI", 9F);
        lblSub.ForeColor = Color.FromArgb(100, 116, 139);
        lblSub.Location = new Point(2, 34);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(357, 15);
        lblSub.TabIndex = 1;
        lblSub.Text = "Real-time summary of consultations, patients, and inventory alerts";
        // 
        // pnlBody
        // 
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tblCards);
        pnlBody.Controls.Add(pnlActions);
        pnlBody.Controls.Add(pnlCards);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(28, 89);
        pnlBody.Name = "pnlBody";
        pnlBody.Size = new Size(1044, 537);
        pnlBody.TabIndex = 1;
        // 
        // tblCards
        // 
        tblCards.BackColor = Color.FromArgb(248, 250, 252);
        tblCards.ColumnCount = 2;
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        tblCards.Controls.Add(pnlRecentCard, 0, 0);
        tblCards.Controls.Add(pnlStockCard, 1, 0);
        tblCards.Dock = DockStyle.Fill;
        tblCards.Location = new Point(0, 170);
        tblCards.Name = "tblCards";
        tblCards.Padding = new Padding(0, 8, 0, 0);
        tblCards.RowCount = 1;
        tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblCards.Size = new Size(1044, 367);
        tblCards.TabIndex = 2;
        // 
        // pnlRecentCard
        // 
        pnlRecentCard.BackColor = Color.White;
        pnlRecentCard.Controls.Add(gridRecentVisits);
        pnlRecentCard.Controls.Add(pnlRecentHeader);
        pnlRecentCard.Dock = DockStyle.Fill;
        pnlRecentCard.Location = new Point(0, 8);
        pnlRecentCard.Margin = new Padding(0, 0, 8, 0);
        pnlRecentCard.Name = "pnlRecentCard";
        pnlRecentCard.Size = new Size(618, 359);
        pnlRecentCard.TabIndex = 0;
        // 
        // gridRecentVisits
        // 
        gridRecentVisits.AllowUserToAddRows = false;
        gridRecentVisits.AllowUserToDeleteRows = false;
        gridRecentVisits.AllowUserToResizeRows = false;
        gridRecentVisits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridRecentVisits.BackgroundColor = Color.White;
        gridRecentVisits.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Control;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        gridRecentVisits.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        gridRecentVisits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRecentVisits.Columns.AddRange(new DataGridViewColumn[] { colVisitCode, colPatientName, colComplaint, colDisposition, colTime });
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Window;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        gridRecentVisits.DefaultCellStyle = dataGridViewCellStyle2;
        gridRecentVisits.Dock = DockStyle.Fill;
        gridRecentVisits.Location = new Point(0, 46);
        gridRecentVisits.MultiSelect = false;
        gridRecentVisits.Name = "gridRecentVisits";
        gridRecentVisits.ReadOnly = true;
        gridRecentVisits.RowHeadersVisible = false;
        gridRecentVisits.RowTemplate.Height = 50;
        gridRecentVisits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridRecentVisits.Size = new Size(618, 313);
        gridRecentVisits.TabIndex = 1;
        // 
        // colVisitCode
        // 
        colVisitCode.FillWeight = 85F;
        colVisitCode.HeaderText = "Visit ID";
        colVisitCode.MinimumWidth = 75;
        colVisitCode.Name = "colVisitCode";
        colVisitCode.ReadOnly = true;
        // 
        // colPatientName
        // 
        colPatientName.FillWeight = 160F;
        colPatientName.HeaderText = "Patient Name";
        colPatientName.MinimumWidth = 120;
        colPatientName.Name = "colPatientName";
        colPatientName.ReadOnly = true;
        // 
        // colComplaint
        // 
        colComplaint.FillWeight = 180F;
        colComplaint.HeaderText = "Chief Complaint";
        colComplaint.MinimumWidth = 140;
        colComplaint.Name = "colComplaint";
        colComplaint.ReadOnly = true;
        // 
        // colDisposition
        // 
        colDisposition.FillWeight = 130F;
        colDisposition.HeaderText = "Disposition";
        colDisposition.MinimumWidth = 110;
        colDisposition.Name = "colDisposition";
        colDisposition.ReadOnly = true;
        // 
        // colTime
        // 
        colTime.FillWeight = 85F;
        colTime.HeaderText = "Time";
        colTime.MinimumWidth = 75;
        colTime.Name = "colTime";
        colTime.ReadOnly = true;
        // 
        // pnlRecentHeader
        // 
        pnlRecentHeader.BackColor = Color.White;
        pnlRecentHeader.Controls.Add(lblRecentHint);
        pnlRecentHeader.Controls.Add(lblRecentHeader);
        pnlRecentHeader.Dock = DockStyle.Top;
        pnlRecentHeader.Location = new Point(0, 0);
        pnlRecentHeader.Name = "pnlRecentHeader";
        pnlRecentHeader.Padding = new Padding(18, 10, 18, 6);
        pnlRecentHeader.Size = new Size(618, 46);
        pnlRecentHeader.TabIndex = 0;
        // 
        // lblRecentHint
        // 
        lblRecentHint.Dock = DockStyle.Fill;
        lblRecentHint.Font = new Font("Segoe UI", 9F);
        lblRecentHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblRecentHint.Location = new Point(189, 10);
        lblRecentHint.Name = "lblRecentHint";
        lblRecentHint.Padding = new Padding(8, 0, 0, 0);
        lblRecentHint.Size = new Size(411, 30);
        lblRecentHint.TabIndex = 1;
        lblRecentHint.Text = "(Double-click to view / print slip)";
        lblRecentHint.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblRecentHeader
        // 
        lblRecentHeader.AutoSize = true;
        lblRecentHeader.Dock = DockStyle.Left;
        lblRecentHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblRecentHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblRecentHeader.Location = new Point(18, 10);
        lblRecentHeader.Name = "lblRecentHeader";
        lblRecentHeader.Size = new Size(171, 21);
        lblRecentHeader.TabIndex = 0;
        lblRecentHeader.Text = "Recent Consultations";
        // 
        // pnlStockCard
        // 
        pnlStockCard.BackColor = Color.White;
        pnlStockCard.Controls.Add(gridLowStock);
        pnlStockCard.Controls.Add(pnlStockHeader);
        pnlStockCard.Dock = DockStyle.Fill;
        pnlStockCard.Location = new Point(634, 8);
        pnlStockCard.Margin = new Padding(8, 0, 0, 0);
        pnlStockCard.Name = "pnlStockCard";
        pnlStockCard.Size = new Size(410, 359);
        pnlStockCard.TabIndex = 1;
        // 
        // gridLowStock
        // 
        gridLowStock.AllowUserToAddRows = false;
        gridLowStock.AllowUserToDeleteRows = false;
        gridLowStock.AllowUserToResizeRows = false;
        gridLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridLowStock.BackgroundColor = Color.White;
        gridLowStock.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Control;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        gridLowStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        gridLowStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridLowStock.Columns.AddRange(new DataGridViewColumn[] { colMedBrand, colMedStock, colMedReorder });
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = SystemColors.Window;
        dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
        gridLowStock.DefaultCellStyle = dataGridViewCellStyle4;
        gridLowStock.Dock = DockStyle.Fill;
        gridLowStock.Location = new Point(0, 46);
        gridLowStock.MultiSelect = false;
        gridLowStock.Name = "gridLowStock";
        gridLowStock.ReadOnly = true;
        gridLowStock.RowHeadersVisible = false;
        gridLowStock.RowTemplate.Height = 50;
        gridLowStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridLowStock.Size = new Size(410, 313);
        gridLowStock.TabIndex = 1;
        // 
        // colMedBrand
        // 
        colMedBrand.FillWeight = 180F;
        colMedBrand.HeaderText = "Medicine Item";
        colMedBrand.MinimumWidth = 130;
        colMedBrand.Name = "colMedBrand";
        colMedBrand.ReadOnly = true;
        // 
        // colMedStock
        // 
        colMedStock.FillWeight = 90F;
        colMedStock.HeaderText = "Stock";
        colMedStock.MinimumWidth = 70;
        colMedStock.Name = "colMedStock";
        colMedStock.ReadOnly = true;
        // 
        // colMedReorder
        // 
        colMedReorder.HeaderText = "Reorder Level";
        colMedReorder.MinimumWidth = 80;
        colMedReorder.Name = "colMedReorder";
        colMedReorder.ReadOnly = true;
        // 
        // pnlStockHeader
        // 
        pnlStockHeader.BackColor = Color.White;
        pnlStockHeader.Controls.Add(lblStockHeader);
        pnlStockHeader.Dock = DockStyle.Top;
        pnlStockHeader.Location = new Point(0, 0);
        pnlStockHeader.Name = "pnlStockHeader";
        pnlStockHeader.Padding = new Padding(18, 10, 18, 6);
        pnlStockHeader.Size = new Size(410, 46);
        pnlStockHeader.TabIndex = 0;
        // 
        // lblStockHeader
        // 
        lblStockHeader.AutoSize = true;
        lblStockHeader.Dock = DockStyle.Fill;
        lblStockHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblStockHeader.ForeColor = Color.FromArgb(239, 68, 68);
        lblStockHeader.Location = new Point(18, 10);
        lblStockHeader.Name = "lblStockHeader";
        lblStockHeader.Size = new Size(195, 21);
        lblStockHeader.TabIndex = 0;
        lblStockHeader.Text = "⚠️  Low Stock Attention";
        // 
        // pnlActions
        // 
        pnlActions.BackColor = Color.FromArgb(248, 250, 252);
        pnlActions.Controls.Add(btnNewConsult);
        pnlActions.Controls.Add(btnNewPatient);
        pnlActions.Controls.Add(btnRestock);
        pnlActions.Dock = DockStyle.Top;
        pnlActions.Location = new Point(0, 120);
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new Padding(0, 4, 0, 4);
        pnlActions.Size = new Size(1044, 50);
        pnlActions.TabIndex = 1;
        pnlActions.WrapContents = false;
        // 
        // btnNewConsult
        // 
        btnNewConsult.BackColor = Color.FromArgb(37, 99, 235);
        btnNewConsult.Cursor = Cursors.Hand;
        btnNewConsult.FlatAppearance.BorderSize = 0;
        btnNewConsult.FlatStyle = FlatStyle.Flat;
        btnNewConsult.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnNewConsult.ForeColor = Color.White;
        btnNewConsult.Location = new Point(0, 4);
        btnNewConsult.Margin = new Padding(0, 0, 10, 0);
        btnNewConsult.Name = "btnNewConsult";
        btnNewConsult.Size = new Size(190, 36);
        btnNewConsult.TabIndex = 0;
        btnNewConsult.Text = "➕ Record Consultation";
        btnNewConsult.UseMnemonic = false;
        btnNewConsult.UseVisualStyleBackColor = false;
        // 
        // btnNewPatient
        // 
        btnNewPatient.BackColor = Color.White;
        btnNewPatient.Cursor = Cursors.Hand;
        btnNewPatient.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnNewPatient.FlatStyle = FlatStyle.Flat;
        btnNewPatient.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnNewPatient.ForeColor = Color.FromArgb(51, 65, 85);
        btnNewPatient.Location = new Point(200, 4);
        btnNewPatient.Margin = new Padding(0, 0, 10, 0);
        btnNewPatient.Name = "btnNewPatient";
        btnNewPatient.Size = new Size(180, 36);
        btnNewPatient.TabIndex = 1;
        btnNewPatient.Text = "👤 Register New Patient";
        btnNewPatient.UseMnemonic = false;
        btnNewPatient.UseVisualStyleBackColor = false;
        // 
        // btnRestock
        // 
        btnRestock.BackColor = Color.FromArgb(16, 185, 129);
        btnRestock.Cursor = Cursors.Hand;
        btnRestock.FlatAppearance.BorderSize = 0;
        btnRestock.FlatStyle = FlatStyle.Flat;
        btnRestock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRestock.ForeColor = Color.White;
        btnRestock.Location = new Point(390, 4);
        btnRestock.Margin = new Padding(0, 0, 10, 0);
        btnRestock.Name = "btnRestock";
        btnRestock.Size = new Size(195, 36);
        btnRestock.TabIndex = 2;
        btnRestock.Text = "📦  Pharmacy & Restock";
        btnRestock.UseMnemonic = false;
        btnRestock.UseVisualStyleBackColor = false;
        // 
        // pnlCards
        // 
        pnlCards.BackColor = Color.FromArgb(248, 250, 252);
        pnlCards.Controls.Add(pnlKpi1);
        pnlCards.Controls.Add(pnlKpi2);
        pnlCards.Controls.Add(pnlKpi3);
        pnlCards.Controls.Add(pnlKpi4);
        pnlCards.Dock = DockStyle.Top;
        pnlCards.Location = new Point(0, 0);
        pnlCards.Name = "pnlCards";
        pnlCards.Padding = new Padding(0, 5, 0, 8);
        pnlCards.Size = new Size(1044, 120);
        pnlCards.TabIndex = 0;
        pnlCards.WrapContents = false;
        // 
        // pnlKpi1
        // 
        pnlKpi1.BackColor = Color.White;
        pnlKpi1.Controls.Add(lblTotalPatients);
        pnlKpi1.Controls.Add(lblTitleKpi1);
        pnlKpi1.Location = new Point(0, 5);
        pnlKpi1.Margin = new Padding(0, 0, 16, 0);
        pnlKpi1.Name = "pnlKpi1";
        pnlKpi1.Size = new Size(240, 105);
        pnlKpi1.TabIndex = 0;
        // 
        // lblTotalPatients
        // 
        lblTotalPatients.AutoSize = true;
        lblTotalPatients.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        lblTotalPatients.ForeColor = Color.FromArgb(30, 41, 59);
        lblTotalPatients.Location = new Point(16, 38);
        lblTotalPatients.Name = "lblTotalPatients";
        lblTotalPatients.Size = new Size(40, 47);
        lblTotalPatients.TabIndex = 1;
        lblTotalPatients.Text = "0";
        // 
        // lblTitleKpi1
        // 
        lblTitleKpi1.AutoSize = true;
        lblTitleKpi1.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        lblTitleKpi1.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleKpi1.Location = new Point(18, 16);
        lblTitleKpi1.Name = "lblTitleKpi1";
        lblTitleKpi1.Size = new Size(158, 13);
        lblTitleKpi1.TabIndex = 0;
        lblTitleKpi1.Text = "TOTAL REGISTERED PATIENTS";
        // 
        // pnlKpi2
        // 
        pnlKpi2.BackColor = Color.White;
        pnlKpi2.Controls.Add(lblVisitsToday);
        pnlKpi2.Controls.Add(lblTitleKpi2);
        pnlKpi2.Location = new Point(256, 5);
        pnlKpi2.Margin = new Padding(0, 0, 16, 0);
        pnlKpi2.Name = "pnlKpi2";
        pnlKpi2.Size = new Size(240, 105);
        pnlKpi2.TabIndex = 1;
        // 
        // lblVisitsToday
        // 
        lblVisitsToday.AutoSize = true;
        lblVisitsToday.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        lblVisitsToday.ForeColor = Color.FromArgb(30, 41, 59);
        lblVisitsToday.Location = new Point(16, 38);
        lblVisitsToday.Name = "lblVisitsToday";
        lblVisitsToday.Size = new Size(40, 47);
        lblVisitsToday.TabIndex = 1;
        lblVisitsToday.Text = "0";
        // 
        // lblTitleKpi2
        // 
        lblTitleKpi2.AutoSize = true;
        lblTitleKpi2.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        lblTitleKpi2.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleKpi2.Location = new Point(18, 16);
        lblTitleKpi2.Name = "lblTitleKpi2";
        lblTitleKpi2.Size = new Size(133, 13);
        lblTitleKpi2.TabIndex = 0;
        lblTitleKpi2.Text = "CONSULTATIONS TODAY";
        // 
        // pnlKpi3
        // 
        pnlKpi3.BackColor = Color.White;
        pnlKpi3.Controls.Add(lblResting);
        pnlKpi3.Controls.Add(lblTitleKpi3);
        pnlKpi3.Location = new Point(512, 5);
        pnlKpi3.Margin = new Padding(0, 0, 16, 0);
        pnlKpi3.Name = "pnlKpi3";
        pnlKpi3.Size = new Size(240, 105);
        pnlKpi3.TabIndex = 2;
        // 
        // lblResting
        // 
        lblResting.AutoSize = true;
        lblResting.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        lblResting.ForeColor = Color.FromArgb(30, 41, 59);
        lblResting.Location = new Point(16, 38);
        lblResting.Name = "lblResting";
        lblResting.Size = new Size(40, 47);
        lblResting.TabIndex = 1;
        lblResting.Text = "0";
        // 
        // lblTitleKpi3
        // 
        lblTitleKpi3.AutoSize = true;
        lblTitleKpi3.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        lblTitleKpi3.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleKpi3.Location = new Point(18, 16);
        lblTitleKpi3.Name = "lblTitleKpi3";
        lblTitleKpi3.Size = new Size(136, 13);
        lblTitleKpi3.TabIndex = 0;
        lblTitleKpi3.Text = "RESTING IN CLINIC NOW";
        // 
        // pnlKpi4
        // 
        pnlKpi4.BackColor = Color.White;
        pnlKpi4.Controls.Add(lblLowStock);
        pnlKpi4.Controls.Add(lblTitleKpi4);
        pnlKpi4.Location = new Point(768, 5);
        pnlKpi4.Margin = new Padding(0, 0, 16, 0);
        pnlKpi4.Name = "pnlKpi4";
        pnlKpi4.Size = new Size(240, 105);
        pnlKpi4.TabIndex = 3;
        // 
        // lblLowStock
        // 
        lblLowStock.AutoSize = true;
        lblLowStock.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        lblLowStock.ForeColor = Color.FromArgb(30, 41, 59);
        lblLowStock.Location = new Point(16, 38);
        lblLowStock.Name = "lblLowStock";
        lblLowStock.Size = new Size(40, 47);
        lblLowStock.TabIndex = 1;
        lblLowStock.Text = "0";
        // 
        // lblTitleKpi4
        // 
        lblTitleKpi4.AutoSize = true;
        lblTitleKpi4.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        lblTitleKpi4.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleKpi4.Location = new Point(18, 16);
        lblTitleKpi4.Name = "lblTitleKpi4";
        lblTitleKpi4.Size = new Size(161, 13);
        lblTitleKpi4.TabIndex = 0;
        lblTitleKpi4.Text = "LOW STOCK & EXPIRED ALERTS";
        // 
        // DashboardControl
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(pnlBody);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9F);
        Name = "DashboardControl";
        Padding = new Padding(28, 24, 28, 24);
        Size = new Size(1100, 650);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlBody.ResumeLayout(false);
        tblCards.ResumeLayout(false);
        pnlRecentCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridRecentVisits).EndInit();
        pnlRecentHeader.ResumeLayout(false);
        pnlRecentHeader.PerformLayout();
        pnlStockCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridLowStock).EndInit();
        pnlStockHeader.ResumeLayout(false);
        pnlStockHeader.PerformLayout();
        pnlActions.ResumeLayout(false);
        pnlCards.ResumeLayout(false);
        pnlKpi1.ResumeLayout(false);
        pnlKpi1.PerformLayout();
        pnlKpi2.ResumeLayout(false);
        pnlKpi2.PerformLayout();
        pnlKpi3.ResumeLayout(false);
        pnlKpi3.PerformLayout();
        pnlKpi4.ResumeLayout(false);
        pnlKpi4.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.TableLayoutPanel tblCards;
    private System.Windows.Forms.Panel pnlRecentCard;
    private System.Windows.Forms.DataGridView gridRecentVisits;
    private System.Windows.Forms.DataGridViewTextBoxColumn colVisitCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPatientName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colComplaint;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDisposition;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
    private System.Windows.Forms.Panel pnlRecentHeader;
    private System.Windows.Forms.Label lblRecentHint;
    private System.Windows.Forms.Label lblRecentHeader;
    private System.Windows.Forms.Panel pnlStockCard;
    private System.Windows.Forms.DataGridView gridLowStock;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMedBrand;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMedStock;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMedReorder;
    private System.Windows.Forms.Panel pnlStockHeader;
    private System.Windows.Forms.Label lblStockHeader;
    private System.Windows.Forms.FlowLayoutPanel pnlActions;
    private System.Windows.Forms.Button btnNewConsult;
    private System.Windows.Forms.Button btnNewPatient;
    private System.Windows.Forms.Button btnRestock;
    private System.Windows.Forms.FlowLayoutPanel pnlCards;
    private System.Windows.Forms.Panel pnlKpi1;
    private System.Windows.Forms.Label lblTotalPatients;
    private System.Windows.Forms.Label lblTitleKpi1;
    private System.Windows.Forms.Panel pnlKpi2;
    private System.Windows.Forms.Label lblVisitsToday;
    private System.Windows.Forms.Label lblTitleKpi2;
    private System.Windows.Forms.Panel pnlKpi3;
    private System.Windows.Forms.Label lblResting;
    private System.Windows.Forms.Label lblTitleKpi3;
    private System.Windows.Forms.Panel pnlKpi4;
    private System.Windows.Forms.Label lblLowStock;
    private System.Windows.Forms.Label lblTitleKpi4;
}
