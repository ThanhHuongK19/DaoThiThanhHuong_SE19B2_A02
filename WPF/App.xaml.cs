using DataAccessLayer.Data;
using DataAccessLayer.Repositories.Implementations;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DaoThiThanhHuongWPF.ViewModels;
using System.Windows;
using DataAccessLayer.Repositories;
using BusinessLayer.Services;

namespace DaoThiThanhHuongWPF
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            // 1️⃣ Đăng ký DBContext
            services.AddDbContext<DBContext>(options =>
                options.UseSqlServer("Server=localhost;Database=FUMiniHotelManagement;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"));

            // 2️⃣ Đăng ký Repository
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IBookingDetailRepository, BookingDetailRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IBookingReservationRepository, BookingReservationRepository>();
            services.AddScoped<IRoomTypeRepository, RoomTypeRepository>();

            // 3️⃣ Đăng ký Service / ViewModel
            services.AddScoped<CustomersViewModel>();
            services.AddScoped<ReportViewModel>();
            services.AddScoped<BookingHistoryViewModel>();
            services.AddScoped<CustomerBookingViewModel>();
            services.AddScoped<EditCustomerViewModel>();
            services.AddScoped<EditRoomViewModel>();
            services.AddScoped<LoginViewModel>();
            services.AddScoped<ProfileViewModel>();
            services.AddScoped<ReportViewModel>();
            services.AddScoped<RoomsViewModel>();

            // 4 Dang ky service
            services.AddScoped<BookingService>();
            services.AddScoped<CustomerService>();
            services.AddScoped<RoomService>();
            services.AddScoped<RoomTypeService>();

            ServiceProvider = services.BuildServiceProvider();

            // 4️⃣ Mở cửa sổ chính hoặc View có ViewModel dùng DI
            var mainWindow = new Views.LoginWindow // hoặc MainWindow
            {
                DataContext = ServiceProvider.GetRequiredService<LoginViewModel>()
            };
            mainWindow.Show();
        }
    }
}
