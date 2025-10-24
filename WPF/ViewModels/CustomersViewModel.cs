using BusinessLayer.Services;
using Models.Entities;
using System.Collections.ObjectModel;
using System.Windows;
using DaoThiThanhHuongWPF.Helpers;
using DaoThiThanhHuongWPF.ViewModels.Base;

namespace DaoThiThanhHuongWPF.ViewModels
{
    public class CustomersViewModel : ViewModelBase
    {
        private readonly CustomerService _service;

        public ObservableCollection<Customer> Customers { get; } = new();

        private Customer? _selectedCustomer;
        public Customer? SelectedCustomer
        {
            get => _selectedCustomer;
            set => Set(ref _selectedCustomer, value);
        }

        private string _keyword = string.Empty;
        public string Keyword
        {
            get => _keyword;
            set { Set(ref _keyword, value); Search(); }
        }

        public RelayCommand SearchCommand => new(_ => Search());
        public RelayCommand AddCommand => new(_ => Add());
        public RelayCommand EditCommand => new(_ => Edit(), _ => SelectedCustomer != null);
        public RelayCommand DeleteCommand => new(_ => Delete(), _ => SelectedCustomer != null);

        // ✅ Constructor được inject từ DI
        public CustomersViewModel(CustomerService service)
        {
            _service = service;
            Load();
        }

        private void Load()
        {
            Customers.Clear();
            foreach (var c in _service.GetAll())
                Customers.Add(c);
        }

        private void Search()
        {
            Customers.Clear();
            var results = _service.Search(Keyword);
            foreach (var c in results)
                Customers.Add(c);
        }

        private void Add()
        {
            var vm = new EditCustomerViewModel();
            var dlg = new Views.Dialogs.EditCustomerWindow
            {
                DataContext = vm,
                CustomerService = _service,
                IsEditMode = false
            };

            if (dlg.ShowDialog() == true)
            {
                Load();
            }
        }

        private void Edit()
        {
            if (SelectedCustomer == null) return;

            var vm = new EditCustomerViewModel(SelectedCustomer);
            var dlg = new Views.Dialogs.EditCustomerWindow
            {
                DataContext = vm,
                CustomerService = _service,
                IsEditMode = true
            };

            if (dlg.ShowDialog() == true)
            {
                Load();
            }
        }

        private void Delete()
        {
            if (SelectedCustomer == null) return;

            if (MessageBox.Show($"Delete {SelectedCustomer.CustomerFullName}?",
                                "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var res = _service.Delete(SelectedCustomer.CustomerID);
                if (!res.Success)
                {
                    MessageBox.Show(res.Error);
                }
                Load();
            }
        }
    }
}