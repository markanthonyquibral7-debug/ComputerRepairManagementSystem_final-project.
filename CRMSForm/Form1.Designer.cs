#nullable disable
namespace CRMSForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            lblFooter = new Label();
            navTechnician = new NavButton();
            navCustomer = new NavButton();
            lblNavCaption = new Label();
            lblBrandSub = new Label();
            lblBrand = new Label();
            pnlMain = new Panel();
            pnlPages = new Panel();
            pageTechnician = new Panel();
            cardTickets = new CardPanel();
            gridTickets = new DataGridView();
            pnlTechActions = new Panel();
            btnDelete = new RoundButton();
            btnNewTech = new RoundButton();
            btnNewTicket = new RoundButton();
            btnRefresh = new RoundButton();
            btnUpdate = new RoundButton();
            cmbStatus = new ComboBox();
            lblNewStatus = new Label();
            lblTicketsTitle = new Label();
            cardLogin = new CardPanel();
            lblTechState = new Label();
            btnTechLogin = new RoundButton();
            txtTechId = new TextBox();
            lblTechId = new Label();
            pageCustomer = new Panel();
            cardResult = new CardPanel();
            stepper = new StatusStepper();
            lblValCost = new Label();
            lblCapCost = new Label();
            lblValStatus = new StatusBadge();
            lblCapStatus = new Label();
            lblValDevice = new Label();
            lblCapDevice = new Label();
            lblValCustomer = new Label();
            lblCapCustomer = new Label();
            lblValTicket = new Label();
            lblCapTicket = new Label();
            divResult = new Panel();
            lblResultTitle = new Label();
            cardSearch = new CardPanel();
            lblCustMessage = new Label();
            btnCustSearch = new RoundButton();
            txtCustTicket = new TextBox();
            lblCustTicket = new Label();
            pnlBanner = new BannerPanel();
            lblPageSubtitle = new Label();
            lblPageTitle = new Label();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlPages.SuspendLayout();
            pageTechnician.SuspendLayout();
            cardTickets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTickets).BeginInit();
            pnlTechActions.SuspendLayout();
            cardLogin.SuspendLayout();
            pageCustomer.SuspendLayout();
            cardResult.SuspendLayout();
            cardSearch.SuspendLayout();
            pnlBanner.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 30, 58);
            pnlSidebar.Controls.Add(lblFooter);
            pnlSidebar.Controls.Add(navTechnician);
            pnlSidebar.Controls.Add(navCustomer);
            pnlSidebar.Controls.Add(lblNavCaption);
            pnlSidebar.Controls.Add(lblBrandSub);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(4, 4, 4, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(290, 850);
            pnlSidebar.TabIndex = 0;
            // 
            // lblFooter
            // 
            lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.FromArgb(100, 116, 139);
            lblFooter.Location = new Point(31, 800);
            lblFooter.Margin = new Padding(4, 0, 4, 0);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(101, 20);
            lblFooter.TabIndex = 0;
            lblFooter.Text = "© 2026 CRMS";
            // 
            // navTechnician
            // 
            navTechnician.BackColor = Color.FromArgb(15, 30, 58);
            navTechnician.FlatStyle = FlatStyle.Flat;
            navTechnician.Font = new Font("Segoe UI Semibold", 10.5F);
            navTechnician.IconGlyph = "";
            navTechnician.Location = new Point(15, 262);
            navTechnician.Margin = new Padding(4, 4, 4, 4);
            navTechnician.Name = "navTechnician";
            navTechnician.Size = new Size(260, 58);
            navTechnician.TabIndex = 1;
            navTechnician.Text = "Technician Portal";
            navTechnician.UseVisualStyleBackColor = false;
            navTechnician.Click += navTechnician_Click;
            // 
            // navCustomer
            // 
            navCustomer.Active = true;
            navCustomer.BackColor = Color.FromArgb(15, 30, 58);
            navCustomer.FlatStyle = FlatStyle.Flat;
            navCustomer.Font = new Font("Segoe UI Semibold", 10.5F);
            navCustomer.IconGlyph = "";
            navCustomer.Location = new Point(15, 198);
            navCustomer.Margin = new Padding(4, 4, 4, 4);
            navCustomer.Name = "navCustomer";
            navCustomer.Size = new Size(260, 58);
            navCustomer.TabIndex = 0;
            navCustomer.Text = "Customer Portal";
            navCustomer.UseVisualStyleBackColor = false;
            navCustomer.Click += navCustomer_Click;
            // 
            // lblNavCaption
            // 
            lblNavCaption.AutoSize = true;
            lblNavCaption.BackColor = Color.Transparent;
            lblNavCaption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNavCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblNavCaption.Location = new Point(31, 165);
            lblNavCaption.Margin = new Padding(4, 0, 4, 0);
            lblNavCaption.Name = "lblNavCaption";
            lblNavCaption.Size = new Size(70, 19);
            lblNavCaption.TabIndex = 2;
            lblNavCaption.Text = "PORTALS";
            // 
            // lblBrandSub
            // 
            lblBrandSub.BackColor = Color.Transparent;
            lblBrandSub.Font = new Font("Segoe UI", 9F);
            lblBrandSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSub.Location = new Point(31, 85);
            lblBrandSub.Margin = new Padding(4, 0, 4, 0);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(238, 45);
            lblBrandSub.TabIndex = 3;
            lblBrandSub.Text = "Computer Repair\r\nManagement System";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.BackColor = Color.Transparent;
            lblBrand.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(28, 30);
            lblBrand.Margin = new Padding(4, 0, 4, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(125, 50);
            lblBrand.TabIndex = 4;
            lblBrand.Text = "CRMS";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(244, 246, 251);
            pnlMain.Controls.Add(pnlPages);
            pnlMain.Controls.Add(pnlBanner);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(290, 0);
            pnlMain.Margin = new Padding(4, 4, 4, 4);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1010, 850);
            pnlMain.TabIndex = 1;
            // 
            // pnlPages
            // 
            pnlPages.BackColor = Color.FromArgb(244, 246, 251);
            pnlPages.Controls.Add(pageTechnician);
            pnlPages.Controls.Add(pageCustomer);
            pnlPages.Dock = DockStyle.Fill;
            pnlPages.Location = new Point(0, 150);
            pnlPages.Margin = new Padding(4, 4, 4, 4);
            pnlPages.Name = "pnlPages";
            pnlPages.Padding = new Padding(40, 30, 40, 30);
            pnlPages.Size = new Size(1010, 700);
            pnlPages.TabIndex = 0;
            // 
            // pageTechnician
            // 
            pageTechnician.BackColor = Color.Transparent;
            pageTechnician.Controls.Add(cardTickets);
            pageTechnician.Controls.Add(cardLogin);
            pageTechnician.Dock = DockStyle.Fill;
            pageTechnician.Location = new Point(40, 30);
            pageTechnician.Margin = new Padding(4, 4, 4, 4);
            pageTechnician.Name = "pageTechnician";
            pageTechnician.Size = new Size(930, 640);
            pageTechnician.TabIndex = 1;
            pageTechnician.Visible = false;
            // 
            // cardTickets
            // 
            cardTickets.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardTickets.BackColor = Color.Transparent;
            cardTickets.Controls.Add(gridTickets);
            cardTickets.Controls.Add(pnlTechActions);
            cardTickets.Controls.Add(lblTicketsTitle);
            cardTickets.Location = new Point(0, 132);
            cardTickets.Margin = new Padding(4, 4, 4, 4);
            cardTickets.Name = "cardTickets";
            cardTickets.Padding = new Padding(25, 18, 25, 12);
            cardTickets.Size = new Size(930, 508);
            cardTickets.TabIndex = 1;
            // 
            // gridTickets
            // 
            gridTickets.AllowUserToAddRows = false;
            gridTickets.AllowUserToDeleteRows = false;
            gridTickets.AllowUserToResizeColumns = false;
            gridTickets.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 251, 253);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(30, 58, 138);
            gridTickets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            gridTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTickets.BackgroundColor = Color.White;
            gridTickets.BorderStyle = BorderStyle.None;
            gridTickets.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridTickets.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            gridTickets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            gridTickets.ColumnHeadersHeight = 38;
            gridTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            gridTickets.DefaultCellStyle = dataGridViewCellStyle3;
            gridTickets.Dock = DockStyle.Fill;
            gridTickets.EnableHeadersVisualStyles = false;
            gridTickets.GridColor = Color.FromArgb(237, 241, 247);
            gridTickets.Location = new Point(25, 60);
            gridTickets.Margin = new Padding(4, 4, 4, 4);
            gridTickets.MultiSelect = false;
            gridTickets.Name = "gridTickets";
            gridTickets.ReadOnly = true;
            gridTickets.RowHeadersVisible = false;
            gridTickets.RowHeadersWidth = 51;
            gridTickets.RowTemplate.Height = 40;
            gridTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTickets.Size = new Size(880, 306);
            gridTickets.TabIndex = 1;
            gridTickets.CellDoubleClick += gridTickets_CellDoubleClick;
            gridTickets.CellFormatting += gridTickets_CellFormatting;
            gridTickets.SelectionChanged += gridTickets_SelectionChanged;
            // 
            // pnlTechActions
            // 
            pnlTechActions.BackColor = Color.Transparent;
            pnlTechActions.Controls.Add(btnDelete);
            pnlTechActions.Controls.Add(btnNewTech);
            pnlTechActions.Controls.Add(btnNewTicket);
            pnlTechActions.Controls.Add(btnRefresh);
            pnlTechActions.Controls.Add(btnUpdate);
            pnlTechActions.Controls.Add(cmbStatus);
            pnlTechActions.Controls.Add(lblNewStatus);
            pnlTechActions.Dock = DockStyle.Bottom;
            pnlTechActions.Enabled = false;
            pnlTechActions.Location = new Point(25, 366);
            pnlTechActions.Margin = new Padding(4, 4, 4, 4);
            pnlTechActions.Name = "pnlTechActions";
            pnlTechActions.Size = new Size(880, 130);
            pnlTechActions.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Transparent;
            btnDelete.Danger = true;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 12F);
            btnDelete.Location = new Point(295, 75);
            btnDelete.Margin = new Padding(4, 4, 4, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 42);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete Ticket";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnNewTech
            // 
            btnNewTech.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewTech.BackColor = Color.Transparent;
            btnNewTech.FlatStyle = FlatStyle.Flat;
            btnNewTech.Font = new Font("Segoe UI Semibold", 10F);
            btnNewTech.Location = new Point(735, 21);
            btnNewTech.Margin = new Padding(4, 4, 4, 4);
            btnNewTech.Name = "btnNewTech";
            btnNewTech.Primary = false;
            btnNewTech.Size = new Size(145, 42);
            btnNewTech.TabIndex = 4;
            btnNewTech.Text = "+ Technician";
            btnNewTech.UseVisualStyleBackColor = false;
            btnNewTech.Click += btnNewTech_Click;
            // 
            // btnNewTicket
            // 
            btnNewTicket.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewTicket.BackColor = Color.Transparent;
            btnNewTicket.FlatStyle = FlatStyle.Flat;
            btnNewTicket.Font = new Font("Segoe UI Semibold", 10F);
            btnNewTicket.Location = new Point(578, 21);
            btnNewTicket.Margin = new Padding(4, 4, 4, 4);
            btnNewTicket.Name = "btnNewTicket";
            btnNewTicket.Size = new Size(150, 42);
            btnNewTicket.TabIndex = 3;
            btnNewTicket.Text = "+ New Ticket";
            btnNewTicket.UseVisualStyleBackColor = false;
            btnNewTicket.Click += btnNewTicket_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Transparent;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 10F);
            btnRefresh.Location = new Point(458, 21);
            btnRefresh.Margin = new Padding(4, 4, 4, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Primary = false;
            btnRefresh.Size = new Size(105, 42);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Transparent;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 10F);
            btnUpdate.Location = new Point(295, 21);
            btnUpdate.Margin = new Padding(4, 4, 4, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 42);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update Status";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 10.5F);
            cmbStatus.Items.AddRange(new object[] { "Diagnosing", "In Progress", "Awaiting Parts", "Ready for Pickup" });
            cmbStatus.Location = new Point(72, 25);
            cmbStatus.Margin = new Padding(4, 4, 4, 4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(209, 31);
            cmbStatus.TabIndex = 0;
            // 
            // lblNewStatus
            // 
            lblNewStatus.AutoSize = true;
            lblNewStatus.Font = new Font("Segoe UI", 10F);
            lblNewStatus.ForeColor = Color.FromArgb(75, 85, 99);
            lblNewStatus.Location = new Point(0, 30);
            lblNewStatus.Margin = new Padding(4, 0, 4, 0);
            lblNewStatus.Name = "lblNewStatus";
            lblNewStatus.Size = new Size(60, 23);
            lblNewStatus.TabIndex = 6;
            lblNewStatus.Text = "Status:";
            // 
            // lblTicketsTitle
            // 
            lblTicketsTitle.Dock = DockStyle.Top;
            lblTicketsTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTicketsTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTicketsTitle.Location = new Point(25, 18);
            lblTicketsTitle.Margin = new Padding(4, 0, 4, 0);
            lblTicketsTitle.Name = "lblTicketsTitle";
            lblTicketsTitle.Size = new Size(880, 42);
            lblTicketsTitle.TabIndex = 2;
            lblTicketsTitle.Text = "Repair Tickets  (double-click a row for full details)";
            lblTicketsTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTicketsTitle.Click += lblTicketsTitle_Click;
            // 
            // cardLogin
            // 
            cardLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cardLogin.BackColor = Color.Transparent;
            cardLogin.Controls.Add(lblTechState);
            cardLogin.Controls.Add(btnTechLogin);
            cardLogin.Controls.Add(txtTechId);
            cardLogin.Controls.Add(lblTechId);
            cardLogin.Location = new Point(0, 0);
            cardLogin.Margin = new Padding(4, 4, 4, 4);
            cardLogin.Name = "cardLogin";
            cardLogin.Size = new Size(930, 115);
            cardLogin.TabIndex = 0;
            // 
            // lblTechState
            // 
            lblTechState.AutoSize = true;
            lblTechState.Font = new Font("Segoe UI", 10F);
            lblTechState.ForeColor = Color.FromArgb(107, 114, 128);
            lblTechState.Location = new Point(482, 55);
            lblTechState.Margin = new Padding(4, 0, 4, 0);
            lblTechState.Name = "lblTechState";
            lblTechState.Size = new Size(116, 23);
            lblTechState.TabIndex = 0;
            lblTechState.Text = "Not logged in";
            // 
            // btnTechLogin
            // 
            btnTechLogin.BackColor = Color.Transparent;
            btnTechLogin.FlatStyle = FlatStyle.Flat;
            btnTechLogin.Font = new Font("Segoe UI Semibold", 10F);
            btnTechLogin.Location = new Point(322, 45);
            btnTechLogin.Margin = new Padding(4, 4, 4, 4);
            btnTechLogin.Name = "btnTechLogin";
            btnTechLogin.Size = new Size(138, 42);
            btnTechLogin.TabIndex = 1;
            btnTechLogin.Text = "Log In";
            btnTechLogin.UseVisualStyleBackColor = false;
            btnTechLogin.Click += btnTechLogin_Click;
            // 
            // txtTechId
            // 
            txtTechId.BorderStyle = BorderStyle.FixedSingle;
            txtTechId.CharacterCasing = CharacterCasing.Upper;
            txtTechId.Font = new Font("Segoe UI", 12F);
            txtTechId.Location = new Point(30, 48);
            txtTechId.Margin = new Padding(4, 4, 4, 4);
            txtTechId.Name = "txtTechId";
            txtTechId.PlaceholderText = "e.g. TECH101";
            txtTechId.Size = new Size(274, 34);
            txtTechId.TabIndex = 0;
            // 
            // lblTechId
            // 
            lblTechId.AutoSize = true;
            lblTechId.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTechId.ForeColor = Color.FromArgb(107, 114, 128);
            lblTechId.Location = new Point(30, 18);
            lblTechId.Margin = new Padding(4, 0, 4, 0);
            lblTechId.Name = "lblTechId";
            lblTechId.Size = new Size(120, 20);
            lblTechId.TabIndex = 2;
            lblTechId.Text = "TECHNICIAN ID";
            // 
            // pageCustomer
            // 
            pageCustomer.BackColor = Color.Transparent;
            pageCustomer.Controls.Add(cardResult);
            pageCustomer.Controls.Add(cardSearch);
            pageCustomer.Dock = DockStyle.Fill;
            pageCustomer.Location = new Point(40, 30);
            pageCustomer.Margin = new Padding(4, 4, 4, 4);
            pageCustomer.Name = "pageCustomer";
            pageCustomer.Size = new Size(930, 640);
            pageCustomer.TabIndex = 0;
            // 
            // cardResult
            // 
            cardResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cardResult.BackColor = Color.Transparent;
            cardResult.Controls.Add(stepper);
            cardResult.Controls.Add(lblValCost);
            cardResult.Controls.Add(lblCapCost);
            cardResult.Controls.Add(lblValStatus);
            cardResult.Controls.Add(lblCapStatus);
            cardResult.Controls.Add(lblValDevice);
            cardResult.Controls.Add(lblCapDevice);
            cardResult.Controls.Add(lblValCustomer);
            cardResult.Controls.Add(lblCapCustomer);
            cardResult.Controls.Add(lblValTicket);
            cardResult.Controls.Add(lblCapTicket);
            cardResult.Controls.Add(divResult);
            cardResult.Controls.Add(lblResultTitle);
            cardResult.Location = new Point(0, 172);
            cardResult.Margin = new Padding(4, 4, 4, 4);
            cardResult.Name = "cardResult";
            cardResult.Size = new Size(930, 375);
            cardResult.TabIndex = 1;
            // 
            // stepper
            // 
            stepper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            stepper.BackColor = Color.Transparent;
            stepper.Font = new Font("Segoe UI", 9F);
            stepper.Location = new Point(30, 255);
            stepper.Margin = new Padding(4, 4, 4, 4);
            stepper.Name = "stepper";
            stepper.Size = new Size(870, 88);
            stepper.TabIndex = 0;
            stepper.TabStop = false;
            // 
            // lblValCost
            // 
            lblValCost.AutoEllipsis = true;
            lblValCost.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblValCost.ForeColor = Color.FromArgb(31, 56, 100);
            lblValCost.Location = new Point(330, 188);
            lblValCost.Margin = new Padding(4, 0, 4, 0);
            lblValCost.Name = "lblValCost";
            lblValCost.Size = new Size(270, 42);
            lblValCost.TabIndex = 1;
            lblValCost.Text = "-";
            // 
            // lblCapCost
            // 
            lblCapCost.AutoSize = true;
            lblCapCost.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCapCost.ForeColor = Color.FromArgb(107, 114, 128);
            lblCapCost.Location = new Point(330, 168);
            lblCapCost.Margin = new Padding(4, 0, 4, 0);
            lblCapCost.Name = "lblCapCost";
            lblCapCost.Size = new Size(132, 20);
            lblCapCost.TabIndex = 2;
            lblCapCost.Text = "ESTIMATED COST";
            // 
            // lblValStatus
            // 
            lblValStatus.BackColor = Color.Transparent;
            lblValStatus.Font = new Font("Segoe UI Semibold", 10F);
            lblValStatus.Location = new Point(30, 192);
            lblValStatus.Margin = new Padding(4, 0, 4, 0);
            lblValStatus.Name = "lblValStatus";
            lblValStatus.Size = new Size(50, 38);
            lblValStatus.TabIndex = 3;
            lblValStatus.Text = "-";
            // 
            // lblCapStatus
            // 
            lblCapStatus.AutoSize = true;
            lblCapStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCapStatus.ForeColor = Color.FromArgb(107, 114, 128);
            lblCapStatus.Location = new Point(30, 168);
            lblCapStatus.Margin = new Padding(4, 0, 4, 0);
            lblCapStatus.Name = "lblCapStatus";
            lblCapStatus.Size = new Size(119, 20);
            lblCapStatus.TabIndex = 4;
            lblCapStatus.Text = "REPAIR STATUS";
            // 
            // lblValDevice
            // 
            lblValDevice.AutoEllipsis = true;
            lblValDevice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblValDevice.ForeColor = Color.FromArgb(17, 24, 39);
            lblValDevice.Location = new Point(630, 112);
            lblValDevice.Margin = new Padding(4, 0, 4, 0);
            lblValDevice.Name = "lblValDevice";
            lblValDevice.Size = new Size(270, 35);
            lblValDevice.TabIndex = 5;
            lblValDevice.Text = "-";
            // 
            // lblCapDevice
            // 
            lblCapDevice.AutoSize = true;
            lblCapDevice.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCapDevice.ForeColor = Color.FromArgb(107, 114, 128);
            lblCapDevice.Location = new Point(630, 88);
            lblCapDevice.Margin = new Padding(4, 0, 4, 0);
            lblCapDevice.Name = "lblCapDevice";
            lblCapDevice.Size = new Size(60, 20);
            lblCapDevice.TabIndex = 6;
            lblCapDevice.Text = "DEVICE";
            // 
            // lblValCustomer
            // 
            lblValCustomer.AutoEllipsis = true;
            lblValCustomer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblValCustomer.ForeColor = Color.FromArgb(17, 24, 39);
            lblValCustomer.Location = new Point(330, 112);
            lblValCustomer.Margin = new Padding(4, 0, 4, 0);
            lblValCustomer.Name = "lblValCustomer";
            lblValCustomer.Size = new Size(270, 35);
            lblValCustomer.TabIndex = 7;
            lblValCustomer.Text = "-";
            // 
            // lblCapCustomer
            // 
            lblCapCustomer.AutoSize = true;
            lblCapCustomer.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCapCustomer.ForeColor = Color.FromArgb(107, 114, 128);
            lblCapCustomer.Location = new Point(330, 88);
            lblCapCustomer.Margin = new Padding(4, 0, 4, 0);
            lblCapCustomer.Name = "lblCapCustomer";
            lblCapCustomer.Size = new Size(88, 20);
            lblCapCustomer.TabIndex = 8;
            lblCapCustomer.Text = "CUSTOMER";
            // 
            // lblValTicket
            // 
            lblValTicket.AutoEllipsis = true;
            lblValTicket.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblValTicket.ForeColor = Color.FromArgb(17, 24, 39);
            lblValTicket.Location = new Point(30, 112);
            lblValTicket.Margin = new Padding(4, 0, 4, 0);
            lblValTicket.Name = "lblValTicket";
            lblValTicket.Size = new Size(270, 35);
            lblValTicket.TabIndex = 9;
            lblValTicket.Text = "-";
            // 
            // lblCapTicket
            // 
            lblCapTicket.AutoSize = true;
            lblCapTicket.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCapTicket.ForeColor = Color.FromArgb(107, 114, 128);
            lblCapTicket.Location = new Point(30, 88);
            lblCapTicket.Margin = new Padding(4, 0, 4, 0);
            lblCapTicket.Name = "lblCapTicket";
            lblCapTicket.Size = new Size(59, 20);
            lblCapTicket.TabIndex = 10;
            lblCapTicket.Text = "TICKET";
            // 
            // divResult
            // 
            divResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            divResult.BackColor = Color.FromArgb(226, 231, 240);
            divResult.Location = new Point(30, 68);
            divResult.Margin = new Padding(4, 4, 4, 4);
            divResult.Name = "divResult";
            divResult.Size = new Size(870, 1);
            divResult.TabIndex = 11;
            // 
            // lblResultTitle
            // 
            lblResultTitle.AutoSize = true;
            lblResultTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblResultTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblResultTitle.Location = new Point(30, 20);
            lblResultTitle.Margin = new Padding(4, 0, 4, 0);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(156, 30);
            lblResultTitle.TabIndex = 12;
            lblResultTitle.Text = "Repair Details";
            // 
            // cardSearch
            // 
            cardSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cardSearch.BackColor = Color.Transparent;
            cardSearch.Controls.Add(lblCustMessage);
            cardSearch.Controls.Add(btnCustSearch);
            cardSearch.Controls.Add(txtCustTicket);
            cardSearch.Controls.Add(lblCustTicket);
            cardSearch.Location = new Point(0, 0);
            cardSearch.Margin = new Padding(4, 4, 4, 4);
            cardSearch.Name = "cardSearch";
            cardSearch.Size = new Size(930, 155);
            cardSearch.TabIndex = 0;
            // 
            // lblCustMessage
            // 
            lblCustMessage.AutoSize = true;
            lblCustMessage.Font = new Font("Segoe UI", 10F);
            lblCustMessage.ForeColor = Color.FromArgb(107, 114, 128);
            lblCustMessage.Location = new Point(30, 110);
            lblCustMessage.Margin = new Padding(4, 0, 4, 0);
            lblCustMessage.Name = "lblCustMessage";
            lblCustMessage.Size = new Size(497, 23);
            lblCustMessage.TabIndex = 0;
            lblCustMessage.Text = "Enter your ticket number to see your repair status and estimate.";
            // 
            // btnCustSearch
            // 
            btnCustSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCustSearch.BackColor = Color.Transparent;
            btnCustSearch.FlatStyle = FlatStyle.Flat;
            btnCustSearch.Font = new Font("Segoe UI Semibold", 10F);
            btnCustSearch.Location = new Point(700, 50);
            btnCustSearch.Margin = new Padding(4, 4, 4, 4);
            btnCustSearch.Name = "btnCustSearch";
            btnCustSearch.Size = new Size(200, 42);
            btnCustSearch.TabIndex = 1;
            btnCustSearch.Text = "Look Up";
            btnCustSearch.UseVisualStyleBackColor = false;
            btnCustSearch.Click += btnCustSearch_Click;
            // 
            // txtCustTicket
            // 
            txtCustTicket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustTicket.BorderStyle = BorderStyle.FixedSingle;
            txtCustTicket.CharacterCasing = CharacterCasing.Upper;
            txtCustTicket.Font = new Font("Segoe UI", 12F);
            txtCustTicket.Location = new Point(30, 52);
            txtCustTicket.Margin = new Padding(4, 4, 4, 4);
            txtCustTicket.Name = "txtCustTicket";
            txtCustTicket.PlaceholderText = "e.g. REP-2026-001";
            txtCustTicket.Size = new Size(650, 34);
            txtCustTicket.TabIndex = 0;
            // 
            // lblCustTicket
            // 
            lblCustTicket.AutoSize = true;
            lblCustTicket.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCustTicket.ForeColor = Color.FromArgb(107, 114, 128);
            lblCustTicket.Location = new Point(30, 22);
            lblCustTicket.Margin = new Padding(4, 0, 4, 0);
            lblCustTicket.Name = "lblCustTicket";
            lblCustTicket.Size = new Size(184, 20);
            lblCustTicket.TabIndex = 2;
            lblCustTicket.Text = "REPAIR TICKET NUMBER";
            // 
            // pnlBanner
            // 
            pnlBanner.BackColor = Color.FromArgb(15, 30, 58);
            pnlBanner.Controls.Add(lblPageSubtitle);
            pnlBanner.Controls.Add(lblPageTitle);
            pnlBanner.Dock = DockStyle.Top;
            pnlBanner.Location = new Point(0, 0);
            pnlBanner.Margin = new Padding(4, 4, 4, 4);
            pnlBanner.Name = "pnlBanner";
            pnlBanner.Size = new Size(1010, 150);
            pnlBanner.TabIndex = 1;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.BackColor = Color.Transparent;
            lblPageSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblPageSubtitle.ForeColor = Color.FromArgb(203, 220, 245);
            lblPageSubtitle.Location = new Point(44, 95);
            lblPageSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(313, 25);
            lblPageSubtitle.TabIndex = 0;
            lblPageSubtitle.Text = "Check your repair status and estimate.";
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.White;
            lblPageTitle.Location = new Point(40, 32);
            lblPageTitle.Margin = new Padding(4, 0, 4, 0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(305, 50);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Customer Portal";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1300, 850);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(1196, 813);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Computer Repair Management System";
            Load += Form1_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlPages.ResumeLayout(false);
            pageTechnician.ResumeLayout(false);
            cardTickets.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridTickets).EndInit();
            pnlTechActions.ResumeLayout(false);
            pnlTechActions.PerformLayout();
            cardLogin.ResumeLayout(false);
            cardLogin.PerformLayout();
            pageCustomer.ResumeLayout(false);
            cardResult.ResumeLayout(false);
            cardResult.PerformLayout();
            cardSearch.ResumeLayout(false);
            cardSearch.PerformLayout();
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblBrand;
        private Label lblBrandSub;
        private Label lblNavCaption;
        private NavButton navCustomer;
        private NavButton navTechnician;
        private Label lblFooter;
        private Panel pnlMain;
        private BannerPanel pnlBanner;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Panel pnlPages;
        private Panel pageCustomer;
        private CardPanel cardSearch;
        private Label lblCustTicket;
        private TextBox txtCustTicket;
        private RoundButton btnCustSearch;
        private Label lblCustMessage;
        private CardPanel cardResult;
        private Label lblResultTitle;
        private Panel divResult;
        private Label lblCapTicket;
        private Label lblValTicket;
        private Label lblCapCustomer;
        private Label lblValCustomer;
        private Label lblCapDevice;
        private Label lblValDevice;
        private Label lblCapStatus;
        private StatusBadge lblValStatus;
        private Label lblCapCost;
        private Label lblValCost;
        private StatusStepper stepper;
        private Panel pageTechnician;
        private CardPanel cardLogin;
        private Label lblTechId;
        private TextBox txtTechId;
        private RoundButton btnTechLogin;
        private Label lblTechState;
        private CardPanel cardTickets;
        private Label lblTicketsTitle;
        private DataGridView gridTickets;
        private Panel pnlTechActions;
        private Label lblNewStatus;
        private ComboBox cmbStatus;
        private RoundButton btnUpdate;
        private RoundButton btnRefresh;
        private RoundButton btnNewTicket;
        private RoundButton btnNewTech;
        private RoundButton btnDelete;
    }
}
