using Microsoft.Data.SqlClient;
using System;

namespace DaoThiThanhHuongWPF.Helpers
{
    public static class DatabaseHelper
    {
        public static bool CheckSqlConnection(string connectionString)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                connection.Open();
                return connection.State == System.Data.ConnectionState.Open;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ SQL connection failed: {ex.Message}");
                return false;
            }
        }
    }
}
