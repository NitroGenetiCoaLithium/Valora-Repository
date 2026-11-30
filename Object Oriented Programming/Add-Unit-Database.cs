using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace Object_Oriented_Programming
{
    public abstract class StandaloneSqlRepositoryBase
    {
        private readonly string _serverInstance;
        private readonly string _databaseName;

        protected StandaloneSqlRepositoryBase(string serverInstance, string databaseName)
        {
            _serverInstance = string.IsNullOrWhiteSpace(serverInstance)
                ? @"(localdb)\MSSQLLocalDB"
                : serverInstance.Trim();
            _databaseName = string.IsNullOrWhiteSpace(databaseName)
                ? "db_OOP1"
                : databaseName.Trim();
        }

        protected string MasterConnectionString =>
            $"Server={_serverInstance};Database=master;Integrated Security=True;TrustServerCertificate=True;";

        protected string DatabaseConnectionString =>
            $"Server={_serverInstance};Database={_databaseName};Integrated Security=True;TrustServerCertificate=True;";

        public void EnsureDatabaseAndSchema()
        {
            string createDbSql = $@"
IF DB_ID(N'{_databaseName.Replace("'", "''")}') IS NULL
BEGIN
    CREATE DATABASE [{_databaseName}];
END";

            using (SqlConnection masterConn = new SqlConnection(MasterConnectionString))
            {
                masterConn.Open();
                using SqlCommand cmd = new SqlCommand(createDbSql, masterConn);
                cmd.ExecuteNonQuery();
            }

            EnsureTables(DatabaseConnectionString);
        }

        protected abstract void EnsureTables(string connectionString);
    }

    public sealed class UnitRepository : StandaloneSqlRepositoryBase
    {
        private const string TableName = "tbl_Units";

        public UnitRepository(
            string serverInstance = @"(localdb)\MSSQLLocalDB",
            string databaseName = "db_OOP1")
            : base(serverInstance, databaseName)
        {
            EnsureDatabaseAndSchema();
        }

        protected override void EnsureTables(string connectionString)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            ExecuteNonQuery(conn, $@"
IF OBJECT_ID(N'dbo.{TableName}', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.{TableName} (
        UnitId INT IDENTITY(1,1) PRIMARY KEY,
        UnitName NVARCHAR(80) NOT NULL,
        Location NVARCHAR(120) NOT NULL,
        MonthlyRent DECIMAL(10,1) NOT NULL,
        UnitType NVARCHAR(40) NOT NULL,
        OwnerName NVARCHAR(80) NOT NULL CONSTRAINT DF_tbl_Units_OwnerName DEFAULT N'',
        Description NVARCHAR(200) NULL,
        IsReserved BIT NOT NULL CONSTRAINT DF_tbl_Units_IsReserved DEFAULT 0,
        DateCreated DATETIME2 NOT NULL CONSTRAINT DF_tbl_Units_DateCreated DEFAULT SYSDATETIME()
    );
END");

            ExecuteNonQuery(conn, $@"
IF COL_LENGTH(N'dbo.{TableName}', N'OwnerName') IS NULL
   AND COL_LENGTH(N'dbo.{TableName}', N'OwnerFirstName') IS NOT NULL
BEGIN
    EXEC sp_rename N'dbo.{TableName}.OwnerFirstName', N'OwnerName', N'COLUMN';
END");

            ExecuteNonQuery(conn, $@"
IF COL_LENGTH(N'dbo.{TableName}', N'OwnerName') IS NULL
BEGIN
    ALTER TABLE dbo.{TableName}
    ADD OwnerName NVARCHAR(80) NOT NULL CONSTRAINT DF_tbl_Units_OwnerName DEFAULT N'';
END");

            ExecuteNonQuery(conn, $@"
IF COL_LENGTH(N'dbo.{TableName}', N'OwnerUsername') IS NOT NULL
BEGIN
    DECLARE @sql NVARCHAR(MAX) = N'';
    SELECT @sql = @sql + N'ALTER TABLE dbo.{TableName} DROP CONSTRAINT [' + dc.name + N'];'
    FROM sys.default_constraints dc
    JOIN sys.columns c
      ON dc.parent_object_id = c.object_id
     AND dc.parent_column_id = c.column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.{TableName}')
      AND c.name = N'OwnerUsername';

    IF LEN(@sql) > 0
        EXEC sp_executesql @sql;

    ALTER TABLE dbo.{TableName} DROP COLUMN OwnerUsername;
END");

            ExecuteNonQuery(conn, $@"
IF COL_LENGTH(N'dbo.{TableName}', N'IsReserved') IS NULL
BEGIN
    ALTER TABLE dbo.{TableName}
    ADD IsReserved BIT NOT NULL CONSTRAINT DF_tbl_Units_IsReserved DEFAULT 0;
END");
        }

        private static void ExecuteNonQuery(SqlConnection conn, string sql)
        {
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        public string? GetActiveUsernameFromLogin()
        {
            string sql = @"
IF OBJECT_ID(N'dbo.tbl_Login', N'U') IS NOT NULL
BEGIN
    SELECT TOP 1 user_name FROM dbo.tbl_Login WHERE is_active = 1 ORDER BY id_login DESC;
END";

            using SqlConnection conn = new SqlConnection(DatabaseConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            object? result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? result.ToString() : null;
        }

        public int InsertUnit(RentalUnitBase unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            EnsureDatabaseAndSchema();

            string insertSql = $@"
INSERT INTO dbo.{TableName} (UnitName, Location, MonthlyRent, UnitType, OwnerName, Description, IsReserved)
OUTPUT INSERTED.UnitId
VALUES (@UnitName, @Location, @MonthlyRent, @UnitType, @OwnerName, @Description, 0);";

            using SqlConnection conn = new SqlConnection(DatabaseConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(insertSql, conn);
            cmd.Parameters.AddWithValue("@UnitName", unit.UnitName);
            cmd.Parameters.AddWithValue("@Location", unit.Location);
            cmd.Parameters.AddWithValue("@MonthlyRent", unit.MonthlyRent);
            cmd.Parameters.AddWithValue("@UnitType", unit.UnitType);
            cmd.Parameters.AddWithValue("@OwnerName", unit.OwnerName);
            cmd.Parameters.AddWithValue("@Description",
                string.IsNullOrWhiteSpace(unit.Description) ? DBNull.Value : unit.Description);

            object? result = cmd.ExecuteScalar();
            int newId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            unit.UnitId = newId;
            return newId;
        }

        public IReadOnlyList<RentalUnitBase> GetAvailableUnits()
        {
            EnsureDatabaseAndSchema();

            List<RentalUnitBase> units = new List<RentalUnitBase>();
            string selectSql = $@"
SELECT UnitId, UnitName, Location, MonthlyRent, UnitType, OwnerName, Description
FROM dbo.{TableName}
WHERE IsReserved = 0
ORDER BY UnitId DESC;";

            using SqlConnection conn = new SqlConnection(DatabaseConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(selectSql, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string name = reader.GetString(1);
                string location = reader.GetString(2);
                decimal rent = reader.GetDecimal(3);
                string unitType = reader.GetString(4);
                string ownerName = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
                string description = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);

                units.Add(RentalUnitFactory.CreateUnit(
                    unitId: id,
                    unitName: name,
                    location: location,
                    monthlyRent: rent,
                    unitType: unitType,
                    ownerName: ownerName,
                    description: description));
            }

            return units;
        }

        public void MarkUnitReserved(int unitId, string unitName, string location)
        {
            EnsureDatabaseAndSchema();

            string sql = unitId > 0
                ? $"UPDATE dbo.{TableName} SET IsReserved = 1 WHERE UnitId = @UnitId;"
                : $"UPDATE dbo.{TableName} SET IsReserved = 1 WHERE UnitId = (SELECT TOP 1 UnitId FROM dbo.{TableName} WHERE IsReserved = 0 AND UnitName = @UnitName AND Location = @Location ORDER BY UnitId DESC);";

            using SqlConnection conn = new SqlConnection(DatabaseConnectionString);
            conn.Open();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            if (unitId > 0)
            {
                cmd.Parameters.AddWithValue("@UnitId", unitId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UnitName", unitName ?? string.Empty);
                cmd.Parameters.AddWithValue("@Location", location ?? string.Empty);
            }
            cmd.ExecuteNonQuery();
        }
    }
}