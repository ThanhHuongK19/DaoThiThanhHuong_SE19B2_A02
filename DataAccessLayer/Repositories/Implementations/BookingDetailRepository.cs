using DataAccessLayer.Common;
using DataAccessLayer.Data;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccessLayer.Repositories.Implementations
{
    public class BookingDetailRepository : IBookingDetailRepository
    {
        private readonly DBContext _db;
        public BookingDetailRepository(DBContext dbContext)
        {
            _db = dbContext;
        }

        public IEnumerable<BookingDetail> GetAll()
        {
            return _db.BookingDetail.AsNoTracking().ToList();
        }

        public BookingDetail? GetById(int id)
        {
            return _db.BookingDetail.Find(id);
        }

        public IEnumerable<BookingDetail> GetByDateRange(DateTime start, DateTime end)
        {
            var bookingDetails = _db.BookingDetail
                                .Include(b => b.BookingReservation)
                                .AsNoTracking();

            var query =
                from bd in bookingDetails
                where bd.BookingReservation != null
                   && bd.BookingReservation.BookingDate >= start
                   && bd.BookingReservation.BookingDate <= end
                select bd;

            return query.ToList();
        }

        public IEnumerable<BookingDetail> GetByCustomerId(int customerId)
        {
            return _db.BookingDetail
                .Include(bd => bd.BookingReservation)
                .AsNoTracking()
                .Where(bd =>
                       bd.BookingReservation != null &&
                       bd.BookingReservation.CustomerID == customerId)
        .ToList();
        }

        // -------------------------------------------------------------------
        // CUD OPERATIONS (Tạo, Cập nhật, Xóa)
        // -------------------------------------------------------------------

        public RepositoryResult<BookingDetail> Add(BookingDetail entity)
        {
            try
            {
                _db.BookingDetail.Add(entity);
                _db.SaveChanges();
                // Trả về đối tượng đã được cập nhật (có thể có Id tự tăng).
                return RepositoryResult<BookingDetail>.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                // Xử lý lỗi liên quan đến DB (ví dụ: ràng buộc khóa ngoại, lỗi dữ liệu).
                return RepositoryResult<BookingDetail>.Fail($"Lỗi khi thêm BookingDetail: {ex.Message}");
            }
        }

        public RepositoryResult<BookingDetail> Update(BookingDetail entity)
        {
            try
            {
                var existingEntity = _db.BookingDetail.Find(entity.BookingReservationID, entity.RoomID);

                if (existingEntity == null)
                {
                    return RepositoryResult<BookingDetail>.Fail($"Không tìm thấy BookingDetail với Id {entity.BookingReservationID} để cập nhật.");
                }

                // Attach và đánh dấu là Modified
                _db.Entry(existingEntity).CurrentValues.SetValues(entity);

                // Hoặc:
                // _context.BookingDetails.Update(entity); 

                _db.SaveChanges();
                return RepositoryResult<BookingDetail>.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return RepositoryResult<BookingDetail>.Fail($"Lỗi khi cập nhật BookingDetail: {ex.Message}");
            }
        }

        public RepositoryResult<bool> Delete(int id)
        {
            try
            {
                var entityToDelete = _db.BookingDetail.Find(id);

                if (entityToDelete == null)
                {
                    return RepositoryResult<bool>.Fail($"Không tìm thấy BookingDetail với Id {id} để xóa.");
                }

                _db.BookingDetail.Remove(entityToDelete);
                _db.SaveChanges();
                return RepositoryResult<bool>.Ok(true);
            }
            catch (DbUpdateException ex)
            {
                // Xử lý lỗi ràng buộc khóa ngoại
                return RepositoryResult<bool>.Fail($"Lỗi khi xóa BookingDetail: {ex.Message}");
            }
        }
    }
}