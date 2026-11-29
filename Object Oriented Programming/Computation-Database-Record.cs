using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Object_Oriented_Programming
{
    public sealed class RecordHistoryEntry
    {
        public string PropertyName { get; init; } = string.Empty;
        public string Location { get; init; } = string.Empty;
        public int RentalDays { get; init; }
        public int Occupants { get; init; }
        public decimal TotalPrice { get; init; }
    }

    public static class RecordHistoryRepository
    {
        private const string HistoryTableName = "tbl_RecordHistory";

        public static void EnsureHistoryTableReady()
        {
            DatabaseInitializer.EnsureDatabaseReady();

            using var connection = new SqlConnection(DatabaseInitializer.AppDbConnectionString);
            connection.Open();

            string createTableSql = $"""
                IF OBJECT_ID(N'[dbo].[{HistoryTableName}]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[{HistoryTableName}]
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
                ELSE IF COL_LENGTH(N'[dbo].[{HistoryTableName}]', N'is_active') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[{HistoryTableName}]
                    ADD [is_active] BIT NOT NULL CONSTRAINT [DF_{HistoryTableName}_is_active] DEFAULT(1);
                END
                """;

            using var command = new SqlCommand(createTableSql, connection);
            command.ExecuteNonQuery();
        }

        public static void SyncActiveStatusWithLogInfos()
        {
            EnsureHistoryTableReady();

            using var connection = new SqlConnection(DatabaseInitializer.AppDbConnectionString);
            connection.Open();

            string syncSql = $"""
                UPDATE h
                SET [is_active] = CASE
                    WHEN EXISTS (
                        SELECT 1
                        FROM [dbo].[tbl_logInfos] l
                        WHERE l.[user_name] = h.[user_name]
                          AND l.[is_active] = 1
                    ) THEN CAST(1 AS BIT)
                    ELSE CAST(0 AS BIT)
                END
                FROM [dbo].[{HistoryTableName}] h;
                """;

            using var command = new SqlCommand(syncSql, connection);
            command.ExecuteNonQuery();
        }

        public static string? GetActiveUserName()
        {
            DatabaseInitializer.EnsureDatabaseReady();
            SyncActiveStatusWithLogInfos();

            using var connection = new SqlConnection(DatabaseInitializer.AppDbConnectionString);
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

        public static bool TrySaveRecord(RecordHistoryEntry entry, out string message)
        {
            EnsureHistoryTableReady();

            string? activeUserName = GetActiveUserName();
            if (string.IsNullOrWhiteSpace(activeUserName))
            {
                message = "No active logged-in account found (is_active = 1 in tbl_logInfos). Please log in first.";
                return false;
            }

            using var connection = new SqlConnection(DatabaseInitializer.AppDbConnectionString);
            connection.Open();

            string upsertSql = $"""
                IF EXISTS (SELECT 1 FROM [dbo].[{HistoryTableName}] WHERE [user_name] = @user_name)
                BEGIN
                    UPDATE [dbo].[{HistoryTableName}]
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
                    INSERT INTO [dbo].[{HistoryTableName}]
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