using BusinessLayer.Services;
using DataAccessLayer.Repositories.Implementations;
using Models.Entities;
using System.Collections.ObjectModel;
using DaoThiThanhHuongWPF.Helpers;
using DaoThiThanhHuongWPF.ViewModels.Base;
using DataAccessLayer.Data;

namespace DaoThiThanhHuongWPF.ViewModels
{
    public class ReportViewModel : ViewModelBase
    {
        private readonly BookingService _bookingService;
        private readonly DBContext _db;
        public ObservableCollection<BookingDetail> Bookings { get; } = new();

        private DateTime _startDate = DateTime.Today.AddMonths(-1);
        public DateTime StartDate { get => _startDate; set => Set(ref _startDate, value); }

        private DateTime _endDate = DateTime.Today;
        public DateTime EndDate { get => _endDate; set => Set(ref _endDate, value); }

        public RelayCommand LoadReportCommand => new(_ => LoadReport());

        public ReportViewModel(DBContext db)
        {
            _db = db;
            var bookingRepo = new BookingDetailRepository(_db);
            var roomRepo = new RoomRepository();
            _bookingService = new BookingService(bookingRepo, roomRepo);
            LoadReport();
        }

        private void LoadReport()
        {
            Bookings.Clear();
            var results = _bookingService.GetBookingsForReport(StartDate, EndDate);
            foreach (var booking in results)
            {
                Bookings.Add(booking);
            }
        }
    }
}