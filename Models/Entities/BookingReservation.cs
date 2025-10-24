using Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Models.Entities
{
    [Table("BookingReservation")]
    public class BookingReservation
    {
        [Key]
        public int BookingReservationID { get; set; }
        public DateTime? BookingDate { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalPrice { get; set; }
        [NotNull]
        [ForeignKey("Customer")]
        public int CustomerID { get; set; }
        public BookingStatus BookingStatus { get; set; } = BookingStatus.Pending;
        public ICollection<BookingDetail>? BookingDetails { get; set; }
        public Customer? Customer { get; set; }
    }
}
