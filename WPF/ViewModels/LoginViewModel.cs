using System.Windows;
using DaoThiThanhHuongWPF.ViewModels.Base;
using DaoThiThanhHuongWPF.Helpers;
using DaoThiThanhHuongWPF.Views;
using DataAccessLayer.Repositories.Implementations;
using BusinessLayer.Services;
using DataAccessLayer.Data;

namespace DaoThiThanhHuongWPF.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly DBContext _db;
        private string _email = string.Empty;
        public string EmailAddress { get => _email; set => Set(ref _email, value); }

        private string _password = string.Empty;
        public string Password { get => _password; set => Set(ref _password, value); }

        private string _errorMessage = string.Empty;
        public string ErrorMessage { get => _errorMessage; set => Set(ref _errorMessage, value); }

        public event EventHandler? RequestClose;

        public RelayCommand LoginCommand => new RelayCommand(_ => DoLogin());

        private readonly CustomerService _customerService;

        public LoginViewModel()
        {
            var customerRepo = new CustomerRepository(_db);
            _customerService = new CustomerService(customerRepo);
        }

        private void DoLogin()
        {
            ErrorMessage = string.Empty;

            if (EmailAddress.Equals(Config.AdminEmail, StringComparison.OrdinalIgnoreCase)
            && Password == Config.AdminPassword)
            {
                // Admin không cần truyền dữ liệu
                NavigateTo(new AdminShellWindow());
                return;
            }

            var user = _customerService.GetByEmail(EmailAddress);
            if (user != null && user.Password == Password)
            {
                // Truyền Customer đã đăng nhập vào cửa sổ CustomerShellWindow
                NavigateTo(new CustomerShellWindow(user));
                return;
            }

            ErrorMessage = "Invalid email or password";
        }

        private void NavigateTo(Window window)
        {
            window.Show();
            RequestClose?.Invoke(this, EventArgs.Empty);
        }
    }
}