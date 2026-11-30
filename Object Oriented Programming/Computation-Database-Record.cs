using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Object_Oriented_Programming
{
    public sealed class RecordHistoryEntry
    {
        private string _propertyName = string.Empty;
        private string _location = string.Empty;
        private int _rentalDays;
        private int _occupants;
        private decimal _totalPrice;

        public string PropertyName
        {
            get => _propertyName;
            init => _propertyName = value?.Trim() ?? string.Empty;
        }

        public string Location
        {
            get => _location;
            init => _location = value?.Trim() ?? string.Empty;
        }

        public int RentalDays
        {
            get => _rentalDays;
            init => _rentalDays = Math.Max(0, value);
        }

        public int Occupants
        {
            get => _occupants;
            init => _occupants = Math.Max(0, value);
        }

        public decimal TotalPrice
        {
            get => _totalPrice;
            init => _totalPrice = Math.Max(0m, value);
        }
    }

    public abstract class RentalRecordRepositoryBase
    {
        protected string TableName { get; }
        protected string ConnectionString { get; }

        protected RentalRecordRepositoryBase(string tableName, string connectionString)
        {
            TableName = tableName;
            ConnectionString = connectionString;
        }

        public abstract void EnsureTableReady();
        public abstract bool TrySaveRecord(RecordHistoryEntry entry, out string message);
        public abstract void SyncActiveStatus(string? activeUserName, bool isLoggedIn);
    }

    public sealed class RecordHistoryRepository : RentalRecordRepositoryBase
    {
        public RecordHistoryRepository()
            : base("tbl_RecordHistory", DatabaseInitializer.AppDbConnectionString)
        {
        }

        public override void EnsureTableReady()
        {
            DatabaseInitializer.EnsureDatabaseReady();

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            string createTableSql = $"""
                IF OBJECT_ID(N'[dbo].[{TableName}]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[{TableName}]
                    (
                        [id_record]     INT            IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [user_name]     VARCHAR(150)   NOT NULL,
                        [property_name] VARCHAR(150)   NOT NULL,
                        [location]      VARCHAR(200)   NOT NULL,
                        [rental_days]   INT            NOT NULL,
                        [occupants]     INT            NOT NULL,
                        [total_price]   DECIMAL(18,2)  NOT NULL,
                        [is_active]     BIT            NOT NULL DEFAULT(1),
                        [reserved_at]   DATETIME2(0)   NOT NULL DEFAULT SYSDATETIME()
                    );
                END
                ELSE IF COL_LENGTH(N'[dbo].[{TableName}]', N'is_active') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[{TableName}]
                    ADD [is_active] BIT NOT NULL CONSTRAINT [DF_{TableName}_is_active] DEFAULT(1);
                END
                """;

            using var command = new SqlCommand(createTableSql, connection);
            command.ExecuteNonQuery();
        }

        public override void SyncActiveStatus(string? activeUserName, bool isLoggedIn)
        {
            EnsureTableReady();

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            if (!isLoggedIn || string.IsNullOrWhiteSpace(activeUserName))
            {
                string resetAllSql = $"UPDATE [dbo].[{TableName}] SET [is_active] = CAST(0 AS BIT);";
                using var resetCmd = new SqlCommand(resetAllSql, connection);
                resetCmd.ExecuteNonQuery();
                return;
            }

            string syncSql = $"""
                UPDATE h
                SET [is_active] = CASE
                    WHEN h.[user_name] = @user_name THEN CAST(1 AS BIT)
                    ELSE CAST(0 AS BIT)
                END
                FROM [dbo].[{TableName}] h;
                """;

            using var command = new SqlCommand(syncSql, connection);
            command.Parameters.Add("@user_name", SqlDbType.VarChar, 150).Value = activeUserName.Trim();
            command.ExecuteNonQuery();
        }

        public void SyncActiveStatusWithLogInfos()
        {
            string? activeUser = GetActiveUserName();
            SyncActiveStatus(activeUser, !string.IsNullOrWhiteSpace(activeUser));
        }

        public string? GetActiveUserName()
        {
            DatabaseInitializer.EnsureDatabaseReady();

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            string sql = """
                SELECT TOP (1) [user_name]
                FROM [dbo].[tbl_logInfos]
                WHERE [is_active] = 1
                ORDER BY [id_login] DESC;
                """;

            using var command = new SqlCommand(sql, connection);
            object? result = command.ExecuteScalar();
            return result == null || result == DBNull.Value ? null : result.ToString();
        }

        public override bool TrySaveRecord(RecordHistoryEntry entry, out string message)
        {
            EnsureTableReady();

            string? activeUserName = GetActiveUserName();
            if (string.IsNullOrWhiteSpace(activeUserName))
            {
                message = "No active logged-in account found (is_active = 1 in tbl_logInfos). Please log in first.";
                return false;
            }

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            string upsertSql = $"""
                IF EXISTS (SELECT 1 FROM [dbo].[{TableName}] WHERE [user_name] = @user_name)
                BEGIN
                    UPDATE [dbo].[{TableName}]
                    SET
                        [property_name] = @property_name,
                        [location]      = @location,
                        [rental_days]   = @rental_days,
                        [occupants]     = @occupants,
                        [total_price]   = @total_price,
                        [is_active]     = CAST(1 AS BIT),
                        [reserved_at]   = SYSDATETIME()
                    WHERE [user_name] = @user_name;
                END
                ELSE
                BEGIN
                    INSERT INTO [dbo].[{TableName}]
                    (
                        [user_name],
                        [property_name],
                        [location],
                        [rental_days],
                        [occupants],
                        [total_price],
                        [is_active]
                    )
                    VALUES
                    (
                        @user_name,
                        @property_name,
                        @location,
                        @rental_days,
                        @occupants,
                        @total_price,
                        CAST(1 AS BIT)
                    );
                END
                """;

            using var command = new SqlCommand(upsertSql, connection);
            command.Parameters.Add("@user_name", SqlDbType.VarChar, 150).Value = activeUserName;
            command.Parameters.Add("@property_name", SqlDbType.VarChar, 150).Value = entry.PropertyName;
            command.Parameters.Add("@location", SqlDbType.VarChar, 200).Value = entry.Location;
            command.Parameters.Add("@rental_days", SqlDbType.Int).Value = entry.RentalDays;
            command.Parameters.Add("@occupants", SqlDbType.Int).Value = entry.Occupants;
            command.Parameters.Add("@total_price", SqlDbType.Decimal).Value = entry.TotalPrice;
            command.Parameters["@total_price"].Precision = 18;
            command.Parameters["@total_price"].Scale = 2;

            command.ExecuteNonQuery();
            message = $"Saved/updated rental record for active user '{activeUserName}'.";
            return true;
        }
    }
}