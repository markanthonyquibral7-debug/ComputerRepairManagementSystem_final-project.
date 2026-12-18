#nullable disable
using ComputerRepairManagementSystem;

namespace CRMSForm
{
    /// <summary>Pop-up form for adding a technician. The technician ID is generated automatically.</summary>
    internal class AddTechnicianForm : Form
    {
        private readonly Database _db;
        private TextBox txtName, txtPhone, txtEmail;
        private Label lblError;
        private RoundButton btnCreate, btnCancel;

        public Technician CreatedTechnician { get; private set; }

        public AddTechnicianForm(Database db)
        {
            _db = db;
            FormKit.StyleDialog(this, "New Technician", new Size(460, 372));
            BuildUi();
        }

        private void BuildUi()
        {
            var card = new CardPanel { Location = new Point(16, 16), Size = new Size(428, 340) };
            Controls.Add(card);

            string nextId;
            try { nextId = _db.PeekNextTechId(); } catch { nextId = "(assigned on save)"; }

            FormKit.Caption(card, "TECHNICIAN ID (AUTO)", 24, 18);
            FormKit.ReadOnlyInput(card, 24, 38, 380, nextId);

            FormKit.Caption(card, "FULL NAME *", 24, 86);
            txtName = FormKit.Input(card, 24, 106, 380, "Full name");

            FormKit.Caption(card, "PHONE", 24, 150);
            txtPhone = FormKit.Input(card, 24, 170, 380, "Optional");

            FormKit.Caption(card, "EMAIL", 24, 214);
            txtEmail = FormKit.Input(card, 24, 234, 380, "Optional");

            lblError = new Label
            {
                AutoSize = false,
                Location = new Point(24, 270),
                Size = new Size(380, 22),
                ForeColor = Theme.Danger,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F)
            };
            card.Controls.Add(lblError);

            btnCancel = new RoundButton
            {
                Primary = false,
                Text = "Cancel",
                Location = new Point(164, 288),
                Size = new Size(110, 38),
                DialogResult = DialogResult.Cancel
            };
            btnCreate = new RoundButton
            {
                Text = "Add Technician",
                Location = new Point(284, 288),
                Size = new Size(120, 38)
            };
            btnCreate.Click += btnCreate_Click;
            card.Controls.Add(btnCancel);
            card.Controls.Add(btnCreate);

            AcceptButton = btnCreate;
            CancelButton = btnCancel;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            try
            {
                CreatedTechnician = _db.AddTechnician(txtName.Text, txtPhone.Text, txtEmail.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                lblError.Text = ex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the technician:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
