using DataAccessLayer.Common;
using DataAccessLayer.Data;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccessLayer.Repositories.Implementations
{
    public class RoomRepository : IRoomRepository
    {
        private readonly DBContext _db;

        public IEnumerable<RoomInformation> GetAll()
        {
            return _db.RoomInformation;
        }

        public RoomInformation? GetById(int id) => _db.RoomInformation.FirstOrDefault(r => r.RoomID == id);

        public RoomInformation? GetByRoomNumber(string roomNumber)
        {
            return _db.RoomInformation.FirstOrDefault(r => r.RoomNumber.Equals(roomNumber, StringComparison.OrdinalIgnoreCase));
        }

        public RepositoryResult<RoomInformation> Add(RoomInformation entity)
        {
            try
            {
                _db.RoomInformation.Add(entity);
                _db.SaveChanges();
                return RepositoryResult<RoomInformation>.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                // Xử lý lỗi DB
                return RepositoryResult<RoomInformation>.Fail($"Lỗi khi thêm RoomInformation: {ex.Message}");
            }
        }

        public RepositoryResult<RoomInformation> Update(RoomInformation entity)
        {
            var existing = GetById(entity.RoomID);
            if (existing == null) return RepositoryResult<RoomInformation>.Fail("Room not found");

            existing.RoomNumber = entity.RoomNumber;
            existing.RoomDetailDescription = entity.RoomDetailDescription;
            existing.RoomMaxCapacity = entity.RoomMaxCapacity;
            existing.RoomStatus = entity.RoomStatus;
            existing.RoomPricePerDay = entity.RoomPricePerDay;
            existing.RoomTypeID = entity.RoomTypeID;

            return RepositoryResult<RoomInformation>.Ok(existing);
        }

        public RepositoryResult<bool> Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return RepositoryResult<bool>.Fail("Room not found");
            _db.RoomInformation.Remove(existing);
            return RepositoryResult<bool>.Ok(true);
        }
    }
}