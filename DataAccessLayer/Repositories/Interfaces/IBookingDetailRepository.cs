using DataAccessLayer.Common;
using Models.Entities;

namespace DataAccessLayer.Repositories.Interfaces
{
    public interface IBookingDetailRepository
    {
        IEnumerable<BookingDetail> GetAll();
        BookingDetail? GetById(int id);
        IEnumerable<BookingDetail> GetByDateRange(DateTime start, DateTime end);
        IEnumerable<BookingDetail> GetByCustomerId(int customerId); 
        RepositoryResult<BookingDetail> Add(BookingDetail entity);
        RepositoryResult<BookingDetail> Update(BookingDetail entity);
        RepositoryResult<bool> Delete(int id);
    }
}