using BusinessLayer.Services;
using DaoThiThanhHuongWPF.ViewModels.Base;
using DataAccessLayer.Data;
using DataAccessLayer.Repositories.Implementations;
using Models.Entities;
using System.Collections.ObjectModel;

namespace DaoThiThanhHuongWPF.ViewModels
{
    public class BookingHistoryViewModel : ViewModelBase
    {
        private readonly BookingService _bookingService;
        private readonly int _customerId;
        private readonly DBContext _db;

        public ObservableCollection<BookingDetail> Bookings { get; } = new();

        public BookingHistoryViewModel(int customerId)
        {
            _customerId = customerId;
            var bookingRepo = new BookingDetailRepository(_db);
            var roomRepo = new RoomRepository();

            _bookingService = new BookingService(bookingRepo, roomRepo);

            LoadBookings();
        }

        private void LoadBookings()
        {
            Bookings.Clear();
            var results = _bookingService.GetByCustomerId(_customerId);
            foreach (var booking in results)
            {
                Bookings.Add(booking);
            }
        }
    }
}
