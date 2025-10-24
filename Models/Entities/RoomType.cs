using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models.Entities
{
    [Table("RoomType")]
    public class RoomType
    {
        [Key]
        public int RoomTypeID { get; set; }
        [Required]
        [MaxLength(50)]
        public string RoomTypeName { get; set; } = string.Empty; // max 50
        [MaxLength(250)]
        public string TypeDescription { get; set; } = string.Empty; // max 250
        [MaxLength(250)]
        public string TypenNote { get; set; } = string.Empty; // max 250 

        public ICollection<RoomInformation> RoomInformations { get; set; }
    }
}
