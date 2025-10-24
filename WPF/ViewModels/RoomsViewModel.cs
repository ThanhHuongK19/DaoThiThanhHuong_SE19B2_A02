using BusinessLayer.Services;
using DataAccessLayer.Repositories.Implementations;
using Models.Entities;
using System.Collections.ObjectModel;
using System.Windows;
using DaoThiThanhHuongWPF.Helpers;
using DaoThiThanhHuongWPF.ViewModels.Base;
using DataAccessLayer.Data;

namespace DaoThiThanhHuongWPF.ViewModels
{
    public class RoomsViewModel : ViewModelBase
    {
        private readonly RoomService _service;
        //private readonly RoomTypeRepository _roomTypeRepo; // Dùng tạm repo
        private readonly DBContext _db;

        public ObservableCollection<RoomInformation> Rooms { get; } = new();
        private RoomInformation? _selectedRoom;
        public RoomInformation? SelectedRoom { get => _selectedRoom; set => Set(ref _selectedRoom, value); }

        private string _keyword = string.Empty;
        public string Keyword { get => _keyword; set { Set(ref _keyword, value); Search(); } }

        public RelayCommand SearchCommand => new(_ => Search());
        public RelayCommand AddCommand => new(_ => Add());
        public RelayCommand EditCommand => new(_ => Edit(), _ => SelectedRoom != null);
        public RelayCommand DeleteCommand => new(_ => Delete(), _ => SelectedRoom != null);

        public RoomsViewModel()
        {
            var repo = new RoomRepository();
            var roomTypeRepo = new RoomTypeRepository(_db);
            var bookingRepo = new BookingDetailRepository(_db); 
            _service = new RoomService(repo, roomTypeRepo, bookingRepo); 
            
            Load();
        }

        private void Load()
        {
            Rooms.Clear();
            foreach (var r in _service.GetAllRooms()) Rooms.Add(r);
        }

        private void Search()
        {
            Rooms.Clear();
            foreach (var r in _service.Search(Keyword)) Rooms.Add(r);
        }

        private void Add()
        {
            var allTypes = _service.GetAllRoomTypes();
            var vm = new EditRoomViewModel(allTypes);
            var dlg = new Views.Dialogs.EditRoomWindow
            {
                DataContext = vm,
                RoomService = _service,
                IsEditMode = false
            };
            if (dlg.ShowDialog() == true)
            {
                Load();
            }
        }

        private void Edit()
        {
            if (SelectedRoom == null) return;
            var allTypes = _service.GetAllRoomTypes();
            var vm = new EditRoomViewModel(SelectedRoom, allTypes);
            var dlg = new Views.Dialogs.EditRoomWindow
            {
                DataContext = vm,
                RoomService = _service,
                IsEditMode = true
            };
            if (dlg.ShowDialog() == true)
            {
                Load();
            }
        }

        private void Delete()
        {
            if (SelectedRoom == null) return;
            if (MessageBox.Show($"Delete {SelectedRoom.RoomNumber}?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var res = _service.Delete(SelectedRoom.RoomID);
                if (!res.Success) MessageBox.Show(res.Error);
                Load();
            }
        }
    }
}