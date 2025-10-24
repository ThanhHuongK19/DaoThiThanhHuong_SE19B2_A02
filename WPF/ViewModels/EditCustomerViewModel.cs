using Models.Entities;
using System.ComponentModel;
using DaoThiThanhHuongWPF.ViewModels.Base;
using Models.Enums;

namespace DaoThiThanhHuongWPF.ViewModels
{
    public class EditCustomerViewModel : ViewModelBase
    {
        public Customer Entity { get; set; }

        // Constructor này dùng cho chứcn năng "Add"
        public EditCustomerViewModel()
        {
            Entity = new Customer
            {
                CustomerBirthday = DateTime.Now.AddYears(-20), // Giá trị mặc định
                CustomerStatus = EntityStatus.Active // 1 = Active
            };
        }

        // Constructor này dùng cho chức năng "Edit" 
        public EditCustomerViewModel(Customer customer)
        {
            // tạo một bản sao
            // để nếu người dùng nhấn "Cancel",
            // dữ liệu gốc trong danh sách không bị thay đổi.
            Entity = new Customer
            {
                CustomerID = customer.CustomerID,
                CustomerFullName = customer.CustomerFullName,
                Telephone = customer.Telephone,
                EmailAddress = customer.EmailAddress,
                CustomerBirthday = customer.CustomerBirthday,
                CustomerStatus = customer.CustomerStatus,
                Password = customer.Password // Giữ lại mật khẩu cũ
            };
        }
    }
}