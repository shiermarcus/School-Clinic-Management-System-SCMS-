using MySqlConnector;

namespace SCMS_WinForms.Data;

/// <summary>
/// Manages the MySQL database connection via XAMPP (localhost).
/// Schema and seed data are managed externally via phpMyAdmin / scms_mysql.sql.
/// </summary>
public class ClinicDatabase
{
    private readonly string _connectionString;

    public ClinicDatabase()
    {
        // XAMPP MySQL default � change Password= if your XAMPP MySQL has one set
        _connectionString = "Server=localhost;Port=3306;Database=scms_clinic;User ID=root;Password=;CharSet=utf8mb4;";
    }

    public MySqlConnection CreateConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}
