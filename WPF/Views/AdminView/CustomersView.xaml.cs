using DaoThiThanhHuongWPF.ViewModels;
using DataAccessLayer.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace DaoThiThanhHuongWPF.Views.AdminView
{

    public partial class CustomersView : UserControl
    {
        public CustomersView()
        {
            InitializeComponent();
            //DataContext = new CustomersViewModel();
            DataContext = App.ServiceProvider.GetRequiredService<CustomersViewModel>();
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, System.Windows.RoutedEventArgs e)
        {

        }
    }
}