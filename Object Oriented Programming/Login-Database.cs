using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Object_Oriented_Programming
{
    public abstract class SqlServerServiceBase
    {
        private readonly string _serverName;
        private readonly string _databaseName;

        protected SqlServerServiceBase(string serverName, string databaseName)
        {
            _serverName = serverName;
            _databaseName = databaseName;
        }

        protected string MasterConnectionString =>
            $"Server={_serverName};Database=master;Integrated Security=True;TrustServerCertificate=True;";

        public string ConnectionString =>
            $"Server={_serverName};Database={_databaseName};Integrated Security=True;TrustServerCertificate=True;";

        protected void EnsureDatabaseExists()
        {
            using var connection = new SqlConnection(MasterConnectionString);
            connection.Open();

            string createDatabaseSql = $"""
                IF DB_ID(N'{_databaseName}') IS NULL
                BEGIN
                    CREATE DATABASE [{_databaseName}];
                END
                """;

            using var command = new SqlCommand(createDatabaseSql, connection);
            command.ExecuteNonQuery();
        }

        public virtual void EnsureSchemaReady()
        {
            EnsureDatabaseExists();
        }
    }

    public sealed class DatabaseInitializer : SqlServerServiceBase
    {
        private const string DefaultServerName = @"(localdb)\MSSQLLocalDB";
        private const string DefaultDatabaseName = "db_OOP1";
        private const string TableName = "tbl_logInfos";

        private static readonly DatabaseInitializer Instance = new DatabaseInitializer();

        public DatabaseInitializer()
            : base(DefaultServerName, DefaultDatabaseName)
        {
        }

        public static string AppDbConnectionString => Instance.ConnectionString;

        public override void EnsureSchemaReady()
        {
            EnsureDatabaseExists();

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            string createTableSql = $"""
                IF OBJECT_ID(N'[dbo].[{TableName}]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[{TableName}]
                    (
                        [id_login]      INT           IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [user_name]     VARCHAR(150)  NOT NULL,
                        [pass_word]     VARCHAR(150)  NOT NULL,
                        [contact_no]    VARCHAR(150)  NOT NULL,
                        [email_address] VARCHAR(150)  NOT NULL,
                        [is_active]     BIT           NOT NULL DEFAULT(0)
                    );
                END
                """;

            using var command = new SqlCommand(createTableSql, connection);
            command.ExecuteNonQuery();
        }

        public static void EnsureDatabaseReady()
        {
            Instance.EnsureSchemaReady();
        }

        public static int InsertUser(string username, string password, string contactNo, string email, bool isActive = false)
        {
            EnsureDatabaseReady();

            using var connection = new SqlConnection(AppDbConnectionString);
            connection.Open();

            string insertSql = $"""
                INSERT INTO [dbo].[{TableName}]
                    ([user_name], [pass_word], [contact_no], [email_address], [is_active])
                VALUES
                    (@user_name, @pass_word, @contact_no, @email_address, @is_active);
                """;

            using var command = new SqlCommand(insertSql, connection);
            command.Parameters.Add("@user_name", SqlDbType.VarChar, 150).Value = username.Trim();
            command.Parameters.Add("@pass_word", SqlDbType.VarChar, 150).Value = password;
            command.Parameters.Add("@contact_no", SqlDbType.VarChar, 150).Value = contactNo.Trim();
            command.Parameters.Add("@email_address", SqlDbType.VarChar, 150).Value = email.Trim();
            command.Parameters.Add("@is_active", SqlDbType.Bit).Value = isActive;

            return command.ExecuteNonQuery();
        }

        public static bool SetActiveUserByLogin(string usernameOrEmail)
        {
            EnsureDatabaseReady();

            using var connection = new SqlConnection(AppDbConnectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            string resetSql = $"""
                UPDATE [dbo].[{TableName}]
                SET [is_active] = 0;
                """;

            using (var resetCmd = new SqlCommand(resetSql, connection, transaction))
            {
                resetCmd.ExecuteNonQuery();
            }

            string activateSql = $"""
                UPDATE [dbo].[{TableName}]
                SET [is_active] = 1
                WHERE [user_name] = @login OR [email_address] = @login;
                """;

            int rowsAffected;
            using (var activateCmd = new SqlCommand(activateSql, connection, transaction))
            {
                activateCmd.Parameters.Add("@login", SqlDbType.VarChar, 150).Value = usernameOrEmail.Trim();
                rowsAffected = activateCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return rowsAffected > 0;
        }

        public static int LogoutUser(int? idLogin = null)
        {
            EnsureDatabaseReady();

            using var connection = new SqlConnection(AppDbConnectionString);
            connection.Open();

            if (idLogin.HasValue)
            {
                string logoutSingleSql = $"""
                    UPDATE [dbo].[{TableName}]
                    SET [is_active] = CAST(0 AS BIT)
                    WHERE [id_login] = @id_login;
                    """;

                using var singleCmd = new SqlCommand(logoutSingleSql, connection);
                singleCmd.Parameters.Add("@id_login", SqlDbType.Int).Value = idLogin.Value;
                return singleCmd.ExecuteNonQuery();
            }

            string logoutAllSql = $"""
                UPDATE [dbo].[{TableName}]
                SET [is_active] = CAST(0 AS BIT);
                """;

            using var allCmd = new SqlCommand(logoutAllSql, connection);
            return allCmd.ExecuteNonQuery();
        }
    }
}