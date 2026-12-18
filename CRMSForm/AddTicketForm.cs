#nullable disable
using ComputerRepairManagementSystem;

namespace CRMSForm
{
    /// <summary>Pop-up form for registering a new repair ticket. The ticket number is generated automatically.</summary>
    internal class AddTicketForm : Form
    {
        private readonly Database _db;
        private readonly string _tech;
        private List<Customer> _customers = new List<Customer>();

        private TextBox txtName, txtPhone, txtEmail, txtModel, txtSerial, txtProblem, txtNotes;
        private ComboBox cmbType, cmbPriority;
        private NumericUpDown numCost;
        private Label lblError;
        private RoundButton btnCreate, btnCancel;

        public RepairTicket CreatedTicket { get; private set; }

        public AddTicketForm(Database db, string technicianId)
        {
            _db = db;
            _tech = technicianId;
            FormKit.StyleDialog(this, "New Repair Ticket", new Size(560, 640));
            BuildUi();

            try { _customers = _db.GetCustomers(); } catch { /* suggestions are optional */ }
            var names = new AutoCompleteStringCollection();
            foreach (Customer c in _customers) names.Add(c.FullName);
            txtName.AutoCompleteCustomSource = names;
            txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtName.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }

        private void BuildUi()
        {
            var card = new CardPanel
            {
                Location = new Point(16, 16),
                Size = new Size(528, 608),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            Controls.Add(card);

            // Row 1: system-generated values
            FormKit.Caption(card, "TICKET NUMBER (AUTO)", 24, 18);
            FormKit.ReadOnlyInput(card, 24, 38, 224, SafePeekTicketNumber());
            FormKit.Caption(card, "RECEIVED BY", 264, 18);
            FormKit.ReadOnlyInput(card, 264, 38, 240, _tech ?? "-");

            // Row 2: customer
            FormKit.Caption(card, "CUSTOMER NAME *", 24, 86);
            txtName = FormKit.Input(card, 24, 106, 480, "Full name");
            txtName.Leave += txtName_Leave;

            FormKit.Caption(card, "PHONE", 24, 150);
            txtPhone = FormKit.Input(card, 24, 170, 224, "e.g. 0917 123 4567");
            FormKit.Caption(card, "EMAIL", 264, 150);
            txtEmail = FormKit.Input(card, 264, 170, 240, "name@example.com");

            // Row 3: device
            FormKit.Caption(card, "DEVICE TYPE", 24, 214);
            cmbType = FormKit.Combo(card, 24, 234, 150, "Laptop", "Desktop", "Phone", "Tablet", "Printer", "Other");
            FormKit.Caption(card, "DEVICE MODEL *", 190, 214);
            txtModel = FormKit.Input(card, 190, 234, 314, "e.g. Dell XPS 15");

            FormKit.Caption(card, "SERIAL NUMBER", 24, 278);
            txtSerial = FormKit.Input(card, 24, 298, 224, "Optional");
            FormKit.Caption(card, "PRIORITY", 264, 278);
            cmbPriority = FormKit.Combo(card, 264, 298, 240, "Low", "Normal", "High", "Urgent");
            cmbPriority.SelectedItem = "Normal";

            // Row 4: problem + cost + notes
            FormKit.Caption(card, "PROBLEM DESCRIPTION *", 24, 342);
            txtProblem = FormKit.Input(card, 24, 362, 480, "What is wrong with the device?");
            txtProblem.Multiline = true;
            txtProblem.AcceptsReturn = true;
            txtProblem.ScrollBars = ScrollBars.Vertical;
            txtProblem.Height = 78;

            FormKit.Caption(card, "ESTIMATED COST", 24, 454);
            numCost = new NumericUpDown
            {
                DecimalPlaces = 2,
                Maximum = 10000000,
                Increment = 50,
                ThousandsSeparator = true,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(24, 474),
                Width = 224
            };
            card.Controls.Add(numCost);

            FormKit.Caption(card, "NOTES", 264, 454);
            txtNotes = FormKit.Input(card, 264, 474, 240, "Accessories, passwords, etc.");

            lblError = new Label
            {
                AutoSize = false,
                Location = new Point(24, 516),
                Size = new Size(480, 22),
                ForeColor = Theme.Danger,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F)
            };
            card.Controls.Add(lblError);

            btnCancel = new RoundButton
            {
                Primary = false,
                Text = "Cancel",
                Location = new Point(264, 548),
                Size = new Size(110, 38),
                DialogResult = DialogResult.Cancel
            };
            btnCreate = new RoundButton
            {
                Text = "Create Ticket",
                Location = new Point(384, 548),
                Size = new Size(120, 38)
            };
            btnCreate.Click += btnCreate_Click;
            card.Controls.Add(btnCancel);
            card.Controls.Add(btnCreate);

            AcceptButton = btnCreate;
            CancelButton = btnCancel;
        }

        private string SafePeekTicketNumber()
        {
            try { return _db.PeekNextTicketNumber(); }
            catch { return "(assigned on save)"; }
        }

        /// <summary>If the typed name matches a saved customer, fill in their phone / email.</summary>
        private void txtName_Leave(object sender, EventArgs e)
        {
            string typed = txtName.Text.Trim();
            Customer known = _customers.FirstOrDefault(c => string.Equals(c.FullName, typed, StringComparison.OrdinalIgnoreCase));
            if (known == null) return;
            if (txtPhone.Text.Length == 0) txtPhone.Text = known.Phone ?? "";
            if (txtEmail.Text.Length == 0) txtEmail.Text = known.Email ?? "";
        }

        private void InitializeComponent()
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            try
            {
                CreatedTicket = _db.AddTicket(new NewTicketRequest
                {
                    CustomerName = txtName.Text,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text,
                    DeviceType = cmbType.SelectedItem?.ToString(),
                    DeviceModel = txtModel.Text,
                    SerialNumber = txtSerial.Text,
                    ProblemDescription = txtProblem.Text,
                    Priority = cmbPriority.SelectedItem?.ToString(),
                    EstimatedCost = numCost.Value,
                    Notes = txtNotes.Text,
                    CreatedBy = _tech
                });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                lblError.Text = ex.Message; // a missing / invalid field
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the ticket:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
