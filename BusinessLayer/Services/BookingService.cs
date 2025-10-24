using DataAccessLayer.Common;
using DataAccessLayer.Repositories.Interfaces;
using Models.Entities;

namespace BusinessLayer.Services
{
    public class BookingService
    {
        private readonly IBookingDetailRepository _repo;
        private readonly IRoomRepository _roomRepo;

        public BookingService(IBookingDetailRepository repo, IRoomRepository roomRepo)
        {
            _repo = repo; _roomRepo = roomRepo;
        }

        // --- PHƯƠNG THỨC MỚI ---
        public IEnumerable<BookingDetail> GetByCustomerId(int customerId)
        {
            return _repo.GetByCustomerId(customerId).OrderByDescending(b => b.StartDate);
        }

        // --- PHƯƠNG THỨC MỚI ---
        public IEnumerable<BookingDetail> GetBookingsForReport(DateTime start, DateTime end)
        {
            return _repo.GetByDateRange(start, end).OrderByDescending(b => b.BookingReservation.TotalPrice);
        }

        public RepositoryResult<BookingDetail> Create(BookingDetail b)
        {
            var e = Validate(b);
            if (e != null) return RepositoryResult<BookingDetail>.Fail(e);

            var room = _roomRepo.GetById(b.RoomID);
            if (room == null) return RepositoryResult<BookingDetail>.Fail("Room not found");
            var nights = (b.EndDate.Value.Date - b.StartDate.Value.Date).Days;
            if (nights <= 0) return RepositoryResult<BookingDetail>.Fail("EndDate must be after StartDate");

            b.BookingReservation.TotalPrice = room.RoomPricePerDay * nights;
            return _repo.Add(b);
        }

        public RepositoryResult<BookingDetail> Update(BookingDetail b)
        {
            var e = Validate(b);
            if (e != null) return RepositoryResult<BookingDetail>.Fail(e);

            var room = _roomRepo.GetById(b.RoomID);
            if (room == null) return RepositoryResult<BookingDetail>.Fail("Room not found");
            var nights = (b.EndDate.Value.Date - b.StartDate.Value.Date).Days;
            if (nights <= 0) return RepositoryResult<BookingDetail>.Fail("EndDate must be after StartDate");
            b.BookingReservation.TotalPrice = room.RoomPricePerDay * nights;

            return _repo.Update(b);
        }

        private string? Validate(BookingDetail b)
        {
            if (b.BookingReservation.CustomerID <= 0) return "CustomerID invalid";
            if (b.RoomID <= 0) return "RoomID invalid";
            if (b.StartDate.Value.Date > b.EndDate.Value.Date) return "StartDate must be before EndDate";
            return null;
        }
    }
}