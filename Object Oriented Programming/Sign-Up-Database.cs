using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Object_Oriented_Programming
{
    public sealed class SignUpDatabaseRepository : SqlServerServiceBase
    {
        private const string TableName = "tbl_logInfos";

        private static readonly HashSet<string> AllowedLookupColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "user_name",
            "contact_no",
            "email_address"
        };

        public SignUpDatabaseRepository()
            : base(@"(localdb)\MSSQLLocalDB", "db_OOP1")
        {
        }

        public bool IsFieldTaken(string columnName, string value)
        {
            if (!AllowedLookupColumns.Contains(columnName))
            {
                throw new ArgumentException($"Unsupported lookup column '{columnName}'.", nameof(columnName));
            }

            DatabaseInitializer.EnsureDatabaseReady();

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            string checkQuery = $"SELECT COUNT(1) FROM [dbo].[{TableName}] WHERE [{columnName}] = @Value";
            using var checkCmd = new SqlCommand(checkQuery, conn);
            checkCmd.Parameters.Add("@Value", SqlDbType.VarChar, 150).Value = value.Trim();

            int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());
            return existingCount > 0;
        }

        public int RegisterActiveUser(string username, string password, string contactNo, string email)
        {
            DatabaseInitializer.EnsureDatabaseReady();

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var transaction = conn.BeginTransaction();

            string resetActiveSql = $"UPDATE [dbo].[{TableName}] SET [is_active] = CAST(0 AS BIT);";
            using (var resetCmd = new SqlCommand(resetActiveSql, conn, transaction))
            {
                resetCmd.ExecuteNonQuery();
            }

            string insertQuery = $"""
                INSERT INTO [dbo].[{TableName}]
                    ([user_name], [pass_word], [contact_no], [email_address], [is_active])
                VALUES
                    (@username, @password, @contactNo, @email, CAST(1 AS BIT));
                """;

            int rowsAffected;
            using (var insertCmd = new SqlCommand(insertQuery, conn, transaction))
            {
                insertCmd.Parameters.Add("@username", SqlDbType.VarChar, 150).Value = username.Trim();
                insertCmd.Parameters.Add("@password", SqlDbType.VarChar, 150).Value = password;
                insertCmd.Parameters.Add("@contactNo", SqlDbType.VarChar, 150).Value = contactNo.Trim();
                insertCmd.Parameters.Add("@email", SqlDbType.VarChar, 150).Value = email.Trim();

                rowsAffected = insertCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return rowsAffected;
        }
    }
}