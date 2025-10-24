using Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Models.Entities
{
    [Table("RoomInformation")]
    public class RoomInformation
    {
        [Key]
        public int RoomID { get; set; }
        [Required]
        [MaxLength(50)]
        public string RoomNumber { get; set; } = string.Empty; // max 50
        [MaxLength(220)]
        public string RoomDetailDescription { get; set; } = string.Empty; // max 220
        public int RoomMaxCapacity { get; set; }
        [ForeignKey("RoomType")]
        [NotNull]
        public int RoomTypeID { get; set; }
        [Required]
        public EntityStatus RoomStatus { get; set; } = EntityStatus.Active;
        public decimal RoomPricePerDay { get; set; }
        public RoomType? RoomType { get; set; }
        public ICollection<BookingDetail> BookingDetails { get; set; }
    }
}
