
#nullable disable

using System;
using System.Windows.Forms;
using ComputerRepairManagementSystem;

namespace CRMSForm
{
    public partial class LoginFormUI : Form
    {
        private readonly Database db;

        public PortalLoginMode SelectedRole { get; private set; }
        public string LoggedInTechId { get; private set; }
        public string InitialTicketNumber { get; private set; }

        public LoginFormUI()
        {
            InitializeComponent();

            db = new Database();
            db.Initialize();

            txtID.Enabled = true;
            txtID.ReadOnly = false;
            txtID.Visible = true;
            txtID.BringToFront();

            if (cmbRole.Items.Count == 0)
            {
                cmbRole.Items.Add("Technician");
                cmbRole.Items.Add("Customer");
            }
            cmbRole.SelectedIndex = 0;

            Shown += (sender, e) => txtID.Focus();
        }

        private void LoginFormUI_Load(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userId = txtID.Text.Trim();

            if (string.IsNullOrWhiteSpace(userId))
            {
                MessageBox.Show("Please enter your Technician ID or Repair Ticket Number.");
                txtID.Focus();
                return;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please select your login role.");
                return;
            }

            string role = cmbRole.SelectedItem.ToString();

            try
            {
                if (role == "Technician")
                {
                    if (!db.TechnicianExists(userId))
                    {
                        MessageBox.Show("Technician ID not found.");
                        txtID.Clear();
                        txtID.Focus();
                        return;
                    }

                    SelectedRole = PortalLoginMode.Technician;
                    LoggedInTechId = userId;
                    InitialTicketNumber = null;
                }
                else if (role == "Repair Ticket")
                {
                    RepairTicket ticket = db.GetTicket(userId);

                    if (ticket == null)
                    {
                        MessageBox.Show("Repair Ticket Number not found.");
                        txtID.Clear();
                        txtID.Focus();
                        return;
                    }

                    SelectedRole = PortalLoginMode.Customer;
                    LoggedInTechId = null;
                    InitialTicketNumber = ticket.TicketNumber;
                }
                else
                {
                    MessageBox.Show("Please select a valid login role.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to access the database.\n\n" + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void statusBadge1_Click(object sender, EventArgs e) { }
        private void navButton1_Click(object sender, EventArgs e) { }
        private void statusBadge1_Click_1(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void pnlLogin_Paint(object sender, PaintEventArgs e) { }

        private void pnlLogin_Paint_1(object sender, PaintEventArgs e)
        {


        }
    }
}
