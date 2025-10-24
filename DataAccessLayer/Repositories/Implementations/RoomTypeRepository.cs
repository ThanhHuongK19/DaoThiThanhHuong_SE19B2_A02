using DataAccessLayer.Common;
using DataAccessLayer.Data;
using DataAccessLayer.Repositories.Interfaces;
using Models.Entities;

namespace DataAccessLayer.Repositories.Implementations
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        private readonly DBContext _db;
        public RoomTypeRepository(DBContext db)
        {
            _db = db;
        }

        public IEnumerable<RoomType> GetAll() => _db.RoomType;


        public RoomType? GetById(int id) => _db.RoomType.FirstOrDefault(r => r.RoomTypeID == id);


        public RepositoryResult<RoomType> Add(RoomType entity)
        {
            try
            {
                _db.RoomType.Add(entity);
                _db.SaveChanges();
                return RepositoryResult<RoomType>.Ok(entity);
            }
            catch (Exception ex)
            {
                return RepositoryResult<RoomType>.Fail($"Error adding RoomType: {ex.Message}");
            }
        }

        public RepositoryResult<RoomType> Update(RoomType entity)
        {
            var existing = GetById(entity.RoomTypeID);
            if (existing == null) return RepositoryResult<RoomType>.Fail("RoomType not found");
            existing.RoomTypeName = entity.RoomTypeName;
            existing.TypeDescription = entity.TypeDescription;
            existing.TypenNote = entity.TypenNote;
            return RepositoryResult<RoomType>.Ok(existing);
        }


        public RepositoryResult<bool> Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return RepositoryResult<bool>.Fail("RoomType not found");
            _db.RoomType.Remove(existing);
            return RepositoryResult<bool>.Ok(true);
        }
    }
}
