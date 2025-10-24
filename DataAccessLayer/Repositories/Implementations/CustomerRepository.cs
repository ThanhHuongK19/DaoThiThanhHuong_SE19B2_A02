using DataAccessLayer.Common;
using DataAccessLayer.Data;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccessLayer.Repositories.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly DBContext _db;
        public CustomerRepository(DBContext db)
        {
            _db = db;
        }

        public IEnumerable<Customer> GetAll()
        {
            //if (_db == null)
            //    throw new InvalidOperationException("DBContext is not initialized in CustomerRepository.");

            //return _db.Customer.ToList();
            return _db.Customer;
        }

        public Customer? GetById(int id) => _db.Customer.FirstOrDefault(c => c.CustomerID == id);


        public Customer? GetByEmail(string email) => _db.Customer.FirstOrDefault(c => c.EmailAddress == email);


        public RepositoryResult<Customer> Add(Customer entity)
        {
            try
            {
                _db.Customer.Add(entity);
                _db.SaveChanges();
                return RepositoryResult<Customer>.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                // Xử lý lỗi DB
                return RepositoryResult<Customer>.Fail($"Lỗi khi thêm Customer: {ex.Message}");
            }
        }


        public RepositoryResult<Customer> Update(Customer entity)
        {
            var existing = GetById(entity.CustomerID);
            if (existing == null) return RepositoryResult<Customer>.Fail("Customer not found");


            existing.CustomerFullName = entity.CustomerFullName;
            existing.Telephone = entity.Telephone;
            existing.EmailAddress = entity.EmailAddress;
            existing.CustomerBirthday = entity.CustomerBirthday;
            existing.CustomerStatus = entity.CustomerStatus;
            existing.Password = entity.Password;


            return RepositoryResult<Customer>.Ok(existing);
        }


        public RepositoryResult<bool> Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return RepositoryResult<bool>.Fail("Customer not found");
            _db.Customer.Remove(existing);
            return RepositoryResult<bool>.Ok(true);
        }
    }
}
