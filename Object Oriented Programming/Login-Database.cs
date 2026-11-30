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

    public abstract class SessionStateRepositoryBase : SqlServerServiceBase
    {
        protected SessionStateRepositoryBase(string serverName, string databaseName)
            : base(serverName, databaseName)
        {
        }

        public abstract void SetSessionActiveState(string? userName, bool isActive);
    }

    public sealed class LoginSessionRepository : SessionStateRepositoryBase
    {
        private const string LogInfosTable = "tbl_logInfos";
        private const string RecordHistoryTable = "tbl_RecordHistory";

        public LoginSessionRepository(string serverName = @"(localdb)\MSSQLLocalDB", string databaseName = "db_OOP1")
            : base(serverName, databaseName)
        {
        }

        public string? ResolveUserName(string usernameOrEmail)
        {
            DatabaseInitializer.EnsureDatabaseReady();

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            string lookupSql = $"""
                SELECT TOP (1) [user_name]
                FROM [dbo].[{LogInfosTable}]
                WHERE [user_name] = @login OR [email_address] = @login
                ORDER BY [id_login] DESC;
                """;

            using var command = new SqlCommand(lookupSql, connection);
            command.Parameters.Add("@login", SqlDbType.VarChar, 150).Value = usernameOrEmail.Trim();

            object? result = command.ExecuteScalar();
            return result == null || result == DBNull.Value ? null : result.ToString();
        }

        public override void SetSessionActiveState(string? userName, bool isActive)
        {
            DatabaseInitializer.EnsureDatabaseReady();

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            byte bitValue = isActive ? (byte)1 : (byte)0;

            string resetLogInfosSql = $"UPDATE [dbo].[{LogInfosTable}] SET [is_active] = CAST(0 AS BIT);";
            using (var resetLogCmd = new SqlCommand(resetLogInfosSql, connection, transaction))
            {
                resetLogCmd.ExecuteNonQuery();
            }

            if (isActive && !string.IsNullOrWhiteSpace(userName))
            {
                string activateLogSql = $"""
                    UPDATE [dbo].[{LogInfosTable}]
                    SET [is_active] = CAST(1 AS BIT)
                    WHERE [user_name] = @user_name;
                    """;

                using var activateLogCmd = new SqlCommand(activateLogSql, connection, transaction);
                activateLogCmd.Parameters.Add("@user_name", SqlDbType.VarChar, 150).Value = userName.Trim();
                activateLogCmd.ExecuteNonQuery();
            }

            if (OBJECT_ID_EXISTS(connection, transaction, RecordHistoryTable))
            {
                if (isActive && !string.IsNullOrWhiteSpace(userName))
                {
                    string syncHistorySql = $"""
                        UPDATE h
                        SET [is_active] = CASE
                            WHEN h.[user_name] = @user_name THEN CAST(1 AS BIT)
                            ELSE CAST(0 AS BIT)
                        END
                        FROM [dbo].[{RecordHistoryTable}] h;
                        """;

                    using var historyCmd = new SqlCommand(syncHistorySql, connection, transaction);
                    historyCmd.Parameters.Add("@user_name", SqlDbType.VarChar, 150).Value = userName.Trim();
                    historyCmd.ExecuteNonQuery();
                }
                else
                {
                    string resetHistorySql = $"UPDATE [dbo].[{RecordHistoryTable}] SET [is_active] = CAST(0 AS BIT);";
                    using var resetHistoryCmd = new SqlCommand(resetHistorySql, connection, transaction);
                    resetHistoryCmd.ExecuteNonQuery();
                }
            }

            transaction.Commit();
        }

        private static bool OBJECT_ID_EXISTS(SqlConnection connection, SqlTransaction transaction, string tableName)
        {
            const string checkSql = "SELECT OBJECT_ID(@fullName, N'U');";
            using var cmd = new SqlCommand(checkSql, connection, transaction);
            cmd.Parameters.Add("@fullName", SqlDbType.NVarChar, 260).Value = $"[dbo].[{tableName}]";
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value;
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
            var sessionRepository = new LoginSessionRepository();
            string? resolvedUserName = sessionRepository.ResolveUserName(usernameOrEmail);
            if (string.IsNullOrWhiteSpace(resolvedUserName))
            {
                return false;
            }

            sessionRepository.SetSessionActiveState(resolvedUserName, isActive: true);
            return true;
        }

        public static int LogoutUser(int? idLogin = null)
        {
            EnsureDatabaseReady();

            if (!idLogin.HasValue)
            {
                var sessionRepository = new LoginSessionRepository();
                sessionRepository.SetSessionActiveState(userName: null, isActive: false);
                return 1;
            }

            using var connection = new SqlConnection(AppDbConnectionString);
            connection.Open();

            string logoutSingleSql = $"""
                UPDATE [dbo].[{TableName}]
                SET [is_active] = CAST(0 AS BIT)
                WHERE [id_login] = @id_login;
                """;

            using var singleCmd = new SqlCommand(logoutSingleSql, connection);
            singleCmd.Parameters.Add("@id_login", SqlDbType.Int).Value = idLogin.Value;
            return singleCmd.ExecuteNonQuery();
        }
    }
}