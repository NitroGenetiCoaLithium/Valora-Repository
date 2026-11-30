using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Object_Oriented_Programming
{
    public sealed class TransactionHistoryRepository : StandaloneSqlRepositoryBase
    {
        private const string TableName = "tbl_Transactions";

        public TransactionHistoryRepository(
            string serverInstance = @"(localdb)\MSSQLLocalDB",
            string databaseName = "db_OOP1")
            : base(serverInstance, databaseName)
        {
            EnsureDatabaseAndSchema();
        }

        protected override void EnsureTables(string connectionString)
        {
            string sql = $@"
IF OBJECT_ID(N'dbo.{TableName}', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.{TableName} (
        TransactionId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL DEFAULT N'guest',
        UnitName NVARCHAR(80) NOT NULL,
        Location NVARCHAR(120) NOT NULL,
        MonthlyRent DECIMAL(10,1) NOT NULL,
        TotalAmount DECIMAL(12,2) NOT NULL,
        Status NVARCHAR(30) NOT NULL DEFAULT N'Reserved',
        ReservedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END
ELSE IF COL_LENGTH(N'dbo.{TableName}', N'Username') IS NULL
BEGIN
    ALTER TABLE dbo.{TableName}
    ADD Username NVARCHAR(100) NOT NULL CONSTRAINT DF_tbl_Transactions_Username DEFAULT N'guest';
END";

            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        public void InsertTransaction(RentalTransactionRecord record)
        {
            if (record == null)
            {
                throw new ArgumentNullException(nameof(record));
            }

            if (string.IsNullOrWhiteSpace(record.Username))
            {
                throw new InvalidOperationException("Cannot record a transaction without an active logged-in username.");
            }

            EnsureDatabaseAndSchema();

            string sql = $@"
INSERT INTO dbo.{TableName} (Username, UnitName, Location, MonthlyRent, TotalAmount, Status, ReservedAt)
VALUES (@Username, @UnitName, @Location, @MonthlyRent, @TotalAmount, @Status, @ReservedAt);";

            using SqlConnection conn = new SqlConnection(DatabaseConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", record.Username.Trim());
            cmd.Parameters.AddWithValue("@UnitName", record.UnitName);
            cmd.Parameters.AddWithValue("@Location", record.Location);
            cmd.Parameters.AddWithValue("@MonthlyRent", record.MonthlyRent);
            cmd.Parameters.AddWithValue("@TotalAmount", record.TotalAmount);
            cmd.Parameters.AddWithValue("@Status", record.Status);
            cmd.Parameters.AddWithValue("@ReservedAt", record.ReservedAt);
            cmd.ExecuteNonQuery();
        }

        public IReadOnlyList<RentalTransactionRecord> GetTransactionsForUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return Array.Empty<RentalTransactionRecord>();
            }

            EnsureDatabaseAndSchema();

            string activeUser = username.Trim();
            List<RentalTransactionRecord> list = new List<RentalTransactionRecord>();

            string sql = $@"
SELECT TransactionId, Username, UnitName, Location, MonthlyRent, TotalAmount, Status, ReservedAt
FROM dbo.{TableName}
WHERE LOWER(LTRIM(RTRIM(Username))) = LOWER(@Username)
ORDER BY TransactionId DESC;";

            using SqlConnection conn = new SqlConnection(DatabaseConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", activeUser);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string rowUser = reader.IsDBNull(1) ? string.Empty : reader.GetString(1).Trim();
                if (!string.Equals(rowUser, activeUser, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                list.Add(new RentalTransactionRecord
                {
                    TransactionId = reader.GetInt32(0),
                    Username = rowUser,
                    UnitName = reader.GetString(2),
                    Location = reader.GetString(3),
                    MonthlyRent = reader.GetDecimal(4),
                    TotalAmount = reader.GetDecimal(5),
                    Status = reader.GetString(6),
                    ReservedAt = reader.GetDateTime(7)
                });
            }

            return list;
        }
    }

    public static class TransactionHistoryService
    {
        private static readonly List<RentalTransactionRecord> SessionTransactions = new List<RentalTransactionRecord>();
        private static readonly TransactionHistoryRepository Repository = new TransactionHistoryRepository();
        private static readonly UnitRepository UnitsRepo = new UnitRepository();

        private static string? ResolveCurrentUsername()
        {
            string? sessionUser = UserSessionContext.CurrentUsername?.Trim();
            if (!string.IsNullOrWhiteSpace(sessionUser) &&
                !string.Equals(sessionUser, "guest", StringComparison.OrdinalIgnoreCase))
            {
                return sessionUser;
            }

            try
            {
                string? dbActiveUser = new RecordHistoryRepository().GetActiveUserName()?.Trim();
                if (!string.IsNullOrWhiteSpace(dbActiveUser))
                {
                    return dbActiveUser;
                }
            }
            catch
            {
                // Ignore if lookup fails.
            }

            return !string.IsNullOrWhiteSpace(sessionUser) ? sessionUser : null;
        }

        public static void RecordReservation(
            string unitName,
            string location,
            decimal monthlyRent,
            decimal totalAmount,
            int unitId = 0,
            string status = "Reserved")
        {
            string? activeUser = ResolveCurrentUsername();
            if (string.IsNullOrWhiteSpace(activeUser))
            {
                return;
            }

            string cleanName = (unitName ?? string.Empty).Trim();
            string cleanLocation = (location ?? string.Empty).Trim();

            RentalTransactionRecord item = new RentalTransactionRecord
            {
                TransactionId = SessionTransactions.Count + 1,
                Username = activeUser,
                UnitName = cleanName,
                Location = cleanLocation,
                MonthlyRent = monthlyRent,
                TotalAmount = totalAmount > 0m ? totalAmount : monthlyRent,
                Status = string.IsNullOrWhiteSpace(status) ? "Reserved" : status.Trim(),
                ReservedAt = DateTime.Now
            };

            SessionTransactions.Insert(0, item);

            try
            {
                Repository.InsertTransaction(item);
            }
            catch
            {
                // Keep session history available even if LocalDB is unavailable.
            }

            try
            {
                UnitsRepo.MarkUnitReserved(unitId, cleanName, cleanLocation);
            }
            catch
            {
                // Ignore if LocalDB is unavailable.
            }

            foreach (Form openForm in System.Windows.Forms.Application.OpenForms)
            {
                if (openForm is Form3 homeForm)
                {
                    homeForm.RemoveReservedUnit(unitId, cleanName, cleanLocation);
                }
            }   
        }

        public static IReadOnlyList<RentalTransactionRecord> GetTransactionsForCurrentUser()
        {
            string? activeUser = ResolveCurrentUsername();
            if (string.IsNullOrWhiteSpace(activeUser))
            {
                return Array.Empty<RentalTransactionRecord>();
            }

            List<RentalTransactionRecord> merged = new List<RentalTransactionRecord>();

            foreach (RentalTransactionRecord s in SessionTransactions)
            {
                if (string.Equals(s.Username?.Trim(), activeUser, StringComparison.OrdinalIgnoreCase))
                {
                    merged.Add(s);
                }
            }

            try
            {
                foreach (RentalTransactionRecord dbRow in Repository.GetTransactionsForUser(activeUser))
                {
                    if (!string.Equals(dbRow.Username?.Trim(), activeUser, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    bool alreadyInSession = merged.Exists(s =>
                        string.Equals(s.Username?.Trim(), activeUser, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(s.UnitName, dbRow.UnitName, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(s.Location, dbRow.Location, StringComparison.OrdinalIgnoreCase) &&
                        s.TotalAmount == dbRow.TotalAmount &&
                        Math.Abs((s.ReservedAt - dbRow.ReservedAt).TotalSeconds) < 5);

                    if (!alreadyInSession)
                    {
                        merged.Add(dbRow);
                    }
                }
            }
            catch
            {
                // Fallback to filtered SessionTransactions only.
            }

            return merged;
        }
    }
}
