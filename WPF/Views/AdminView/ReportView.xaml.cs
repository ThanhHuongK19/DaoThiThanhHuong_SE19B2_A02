using DataAccessLayer.Data;
using System.Windows.Controls;

namespace DaoThiThanhHuongWPF.Views.AdminView
{
    public partial class ReportView : UserControl
    {

        public ReportView(DBContext db)
        {
            InitializeComponent();
            DataContext = new ViewModels.ReportViewModel(db);
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }
    }
}