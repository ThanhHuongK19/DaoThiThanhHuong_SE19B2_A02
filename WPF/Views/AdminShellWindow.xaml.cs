using System.Windows; // Đảm bảo có using này

namespace DaoThiThanhHuongWPF.Views
{
    public partial class AdminShellWindow : Window
    {
        public AdminShellWindow()
        {
            InitializeComponent();
        }

        // --- THÊM PHƯƠNG THỨC NÀY ---
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            // Mở lại cửa sổ Login
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            // Đóng cửa sổ Admin hiện tại
            this.Close();
        }

        private void TabControl_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}