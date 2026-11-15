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
        pnlHeader = new System.Windows.Forms.Panel();
        lblTitle = new System.Windows.Forms.Label();
        lblSub = new System.Windows.Forms.Label();
        pnlBody = new System.Windows.Forms.Panel();
        tblCards = new System.Windows.Forms.TableLayoutPanel();
        pnlRecentCard = new System.Windows.Forms.Panel();
        gridRecentVisits = new System.Windows.Forms.DataGridView();
        colVisitCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPatientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colComplaint = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colDisposition = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
        pnlRecentHeader = new System.Windows.Forms.Panel();
        lblRecentHint = new System.Windows.Forms.Label();
        lblRecentHeader = new System.Windows.Forms.Label();
        pnlStockCard = new System.Windows.Forms.Panel();
        gridLowStock = new System.Windows.Forms.DataGridView();
        colMedBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colMedStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colMedReorder = new System.Windows.Forms.DataGridViewTextBoxColumn();
        pnlStockHeader = new System.Windows.Forms.Panel();
        lblStockHeader = new System.Windows.Forms.Label();
        pnlActions = new System.Windows.Forms.FlowLayoutPanel();
        btnNewConsult = new System.Windows.Forms.Button();
        btnNewPatient = new System.Windows.Forms.Button();
        btnRestock = new System.Windows.Forms.Button();
        pnlCards = new System.Windows.Forms.FlowLayoutPanel();
        pnlKpi1 = new System.Windows.Forms.Panel();
        lblTotalPatients = new System.Windows.Forms.Label();
        lblTitleKpi1 = new System.Windows.Forms.Label();
        pnlKpi2 = new System.Windows.Forms.Panel();
        lblVisitsToday = new System.Windows.Forms.Label();
        lblTitleKpi2 = new System.Windows.Forms.Label();
        pnlKpi3 = new System.Windows.Forms.Panel();
        lblResting = new System.Windows.Forms.Label();
        lblTitleKpi3 = new System.Windows.Forms.Label();
        pnlKpi4 = new System.Windows.Forms.Panel();
        lblLowStock = new System.Windows.Forms.Label();
        lblTitleKpi4 = new System.Windows.Forms.Label();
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
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(28, 24);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(1044, 65);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblTitle.Location = new System.Drawing.Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new System.Drawing.Size(326, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Clinic Dashboard & Overview";
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblSub.Location = new System.Drawing.Point(2, 34);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(425, 15);
        lblSub.TabIndex = 1;
        lblSub.Text = "Real-time summary of consultations, patients, and inventory alerts";
        // 
        // pnlBody
        // 
        pnlBody.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tblCards);
        pnlBody.Controls.Add(pnlActions);
        pnlBody.Controls.Add(pnlCards);
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Location = new System.Drawing.Point(28, 89);
        pnlBody.Name = "pnlBody";
        pnlBody.Size = new System.Drawing.Size(1044, 537);
        pnlBody.TabIndex = 1;
        // 
        // tblCards
        // 
        tblCards.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        tblCards.ColumnCount = 2;
        tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
        tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
        tblCards.Controls.Add(pnlRecentCard, 0, 0);
        tblCards.Controls.Add(pnlStockCard, 1, 0);
        tblCards.Dock = System.Windows.Forms.DockStyle.Fill;
        tblCards.Location = new System.Drawing.Point(0, 170);
        tblCards.Name = "tblCards";
        tblCards.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        tblCards.RowCount = 1;
        tblCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tblCards.Size = new System.Drawing.Size(1044, 367);
        tblCards.TabIndex = 2;
        // 
        // pnlRecentCard
        // 
        pnlRecentCard.BackColor = System.Drawing.Color.White;
        pnlRecentCard.Controls.Add(gridRecentVisits);
        pnlRecentCard.Controls.Add(pnlRecentHeader);
        pnlRecentCard.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlRecentCard.Location = new System.Drawing.Point(0, 8);
        pnlRecentCard.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        pnlRecentCard.Name = "pnlRecentCard";
        pnlRecentCard.Size = new System.Drawing.Size(618, 359);
        pnlRecentCard.TabIndex = 0;
        // 
        // gridRecentVisits
        // 
        gridRecentVisits.AllowUserToAddRows = false;
        gridRecentVisits.AllowUserToDeleteRows = false;
        gridRecentVisits.AllowUserToResizeRows = false;
        gridRecentVisits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        gridRecentVisits.BackgroundColor = System.Drawing.Color.White;
        gridRecentVisits.BorderStyle = System.Windows.Forms.BorderStyle.None;
        gridRecentVisits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRecentVisits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colVisitCode, colPatientName, colComplaint, colDisposition, colTime });
        gridRecentVisits.Dock = System.Windows.Forms.DockStyle.Fill;
        gridRecentVisits.Location = new System.Drawing.Point(0, 46);
        gridRecentVisits.MultiSelect = false;
        gridRecentVisits.Name = "gridRecentVisits";
        gridRecentVisits.ReadOnly = true;
        gridRecentVisits.RowHeadersVisible = false;
        gridRecentVisits.RowTemplate.Height = 50;
        gridRecentVisits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        gridRecentVisits.Size = new System.Drawing.Size(618, 313);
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
        pnlRecentHeader.BackColor = System.Drawing.Color.White;
        pnlRecentHeader.Controls.Add(lblRecentHint);
        pnlRecentHeader.Controls.Add(lblRecentHeader);
        pnlRecentHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlRecentHeader.Location = new System.Drawing.Point(0, 0);
        pnlRecentHeader.Name = "pnlRecentHeader";
        pnlRecentHeader.Padding = new System.Windows.Forms.Padding(18, 10, 18, 6);
        pnlRecentHeader.Size = new System.Drawing.Size(618, 46);
        pnlRecentHeader.TabIndex = 0;
        // 
        // lblRecentHint
        // 
        lblRecentHint.Dock = System.Windows.Forms.DockStyle.Fill;
        lblRecentHint.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblRecentHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblRecentHint.Location = new System.Drawing.Point(178, 10);
        lblRecentHint.Name = "lblRecentHint";
        lblRecentHint.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        lblRecentHint.Size = new System.Drawing.Size(422, 30);
        lblRecentHint.TabIndex = 1;
        lblRecentHint.Text = "(Double-click to view / print slip)";
        lblRecentHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblRecentHeader
        // 
        lblRecentHeader.AutoSize = true;
        lblRecentHeader.Dock = System.Windows.Forms.DockStyle.Left;
        lblRecentHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        lblRecentHeader.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblRecentHeader.Location = new System.Drawing.Point(18, 10);
        lblRecentHeader.Name = "lblRecentHeader";
        lblRecentHeader.Size = new System.Drawing.Size(160, 21);
        lblRecentHeader.TabIndex = 0;
        lblRecentHeader.Text = "Recent Consultations";
        // 
        // pnlStockCard
        // 
        pnlStockCard.BackColor = System.Drawing.Color.White;
        pnlStockCard.Controls.Add(gridLowStock);
        pnlStockCard.Controls.Add(pnlStockHeader);
        pnlStockCard.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlStockCard.Location = new System.Drawing.Point(634, 8);
        pnlStockCard.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        pnlStockCard.Name = "pnlStockCard";
        pnlStockCard.Size = new System.Drawing.Size(410, 359);
        pnlStockCard.TabIndex = 1;
        // 
        // gridLowStock
        // 
        gridLowStock.AllowUserToAddRows = false;
        gridLowStock.AllowUserToDeleteRows = false;
        gridLowStock.AllowUserToResizeRows = false;
        gridLowStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        gridLowStock.BackgroundColor = System.Drawing.Color.White;
        gridLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
        gridLowStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridLowStock.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colMedBrand, colMedStock, colMedReorder });
        gridLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
        gridLowStock.Location = new System.Drawing.Point(0, 46);
        gridLowStock.MultiSelect = false;
        gridLowStock.Name = "gridLowStock";
        gridLowStock.ReadOnly = true;
        gridLowStock.RowHeadersVisible = false;
        gridLowStock.RowTemplate.Height = 50;
        gridLowStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        gridLowStock.Size = new System.Drawing.Size(410, 313);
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
        colMedReorder.FillWeight = 100F;
        colMedReorder.HeaderText = "Reorder Level";
        colMedReorder.MinimumWidth = 80;
        colMedReorder.Name = "colMedReorder";
        colMedReorder.ReadOnly = true;
        // 
        // pnlStockHeader
        // 
        pnlStockHeader.BackColor = System.Drawing.Color.White;
        pnlStockHeader.Controls.Add(lblStockHeader);
        pnlStockHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlStockHeader.Location = new System.Drawing.Point(0, 0);
        pnlStockHeader.Name = "pnlStockHeader";
        pnlStockHeader.Padding = new System.Windows.Forms.Padding(18, 10, 18, 6);
        pnlStockHeader.Size = new System.Drawing.Size(410, 46);
        pnlStockHeader.TabIndex = 0;
        // 
        // lblStockHeader
        // 
        lblStockHeader.AutoSize = true;
        lblStockHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        lblStockHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        lblStockHeader.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
        lblStockHeader.Location = new System.Drawing.Point(18, 10);
        lblStockHeader.Name = "lblStockHeader";
        lblStockHeader.Size = new System.Drawing.Size(199, 21);
        lblStockHeader.TabIndex = 0;
        lblStockHeader.Text = "⚠️  Low Stock Attention";
        // 
        // pnlActions
        // 
        pnlActions.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        pnlActions.Controls.Add(btnNewConsult);
        pnlActions.Controls.Add(btnNewPatient);
        pnlActions.Controls.Add(btnRestock);
        pnlActions.Dock = System.Windows.Forms.DockStyle.Top;
        pnlActions.Location = new System.Drawing.Point(0, 120);
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
        pnlActions.Size = new System.Drawing.Size(1044, 50);
        pnlActions.TabIndex = 1;
        pnlActions.WrapContents = false;
        // 
        // btnNewConsult
        // 
        btnNewConsult.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnNewConsult.Cursor = System.Windows.Forms.Cursors.Hand;
        btnNewConsult.FlatAppearance.BorderSize = 0;
        btnNewConsult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnNewConsult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnNewConsult.ForeColor = System.Drawing.Color.White;
        btnNewConsult.Location = new System.Drawing.Point(0, 4);
        btnNewConsult.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        btnNewConsult.Name = "btnNewConsult";
        btnNewConsult.Size = new System.Drawing.Size(190, 36);
        btnNewConsult.TabIndex = 0;
        btnNewConsult.Text = "➕ Record Consultation";
        btnNewConsult.UseMnemonic = false;
        btnNewConsult.UseVisualStyleBackColor = false;
        // 
        // btnNewPatient
        // 
        btnNewPatient.BackColor = System.Drawing.Color.White;
        btnNewPatient.Cursor = System.Windows.Forms.Cursors.Hand;
        btnNewPatient.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnNewPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnNewPatient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnNewPatient.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnNewPatient.Location = new System.Drawing.Point(200, 4);
        btnNewPatient.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        btnNewPatient.Name = "btnNewPatient";
        btnNewPatient.Size = new System.Drawing.Size(180, 36);
        btnNewPatient.TabIndex = 1;
        btnNewPatient.Text = "👤 Register New Patient";
        btnNewPatient.UseMnemonic = false;
        btnNewPatient.UseVisualStyleBackColor = false;
        // 
        // btnRestock
        // 
        btnRestock.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
        btnRestock.Cursor = System.Windows.Forms.Cursors.Hand;
        btnRestock.FlatAppearance.BorderSize = 0;
        btnRestock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnRestock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnRestock.ForeColor = System.Drawing.Color.White;
        btnRestock.Location = new System.Drawing.Point(390, 4);
        btnRestock.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        btnRestock.Name = "btnRestock";
        btnRestock.Size = new System.Drawing.Size(195, 36);
        btnRestock.TabIndex = 2;
        btnRestock.Text = "📦  Pharmacy & Restock";
        btnRestock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        btnRestock.UseMnemonic = false;
        btnRestock.UseVisualStyleBackColor = false;
        // 
        // pnlCards
        // 
        pnlCards.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        pnlCards.Controls.Add(pnlKpi1);
        pnlCards.Controls.Add(pnlKpi2);
        pnlCards.Controls.Add(pnlKpi3);
        pnlCards.Controls.Add(pnlKpi4);
        pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
        pnlCards.Location = new System.Drawing.Point(0, 0);
        pnlCards.Name = "pnlCards";
        pnlCards.Padding = new System.Windows.Forms.Padding(0, 5, 0, 8);
        pnlCards.Size = new System.Drawing.Size(1044, 120);
        pnlCards.TabIndex = 0;
        pnlCards.WrapContents = false;
        // 
        // pnlKpi1
        // 
        pnlKpi1.BackColor = System.Drawing.Color.White;
        pnlKpi1.Controls.Add(lblTotalPatients);
        pnlKpi1.Controls.Add(lblTitleKpi1);
        pnlKpi1.Location = new System.Drawing.Point(0, 5);
        pnlKpi1.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
        pnlKpi1.Name = "pnlKpi1";
        pnlKpi1.Size = new System.Drawing.Size(240, 105);
        pnlKpi1.TabIndex = 0;
        // 
        // lblTotalPatients
        // 
        lblTotalPatients.AutoSize = true;
        lblTotalPatients.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
        lblTotalPatients.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblTotalPatients.Location = new System.Drawing.Point(16, 38);
        lblTotalPatients.Name = "lblTotalPatients";
        lblTotalPatients.Size = new System.Drawing.Size(39, 47);
        lblTotalPatients.TabIndex = 1;
        lblTotalPatients.Text = "0";
        // 
        // lblTitleKpi1
        // 
        lblTitleKpi1.AutoSize = true;
        lblTitleKpi1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
        lblTitleKpi1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblTitleKpi1.Location = new System.Drawing.Point(18, 16);
        lblTitleKpi1.Name = "lblTitleKpi1";
        lblTitleKpi1.Size = new System.Drawing.Size(161, 13);
        lblTitleKpi1.TabIndex = 0;
        lblTitleKpi1.Text = "TOTAL REGISTERED PATIENTS";
        // 
        // pnlKpi2
        // 
        pnlKpi2.BackColor = System.Drawing.Color.White;
        pnlKpi2.Controls.Add(lblVisitsToday);
        pnlKpi2.Controls.Add(lblTitleKpi2);
        pnlKpi2.Location = new System.Drawing.Point(256, 5);
        pnlKpi2.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
        pnlKpi2.Name = "pnlKpi2";
        pnlKpi2.Size = new System.Drawing.Size(240, 105);
        pnlKpi2.TabIndex = 1;
        // 
        // lblVisitsToday
        // 
        lblVisitsToday.AutoSize = true;
        lblVisitsToday.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
        lblVisitsToday.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblVisitsToday.Location = new System.Drawing.Point(16, 38);
        lblVisitsToday.Name = "lblVisitsToday";
        lblVisitsToday.Size = new System.Drawing.Size(39, 47);
        lblVisitsToday.TabIndex = 1;
        lblVisitsToday.Text = "0";
        // 
        // lblTitleKpi2
        // 
        lblTitleKpi2.AutoSize = true;
        lblTitleKpi2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
        lblTitleKpi2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblTitleKpi2.Location = new System.Drawing.Point(18, 16);
        lblTitleKpi2.Name = "lblTitleKpi2";
        lblTitleKpi2.Size = new System.Drawing.Size(133, 13);
        lblTitleKpi2.TabIndex = 0;
        lblTitleKpi2.Text = "CONSULTATIONS TODAY";
        // 
        // pnlKpi3
        // 
        pnlKpi3.BackColor = System.Drawing.Color.White;
        pnlKpi3.Controls.Add(lblResting);
        pnlKpi3.Controls.Add(lblTitleKpi3);
        pnlKpi3.Location = new System.Drawing.Point(512, 5);
        pnlKpi3.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
        pnlKpi3.Name = "pnlKpi3";
        pnlKpi3.Size = new System.Drawing.Size(240, 105);
        pnlKpi3.TabIndex = 2;
        // 
        // lblResting
        // 
        lblResting.AutoSize = true;
        lblResting.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
        lblResting.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblResting.Location = new System.Drawing.Point(16, 38);
        lblResting.Name = "lblResting";
        lblResting.Size = new System.Drawing.Size(39, 47);
        lblResting.TabIndex = 1;
        lblResting.Text = "0";
        // 
        // lblTitleKpi3
        // 
        lblTitleKpi3.AutoSize = true;
        lblTitleKpi3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
        lblTitleKpi3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblTitleKpi3.Location = new System.Drawing.Point(18, 16);
        lblTitleKpi3.Name = "lblTitleKpi3";
        lblTitleKpi3.Size = new System.Drawing.Size(134, 13);
        lblTitleKpi3.TabIndex = 0;
        lblTitleKpi3.Text = "RESTING IN CLINIC NOW";
        // 
        // pnlKpi4
        // 
        pnlKpi4.BackColor = System.Drawing.Color.White;
        pnlKpi4.Controls.Add(lblLowStock);
        pnlKpi4.Controls.Add(lblTitleKpi4);
        pnlKpi4.Location = new System.Drawing.Point(768, 5);
        pnlKpi4.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
        pnlKpi4.Name = "pnlKpi4";
        pnlKpi4.Size = new System.Drawing.Size(240, 105);
        pnlKpi4.TabIndex = 3;
        // 
        // lblLowStock
        // 
        lblLowStock.AutoSize = true;
        lblLowStock.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
        lblLowStock.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblLowStock.Location = new System.Drawing.Point(16, 38);
        lblLowStock.Name = "lblLowStock";
        lblLowStock.Size = new System.Drawing.Size(39, 47);
        lblLowStock.TabIndex = 1;
        lblLowStock.Text = "0";
        // 
        // lblTitleKpi4
        // 
        lblTitleKpi4.AutoSize = true;
        lblTitleKpi4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
        lblTitleKpi4.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblTitleKpi4.Location = new System.Drawing.Point(18, 16);
        lblTitleKpi4.Name = "lblTitleKpi4";
        lblTitleKpi4.Size = new System.Drawing.Size(175, 13);
        lblTitleKpi4.TabIndex = 0;
        lblTitleKpi4.Text = "LOW STOCK & EXPIRED ALERTS";
        // 
        // DashboardControl
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        Controls.Add(pnlBody);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "DashboardControl";
        Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
        Size = new System.Drawing.Size(1100, 650);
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
