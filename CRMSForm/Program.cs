using ComputerRepairManagementSystem;

namespace CRMSForm
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var db = new Database();
            try
            {
                db.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not open the data file:\n" + ex.Message +
                    "\n\nData file location:\n" + db.FilePath,
                    "Data error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var login = new LoginFormUI();
            if (login.ShowDialog() == DialogResult.OK)
            {
                var mainForm = new Form1(
                    login.SelectedRole,
                    login.LoggedInTechId,
                    login.InitialTicketNumber);
                Application.Run(mainForm);
            }
        }
    }
}
