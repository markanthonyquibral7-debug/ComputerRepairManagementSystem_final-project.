
#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace ComputerRepairManagementSystem
{
    public class Technician
    {
        public string TechId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }

    public class Customer
    {
        public string CustomerId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }

    public class RepairTicket
    {
        public string TicketNumber { get; set; }
        public string CustomerName { get; set; }
        public string DeviceModel { get; set; }
        public string Priority { get; set; } = "Normal";
        public string Status { get; set; } = "Diagnosing";
        public decimal EstimatedCost { get; set; }
        public DateTime DateReceived { get; set; } = DateTime.Now;
        public string CustomerId { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string DeviceType { get; set; }
        public string SerialNumber { get; set; }
        public string ProblemDescription { get; set; }
        public string Notes { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class NewTicketRequest
    {
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string DeviceType { get; set; }
        public string DeviceModel { get; set; }
        public string SerialNumber { get; set; }
        public string ProblemDescription { get; set; }
        public string Priority { get; set; }
        public decimal EstimatedCost { get; set; }
        public string Notes { get; set; }
        public string CreatedBy { get; set; }
    }

    public class Database
    {
        private const string DefaultConnectionString =
            @"Server=LAPTOP-0SQTA1RG\SQLEXPRESS;Database=ComputerRepairManagementSystem;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string _connStr;

        public string FilePath { get; }

        public Database()
        {
            string custom = Environment.GetEnvironmentVariable("CRMS_CONN");
            _connStr = string.IsNullOrWhiteSpace(custom)
                ? DefaultConnectionString : custom;

            var b = new SqlConnectionStringBuilder(_connStr);
            FilePath = "SQL Server: " + b.DataSource + " / " + b.InitialCatalog;
        }

        private SqlConnection Open()
        {
            var conn = new SqlConnection(_connStr);
            conn.Open();
            return conn;
        }

        public void Initialize()
        {
            try
            {
                using (SqlConnection conn = Open())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.Technicians", conn))
                {
                    cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException(
                    "Cannot connect to the SQL Server database.\n" +
                    FilePath +
                    "\n\nCheck that SQL Server is running and the database setup is complete.\n\n" +
                    ex.Message, ex);
            }
        }

        private static SqlCommand Cmd(
            SqlConnection conn,
            SqlTransaction tx,
            string sql,
            params (string name, object value)[] args)
        {
            var cmd = new SqlCommand(sql, conn, tx);

            foreach (var a in args)
                cmd.Parameters.AddWithValue(a.name, a.value ?? DBNull.Value);

            return cmd;
        }

        private static string S(SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null :
                Convert.ToString(r.GetValue(i));
        }

        private static decimal D(SqlDataReader r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0m :
                Convert.ToDecimal(r.GetValue(i));
        }

        private static int MaxNumber(
            IEnumerable<string> ids,
            string pattern,
            int group = 1,
            Func<Match, bool> filter = null)
        {
            int max = 0;

            foreach (string id in ids)
            {
                Match m = Regex.Match(
                    id ?? "", pattern, RegexOptions.IgnoreCase);

                if (m.Success &&
                    (filter == null || filter(m)) &&
                    int.TryParse(m.Groups[group].Value, out int n) &&
                    n > max)
                {
                    max = n;
                }
            }

            return max;
        }

        private static List<string> Column(
            SqlConnection conn,
            SqlTransaction tx,
            string sql)
        {
            var list = new List<string>();

            using (SqlCommand cmd = Cmd(conn, tx, sql))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                    list.Add(r.IsDBNull(0) ? null :
                        Convert.ToString(r.GetValue(0)));
            }

            return list;
        }

        private static string NextTicketNumber(
            SqlConnection conn,
            SqlTransaction tx)
        {
            int year = DateTime.Now.Year;

            List<string> ids = Column(
                conn, tx,
                "SELECT TicketNumber FROM dbo.RepairTickets WITH (UPDLOCK, HOLDLOCK)");

            int max = MaxNumber(
                ids,
                @"^REP-(\d{4})-(\d+)$",
                2,
                m => m.Groups[1].Value == year.ToString());

            return "REP-" + year + "-" + (max + 1).ToString("000");
        }

        private static string NextTechId(
            SqlConnection conn,
            SqlTransaction tx)
        {
            List<string> ids = Column(
                conn, tx,
                "SELECT TechnicianID FROM dbo.Technicians WITH (UPDLOCK, HOLDLOCK)");

            int max = MaxNumber(ids, @"^TECH(\d+)$");

            return "TECH" + (max == 0 ? 101 : max + 1);
        }

        private const string TicketSelect = @"
            SELECT
                t.TicketNumber,
                t.CustomerID AS CustomerId,
                t.DeviceType,
                t.DeviceModel,
                t.SerialNumber,
                t.IssueDesc AS ProblemDescription,
                t.Priority,
                t.Status,
                t.Cost AS EstimatedCost,
                t.DateReceived,
                t.Notes,
                t.CreatedBy,
                t.UpdatedBy,
                t.UpdatedAt,
                c.FullName AS CustomerName,
                c.Phone AS CustomerPhone,
                c.Email AS CustomerEmail
            FROM dbo.RepairTickets t
            LEFT JOIN dbo.Customers c
                ON c.CustomerID = t.CustomerID ";

        private static RepairTicket ReadTicket(SqlDataReader r)
        {
            int upd = r.GetOrdinal("UpdatedAt");

            return new RepairTicket
            {
                TicketNumber = S(r, "TicketNumber"),
                CustomerId = S(r, "CustomerId"),
                DeviceType = S(r, "DeviceType"),
                DeviceModel = S(r, "DeviceModel"),
                SerialNumber = S(r, "SerialNumber"),
                ProblemDescription = S(r, "ProblemDescription"),
                Priority = S(r, "Priority") ?? "Normal",
                Status = S(r, "Status"),
                EstimatedCost = D(r, "EstimatedCost"),
                DateReceived = r.GetDateTime(
                    r.GetOrdinal("DateReceived")),
                Notes = S(r, "Notes"),
                CreatedBy = S(r, "CreatedBy"),
                UpdatedBy = S(r, "UpdatedBy"),
                UpdatedAt = r.IsDBNull(upd)
                    ? (DateTime?)null
                    : r.GetDateTime(upd),
                CustomerName = S(r, "CustomerName") ?? "(unknown customer)",
                CustomerPhone = S(r, "CustomerPhone"),
                CustomerEmail = S(r, "CustomerEmail")
            };
        }

        public bool TechnicianExists(string techId)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = Cmd(
                conn, null,
                @"SELECT COUNT(*) FROM dbo.Technicians
                  WHERE TechnicianID = @id AND IsActive = 1",
                ("@id", (techId ?? "").Trim())))
            {
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public List<Technician> GetTechnicians()
        {
            var list = new List<Technician>();

            using (SqlConnection conn = Open())
            using (SqlCommand cmd = Cmd(
                conn, null,
                @"SELECT TechnicianID, FullName, Phone, Email
                  FROM dbo.Technicians
                  WHERE IsActive = 1
                  ORDER BY TechnicianID"))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new Technician
                    {
                        TechId = S(r, "TechnicianID"),
                        FullName = S(r, "FullName"),
                        Phone = S(r, "Phone"),
                        Email = S(r, "Email")
                    });
                }
            }

            return list;
        }

        public string PeekNextTechId()
        {
            using (SqlConnection conn = Open())
                return NextTechId(conn, null);
        }

        public Technician AddTechnician(
            string fullName,
            string phone,
            string email)
        {
            fullName = (fullName ?? "").Trim();

            if (fullName.Length == 0)
                throw new ArgumentException(
                    "Please enter the technician's full name.");

            using (SqlConnection conn = Open())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                var tech = new Technician
                {
                    TechId = NextTechId(conn, tx),
                    FullName = fullName,
                    Phone = (phone ?? "").Trim(),
                    Email = (email ?? "").Trim()
                };

                using (SqlCommand cmd = Cmd(
                    conn, tx,
                    @"INSERT INTO dbo.Technicians
                      (TechnicianID, FullName, Phone, Email, IsActive)
                      VALUES (@id, @name, @phone, @email, 1)",
                    ("@id", tech.TechId),
                    ("@name", tech.FullName),
                    ("@phone", tech.Phone),
                    ("@email", tech.Email)))
                {
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return tech;
            }
        }

        public bool DeleteTechnician(string techId)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = Cmd(
                conn, null,
                @"UPDATE dbo.Technicians
                  SET IsActive = 0
                  WHERE TechnicianID = @id
                  AND IsActive = 1",
                ("@id", (techId ?? "").Trim())))
            {
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Customer> GetCustomers()
        {
            var list = new List<Customer>();

            using (SqlConnection conn = Open())
            using (SqlCommand cmd = Cmd(
                conn, null,
                @"SELECT CustomerID, FullName, Phone, Email
                  FROM dbo.Customers
                  ORDER BY FullName"))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new Customer
                    {
                        CustomerId = S(r, "CustomerID"),
                        FullName = S(r, "FullName"),
                        Phone = S(r, "Phone"),
                        Email = S(r, "Email")
                    });
                }
            }

            return list;
        }

        public RepairTicket GetTicket(string ticketNumber)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = Cmd(
                conn, null,
                TicketSelect + "WHERE t.TicketNumber = @n",
                ("@n", (ticketNumber ?? "").Trim())))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                return r.Read() ? ReadTicket(r) : null;
            }
        }

        public List<RepairTicket> GetAllTickets()
        {
            var list = new List<RepairTicket>();

            using (SqlConnection conn = Open())
            using (SqlCommand cmd = Cmd(
                conn, null,
                TicketSelect +
                "ORDER BY t.DateReceived DESC, t.TicketNumber"))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                    list.Add(ReadTicket(r));
            }

            return list;
        }

        public string PeekNextTicketNumber()
        {
            using (SqlConnection conn = Open())
                return NextTicketNumber(conn, null);
        }

        public RepairTicket AddTicket(NewTicketRequest r)
        {
            if (r == null)
                throw new ArgumentNullException(nameof(r));

            string name = (r.CustomerName ?? "").Trim();
            string phone = (r.Phone ?? "").Trim();
            string email = (r.Email ?? "").Trim();
            string model = (r.DeviceModel ?? "").Trim();
            string problem = (r.ProblemDescription ?? "").Trim();

            if (name.Length == 0)
                throw new ArgumentException(
                    "Please enter the customer's name.");

            if (model.Length == 0)
                throw new ArgumentException(
                    "Please enter the device model.");

            if (problem.Length == 0)
                throw new ArgumentException(
                    "Please describe the problem.");

            if (r.EstimatedCost < 0)
                throw new ArgumentException(
                    "Estimated cost cannot be negative.");

            if (email.Length > 0 &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException(
                    "That email address does not look right.");

            using (SqlConnection conn = Open())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                int customerId = 0;
                string customerName = name;
                string customerPhone = phone;
                string customerEmail = email;

                using (SqlCommand find = Cmd(
                    conn, tx,
                    @"SELECT TOP 1 CustomerID, FullName, Phone, Email
                      FROM dbo.Customers
                      WHERE FullName = @name
                      AND (@phone = '' OR Phone IS NULL
                           OR Phone = '' OR Phone = @phone)",
                    ("@name", name),
                    ("@phone", phone)))
                using (SqlDataReader rd = find.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        customerId = Convert.ToInt32(
                            rd["CustomerID"]);

                        customerName = S(rd, "FullName");
                        customerPhone =
                            string.IsNullOrWhiteSpace(S(rd, "Phone"))
                            ? phone : S(rd, "Phone");

                        customerEmail =
                            string.IsNullOrWhiteSpace(S(rd, "Email"))
                            ? email : S(rd, "Email");
                    }
                }

                if (customerId == 0)
                {
                    using (SqlCommand ins = Cmd(
                        conn, tx,
                        @"INSERT INTO dbo.Customers
                          (FullName, Phone, Email)
                          VALUES (@name, @phone, @email);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        ("@name", name),
                        ("@phone", phone),
                        ("@email", email)))
                    {
                        customerId = Convert.ToInt32(
                            ins.ExecuteScalar());
                    }
                }
                else
                {
                    using (SqlCommand upd = Cmd(
                        conn, tx,
                        @"UPDATE dbo.Customers
                          SET Phone = CASE
                                WHEN Phone IS NULL OR Phone = ''
                                THEN @phone ELSE Phone END,
                              Email = CASE
                                WHEN Email IS NULL OR Email = ''
                                THEN @email ELSE Email END
                          WHERE CustomerID = @id",
                        ("@phone", phone),
                        ("@email", email),
                        ("@id", customerId)))
                    {
                        upd.ExecuteNonQuery();
                    }
                }

                var ticket = new RepairTicket
                {
                    TicketNumber = NextTicketNumber(conn, tx),
                    CustomerId = customerId.ToString(),
                    DeviceType = string.IsNullOrWhiteSpace(r.DeviceType)
                        ? "Other" : r.DeviceType.Trim(),
                    DeviceModel = model,
                    SerialNumber = (r.SerialNumber ?? "").Trim(),
                    ProblemDescription = problem,
                    Priority = string.IsNullOrWhiteSpace(r.Priority)
                        ? "Normal" : r.Priority.Trim(),
                    Status = "Diagnosing",
                    EstimatedCost = r.EstimatedCost,
                    Notes = (r.Notes ?? "").Trim(),
                    DateReceived = DateTime.Now,
                    CreatedBy = r.CreatedBy,
                    CustomerName = customerName,
                    CustomerPhone = customerPhone,
                    CustomerEmail = customerEmail
                };

                using (SqlCommand cmd = Cmd(
                    conn, tx,
                    @"INSERT INTO dbo.RepairTickets
                      (TicketNumber, CustomerID, TechnicianID,
                       DeviceType, DeviceModel, SerialNumber,
                       IssueDesc, Priority, Status, Cost,
                       DateReceived, Notes, CreatedBy)
                      VALUES
                      (@tn, @cid, @tech, @dtype, @model, @serial,
                       @problem, @priority, @status, @cost,
                       @date, @notes, @by)",
                    ("@tn", ticket.TicketNumber),
                    ("@cid", customerId),
                    ("@tech", (object)r.CreatedBy ?? DBNull.Value),
                    ("@dtype", ticket.DeviceType),
                    ("@model", ticket.DeviceModel),
                    ("@serial", ticket.SerialNumber),
                    ("@problem", ticket.ProblemDescription),
                    ("@priority", ticket.Priority),
                    ("@status", ticket.Status),
                    ("@cost", ticket.EstimatedCost),
                    ("@date", ticket.DateReceived),
                    ("@notes", ticket.Notes),
                    ("@by", (object)r.CreatedBy ?? DBNull.Value)))
                {
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return ticket;
            }
        }

        public bool DeleteTicket(string ticketNumber)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = Cmd(
                conn, null,
                @"DELETE FROM dbo.RepairTickets
                  WHERE TicketNumber = @n",
                ("@n", (ticketNumber ?? "").Trim())))
            {
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateStatus(
            string ticketNumber,
            string newStatus,
            string techId)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = Cmd(
                conn, null,
                @"UPDATE dbo.RepairTickets
                  SET Status = @status,
                      TechnicianID = @by,
                      UpdatedBy = @by,
                      UpdatedAt = SYSDATETIME(),
                      DateCompleted = CASE
                          WHEN @status = 'Completed'
                          THEN COALESCE(DateCompleted, SYSDATETIME())
                          ELSE DateCompleted
                      END
                  WHERE TicketNumber = @n",
                ("@status", newStatus),
                ("@by", (object)techId ?? DBNull.Value),
                ("@n", (ticketNumber ?? "").Trim())))
            {
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
