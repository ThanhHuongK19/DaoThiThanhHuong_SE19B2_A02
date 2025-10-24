using Microsoft.Extensions.Configuration;

namespace DataAccessLayer.Data
{
    public static class DBConfig
    {
        private static readonly IConfigurationRoot configuration;

        static DBConfig()
        {
            // Load cấu hình từ appsettings.json (nếu có)
            var builder = new ConfigurationBuilder()
                //.SetBasePath(Directory.GetCurrentDirectory())
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                //.AddEnvironmentVariables();
            configuration = builder.Build();
        }

        public static string GetConnectionString()
        {
            // Nếu có trong file cấu hình thì lấy ra
            var conn = configuration.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrEmpty(conn))
                return conn;

            var connect = Environment.GetEnvironmentVariable("FUMiniHotelManagement");
            if (!string.IsNullOrEmpty(connect))
                return connect;


            // Nếu không có, trả về mặc định (sửa server name cho đúng của bạn)
            return "Server=localhost;Database=FUMiniHotelManagement;Trusted_Connection=True;TrustServerCertificate=True;";

        }
    }
}
