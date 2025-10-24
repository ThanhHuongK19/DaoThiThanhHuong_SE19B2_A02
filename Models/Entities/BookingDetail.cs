using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Models.Entities
{
    [Table("BookingDetail")]
    public class BookingDetail
    {
        [ForeignKey("BookingReservation")]
        [NotNull]
        public int BookingReservationID { get; set; }
        [ForeignKey("RoomInformation")]
        [NotNull]
        public int RoomID { get; set; }
        [NotNull]
        public DateTime? StartDate { get; set; }
        [NotNull]
        public DateTime? EndDate { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ActualPrice { get; set; }

        public BookingReservation? BookingReservation { get; set; }

        // (nếu bạn có entity Room)
        public RoomInformation? RoomInformation { get; set; }
    }
}

