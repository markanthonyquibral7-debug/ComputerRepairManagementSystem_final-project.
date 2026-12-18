
#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using ComputerRepairManagementSystem;

namespace CRMSForm
{
    /// <summary>
    /// Pop-up form for adding a technician.
    /// Technician ID is generated automatically.
    /// </summary>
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

            FormKit.StyleDialog(
                this,
                "Add New Technician",
                new Size(460, 372)
            );

            BuildUi();
        }

        private void BuildUi()
        {
            var card = new CardPanel
            {
                Location = new Point(16, 16),
                Size = new Size(428, 340)
            };

            Controls.Add(card);

            string nextId;

            try
            {
                nextId = _db.PeekNextTechId();
            }
            catch
            {
                nextId = "(Assigned automatically)";
            }

            FormKit.Caption(card, "TECHNICIAN ID (AUTO-GENERATED)", 24, 18);

            FormKit.ReadOnlyInput(
                card, 24, 38, 380, nextId
            );

            FormKit.Caption(card, "FULL NAME *", 24, 86);

            txtName = FormKit.Input(
                card, 24, 106, 380, "Enter technician's full name"
            );

            FormKit.Caption(card, "PHONE NUMBER", 24, 150);

            txtPhone = FormKit.Input(
                card, 24, 170, 380, "Enter phone number (optional)"
            );

            FormKit.Caption(card, "EMAIL ADDRESS", 24, 214);

            txtEmail = FormKit.Input(
                card, 24, 234, 380, "Enter email address (optional)"
            );

            lblError = new Label
            {
                AutoSize = false,
                Location = new Point(24, 270),
                Size = new Size(380, 22),
                ForeColor = Theme.Danger,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(lblError);

            btnCancel = new RoundButton
            {
                Primary = false,
                Text = "Cancel",
                Location = new Point(164, 288),
                Size = new Size(110, 38),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };

            btnCreate = new RoundButton
            {
                Text = "Add Technician",
                Location = new Point(284, 288),
                Size = new Size(120, 38),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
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
                CreatedTechnician = _db.AddTechnician(
                    txtName.Text.Trim(),
                    txtPhone.Text.Trim(),
                    txtEmail.Text.Trim()
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                lblError.Text = ex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save the technician:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
