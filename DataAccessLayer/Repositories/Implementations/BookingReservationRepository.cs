using DataAccessLayer.Common;
using DataAccessLayer.Data;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models.Entities;

namespace DataAccessLayer.Repositories
{
    public class BookingReservationRepository : IBookingReservationRepository
    {
        private readonly DBContext _context;

        public BookingReservationRepository(DBContext context)
        {
            _context = context;
        }

        // -------------------------------------------------------------------
        // READ OPERATIONS (Truy vấn)
        // -------------------------------------------------------------------

        public IEnumerable<BookingReservation> GetAll()
        {
            // Trả về tất cả các BookingReservation. Bao gồm BookingDetails.
            return _context.BookingReservation
                           .Include(br => br.BookingDetails) // Giả định Navigation Property đã được thêm
                           .AsNoTracking()
                           .ToList();
        }

        public BookingReservation? GetById(int id) =>
            // Tìm BookingReservation theo ID.
            _context.BookingReservation
                           .Include(br => br.BookingDetails)
                           .FirstOrDefault(br => br.BookingReservationID == id);

        public IEnumerable<BookingReservation> GetByDateRange(DateTime start, DateTime end)
        {
            // Tìm BookingReservation mà có bất kỳ BookingDetail nào nằm trong khoảng ngày.
            // Điều kiện lọc: kiểm tra BookingDetails liên quan
            return _context.BookingReservation
                           .Include(br => br.BookingDetails)
                           .Where(br => br.BookingDetails.Any(bd =>
                                bd.StartDate!.Value.Date >= start.Date &&
                                bd.EndDate!.Value.Date <= end.Date))
                           .AsNoTracking()
                           .ToList();
        }

        public IEnumerable<BookingReservation> GetByCustomerId(int customerId)
        {
            // Lọc trực tiếp BookingReservation theo CustomerID.
            return _context.BookingReservation
                           .Where(br => br.CustomerID == customerId)
                           .Include(br => br.BookingDetails)
                           .AsNoTracking()
                           .ToList();
        }

        // -------------------------------------------------------------------
        // CUD OPERATIONS (Tạo, Cập nhật, Xóa)
        // -------------------------------------------------------------------

        public RepositoryResult<BookingReservation> Add(BookingReservation entity)
        {
            try
            {
                _context.BookingReservation.Add(entity);
                _context.SaveChanges();
                return RepositoryResult<BookingReservation>.Ok(entity);
            }
            catch (DbUpdateException ex)
            {
                return RepositoryResult<BookingReservation>.Fail($"Lỗi khi thêm BookingReservation: {ex.Message}");
            }
        }

        public RepositoryResult<BookingReservation> Update(BookingReservation entity)
        {
            try
            {
                var existing = GetById(entity.BookingReservationID);

                if (existing == null)
                {
                    return RepositoryResult<BookingReservation>.Fail($"BookingReservation với Id {entity.BookingReservationID} không tìm thấy.");
                }

                // Cập nhật các trường tương tự như Repository cũ
                existing.CustomerID = entity.CustomerID;
                existing.BookingDate = entity.BookingDate;
                existing.TotalPrice = entity.TotalPrice;
                existing.BookingStatus = entity.BookingStatus;

                // Lưu ý: Việc cập nhật BookingDetails phải được xử lý riêng

                _context.SaveChanges();
                return RepositoryResult<BookingReservation>.Ok(existing);
            }
            catch (DbUpdateException ex)
            {
                return RepositoryResult<BookingReservation>.Fail($"Lỗi khi cập nhật BookingReservation: {ex.Message}");
            }
        }

        public RepositoryResult<bool> Delete(int id)
        {
            try
            {
                var entityToDelete = _context.BookingReservation.Find(id);

                if (entityToDelete == null)
                {
                    return RepositoryResult<bool>.Fail($"BookingReservation với Id {id} không tìm thấy.");
                }

                _context.BookingReservation.Remove(entityToDelete);
                _context.SaveChanges();
                return RepositoryResult<bool>.Ok(true);
            }
            catch (DbUpdateException ex)
            {
                // Xử lý lỗi ràng buộc khóa ngoại nếu BookingDetails vẫn còn
                return RepositoryResult<bool>.Fail($"Lỗi khi xóa BookingReservation: {ex.Message}");
            }
        }
    }
}