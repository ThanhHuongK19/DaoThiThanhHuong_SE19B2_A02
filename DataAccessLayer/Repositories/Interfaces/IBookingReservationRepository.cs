using DataAccessLayer.Common;
using Models.Entities;

namespace DataAccessLayer.Repositories.Interfaces
{
    public interface IBookingReservationRepository
    {
        IEnumerable<BookingReservation> GetAll();
        BookingReservation? GetById(int id);
        IEnumerable<BookingReservation> GetByCustomerId(int customerId);
        RepositoryResult<BookingReservation> Add(BookingReservation entity);
        RepositoryResult<BookingReservation> Update(BookingReservation entity);
        RepositoryResult<bool> Delete(int id);
    }
}
