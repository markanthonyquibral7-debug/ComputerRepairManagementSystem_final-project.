#nullable disable
using ComputerRepairManagementSystem;

namespace CRMSForm
{
    public partial class Form1 : Form
    {
        private readonly Database _db = new Database();
        private readonly PortalLoginMode _initialMode;
        private readonly string _initialTechId;
        private readonly string _initialTicketNumber;
        private string _loggedInTech;
        private Font _statusCellFont;

        public Form1()
            : this(PortalLoginMode.Customer, null, null)
        {
        }

        public Form1(PortalLoginMode initialMode, string initialTechId, string initialTicketNumber)
        {
            _initialMode = initialMode;
            _initialTechId = initialTechId;
            _initialTicketNumber = initialTicketNumber;

            InitializeComponent();
            pnlBanner.BackgroundPicture = Properties.Resources.computer;
            _statusCellFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            ApplyRoleAccess();
            ShowPage(_initialMode == PortalLoginMode.Technician ? 1 : 0);
        }

        /// <summary>Each role only gets its own portal.</summary>
        private void ApplyRoleAccess()
        {
            bool technician = _initialMode == PortalLoginMode.Technician;

            navCustomer.Visible = !technician;
            navTechnician.Visible = technician;

            (technician ? navTechnician : navCustomer).Location = navCustomer.Location;
            lblNavCaption.Text = technician ? "TECHNICIAN" : "CUSTOMER";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _db.Initialize();
            }
            catch (Exception ex)
            {
                pnlPages.Enabled = false;
                MessageBox.Show(
                    "Could not open the data file:\n" + ex.Message +
                    "\n\nData file location:\n" + _db.FilePath +
                    "\n\nFix or delete the file (a fresh one is created on the next start), or point the " +
                    "CRMS_DATA environment variable to another .json file.",
                    "Data error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearCustomerResult();

            if (_initialMode == PortalLoginMode.Technician && !string.IsNullOrWhiteSpace(_initialTechId))
            {
                txtTechId.Text = _initialTechId;
                btnTechLogin_Click(this, EventArgs.Empty);
            }
            else if (_initialMode == PortalLoginMode.Customer && !string.IsNullOrWhiteSpace(_initialTicketNumber))
            {
                txtCustTicket.Text = _initialTicketNumber;
                btnCustSearch_Click(this, EventArgs.Empty);
            }
            else
            {
                txtCustTicket.Focus();
            }
        }

        // ---------------- Navigation ----------------

        private void navCustomer_Click(object sender, EventArgs e) => ShowPage(0);

        private void navTechnician_Click(object sender, EventArgs e) => ShowPage(1);

        private void ShowPage(int page)
        {
            page = _initialMode == PortalLoginMode.Technician ? 1 : 0;
            bool customer = page == 0;

            pageCustomer.Visible = customer;
            pageTechnician.Visible = !customer;
            navCustomer.Active = customer;
            navTechnician.Active = !customer;

            if (customer)
            {
                lblPageTitle.Text = "Customer Portal";
                lblPageSubtitle.Text = "Check your repair status and estimate using your ticket number.";
                AcceptButton = btnCustSearch;
                txtCustTicket.Focus();
            }
            else
            {
                lblPageTitle.Text = "Technician Portal";
                lblPageSubtitle.Text = "Log in with your technician ID to review tickets and update repair statuses.";
                AcceptButton = btnTechLogin;
                txtTechId.Focus();
            }
        }

        // ---------------- Customer portal ----------------

        private void btnCustSearch_Click(object sender, EventArgs e)
        {
            string number = txtCustTicket.Text.Trim();

            if (number.Length == 0)
            {
                ShowCustomerMessage("Please enter your repair ticket number.", true);
                return;
            }

            try
            {
                RepairTicket ticket = _db.GetTicket(number);

                if (ticket == null)
                {
                    ClearCustomerResult();
                    ShowCustomerMessage("Ticket number not found.", true);
                    return;
                }

                lblValTicket.Text = ticket.TicketNumber;
                lblValCustomer.Text = ticket.CustomerName;
                lblValDevice.Text = ticket.DeviceModel;
                lblValStatus.SetStatus(ticket.Status);
                lblValCost.Text = ticket.EstimatedCost.ToString("C2");
                stepper.Current = Array.IndexOf(Theme.Statuses, ticket.Status);
                ShowCustomerMessage("Welcome, " + ticket.CustomerName + "!", false);
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void ClearCustomerResult()
        {
            lblValTicket.Text = lblValCustomer.Text = lblValDevice.Text = lblValCost.Text = "-";
            lblValStatus.SetStatus("-");
            stepper.Current = -1;
        }

        private void ShowCustomerMessage(string text, bool error)
        {
            lblCustMessage.Text = text;
            lblCustMessage.ForeColor = error ? Theme.Danger : Theme.Success;
        }

        // ---------------- Technician portal ----------------

        private void btnTechLogin_Click(object sender, EventArgs e)
        {
            string id = txtTechId.Text.Trim();

            try
            {
                if (id.Length == 0 || !_db.TechnicianExists(id))
                {
                    _loggedInTech = null;
                    pnlTechActions.Enabled = false;
                    gridTickets.DataSource = null;
                    lblTechState.Text = "Invalid Technician ID.";
                    lblTechState.ForeColor = Theme.Danger;
                    return;
                }

                _loggedInTech = id;
                lblTechState.Text = "Logged in as " + id;
                lblTechState.ForeColor = Theme.Success;
                pnlTechActions.Enabled = true;
                LoadTickets(null);
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        // ---------------- REPAIR TICKETS ----------------

        private void LoadTickets(string reselectTicket)
        {
            gridTickets.DataSource = _db.GetAllTickets();

            gridTickets.Columns["TicketNumber"].HeaderText = "TICKET";
            gridTickets.Columns["CustomerName"].HeaderText = "CUSTOMER";
            gridTickets.Columns["DeviceModel"].HeaderText = "DEVICE";
            gridTickets.Columns["Priority"].HeaderText = "PRIORITY";
            gridTickets.Columns["DateReceived"].HeaderText = "RECEIVED";
            gridTickets.Columns["DateReceived"].DefaultCellStyle.Format = "MMM d, yyyy";
            gridTickets.Columns["Status"].HeaderText = "STATUS";
            gridTickets.Columns["EstimatedCost"].HeaderText = "ESTIMATED COST";
            gridTickets.Columns["EstimatedCost"].DefaultCellStyle.Format = "C2";

            // FIX COLUMN TEXT DISPLAY
            gridTickets.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;

            gridTickets.ScrollBars = ScrollBars.Both;

            gridTickets.ColumnHeadersDefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            gridTickets.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            gridTickets.DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            gridTickets.AutoResizeColumns(
                DataGridViewAutoSizeColumnsMode.AllCells
            );

            // Reselect ticket
            gridTickets.ClearSelection();

            foreach (DataGridViewRow row in gridTickets.Rows)
            {
                if (reselectTicket == null ||
                    (row.DataBoundItem as RepairTicket)?.TicketNumber == reselectTicket)
                {
                    row.Selected = true;
                    gridTickets.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private RepairTicket SelectedTicket()
        {
            if (gridTickets.SelectedRows.Count == 0)
            {
                return null;
            }

            return gridTickets.SelectedRows[0].DataBoundItem as RepairTicket;
        }

        private void gridTickets_SelectionChanged(object sender, EventArgs e)
        {
            RepairTicket ticket = SelectedTicket();

            if (ticket != null)
            {
                int idx = cmbStatus.Items.IndexOf(ticket.Status);
                cmbStatus.SelectedIndex = idx;
            }
        }

        /// <summary>Colors the Status column text to match the status.</summary>
        private void gridTickets_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (gridTickets.Columns[e.ColumnIndex].DataPropertyName != "Status") return;

            Color c = Theme.StatusColor(e.Value.ToString());
            e.CellStyle.ForeColor = c;
            e.CellStyle.SelectionForeColor = c;
            e.CellStyle.Font = _statusCellFont;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            RepairTicket ticket = SelectedTicket();

            if (ticket == null)
            {
                MessageBox.Show("Select a ticket in the list first.", "No ticket selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Choose a new status.", "No status selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string newStatus = cmbStatus.SelectedItem.ToString();
                _db.UpdateStatus(ticket.TicketNumber, newStatus, _loggedInTech);
                LoadTickets(ticket.TicketNumber);

                lblTechState.Text = "Logged in as " + _loggedInTech + " - " + ticket.TicketNumber +
                                    " updated to " + newStatus;
                lblTechState.ForeColor = Theme.Success;
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            RepairTicket ticket = SelectedTicket();

            if (ticket == null)
            {
                MessageBox.Show("Select a ticket in the list first.", "No ticket selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete this ticket permanently?\n\n" +
                "Ticket: " + ticket.TicketNumber + "\n" +
                "Customer: " + ticket.CustomerName + "\n" +
                "Device: " + ticket.DeviceModel + "\n\n" +
                "This cannot be undone.",
                "Delete ticket", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes) return;

            try
            {
                int index = gridTickets.CurrentRow != null ? gridTickets.CurrentRow.Index : 0;
                bool removed = _db.DeleteTicket(ticket.TicketNumber);
                LoadTickets("\u0000none");

                if (gridTickets.Rows.Count > 0)
                {
                    int next = Math.Min(index, gridTickets.Rows.Count - 1);
                    gridTickets.ClearSelection();
                    gridTickets.Rows[next].Selected = true;
                    gridTickets.CurrentCell = gridTickets.Rows[next].Cells[0];
                }

                lblTechState.Text = "Logged in as " + _loggedInTech + " - " +
                                    (removed ? "deleted " + ticket.TicketNumber : ticket.TicketNumber + " was already deleted");
                lblTechState.ForeColor = Theme.Success;
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnNewTicket_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dlg = new AddTicketForm(_db, _loggedInTech))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    RepairTicket t = dlg.CreatedTicket;
                    LoadTickets(t.TicketNumber);

                    lblTechState.Text = "Logged in as " + _loggedInTech + " - created " + t.TicketNumber;
                    lblTechState.ForeColor = Theme.Success;

                    MessageBox.Show(
                        "Ticket created.\n\nTicket number: " + t.TicketNumber +
                        "\nCustomer: " + t.CustomerName + " (" + t.CustomerId + ")" +
                        "\n\nGive the ticket number to the customer so they can track the repair.",
                        "New ticket", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnNewTech_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dlg = new AddTechnicianForm(_db))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    Technician t = dlg.CreatedTechnician;

                    lblTechState.Text = "Logged in as " + _loggedInTech + " - added technician " + t.TechId;
                    lblTechState.ForeColor = Theme.Success;

                    MessageBox.Show(
                        "Technician added.\n\nTechnician ID: " + t.TechId + "\nName: " + t.FullName +
                        "\n\nThey can now log in with this ID.",
                        "New technician", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void gridTickets_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!(gridTickets.Rows[e.RowIndex].DataBoundItem is RepairTicket t)) return;

            string text =
                "Ticket:      " + t.TicketNumber + "\n" +
                "Received:    " + t.DateReceived.ToString("MMM d, yyyy h:mm tt") + "\n" +
                "Priority:    " + t.Priority + "      Status: " + t.Status + "\n\n" +
                "Customer:    " + t.CustomerName + " (" + t.CustomerId + ")\n" +
                "Phone:       " + Dash(t.CustomerPhone) + "\n" +
                "Email:       " + Dash(t.CustomerEmail) + "\n\n" +
                "Device:      " + Dash(t.DeviceType) + " - " + t.DeviceModel + "\n" +
                "Serial no.:  " + Dash(t.SerialNumber) + "\n" +
                "Problem:     " + Dash(t.ProblemDescription) + "\n" +
                "Notes:       " + Dash(t.Notes) + "\n\n" +
                "Estimate:    " + t.EstimatedCost.ToString("C2") + "\n" +
                "Created by:  " + Dash(t.CreatedBy) + "\n" +
                "Last update: " + (t.UpdatedAt.HasValue
                    ? t.UpdatedAt.Value.ToString("MMM d, yyyy h:mm tt") + " by " + Dash(t.UpdatedBy)
                    : "-");

            MessageBox.Show(text, "Ticket details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Dash(string s) =>
            string.IsNullOrWhiteSpace(s) ? "-" : s;

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadTickets(SelectedTicket()?.TicketNumber);
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        // ---------------- Helpers ----------------

        private static void ShowDbError(Exception ex)
        {
            MessageBox.Show("Data error:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void lblTicketsTitle_Click(object sender, EventArgs e)
        {
        }
    }
}
