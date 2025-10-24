using Models.Entities;
using DaoThiThanhHuongWPF.ViewModels.Base;
using Models.Enums;

namespace DaoThiThanhHuongWPF.ViewModels
{
    public class EditRoomViewModel : ViewModelBase
    {
        public RoomInformation Entity { get; set; }

        // Danh sách các loại phòng để hiển thị trên ComboBox
        public IEnumerable<RoomType> RoomTypes { get; }

        // Constructor cho "Add"
        public EditRoomViewModel(IEnumerable<RoomType> roomTypes)
        {
            RoomTypes = roomTypes;
            Entity = new RoomInformation
            {
                RoomStatus = EntityStatus.Active
            };
        }

        // Constructor cho "Edit"
        public EditRoomViewModel(RoomInformation room, IEnumerable<RoomType> roomTypes)
        {
            RoomTypes = roomTypes;
            // Tạo bản sao
            Entity = new RoomInformation
            {
                RoomID = room.RoomID,
                RoomNumber = room.RoomNumber,
                RoomDetailDescription = room.RoomDetailDescription,
                RoomMaxCapacity = room.RoomMaxCapacity,
                RoomPricePerDay = room.RoomPricePerDay,
                RoomStatus = room.RoomStatus,
                RoomTypeID = room.RoomTypeID
            };
        }
    }
}