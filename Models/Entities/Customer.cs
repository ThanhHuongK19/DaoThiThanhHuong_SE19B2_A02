using Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models.Entities
{
    [Table("Customer")]
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }
        [MaxLength(50)]
        public string CustomerFullName { get; set; } = string.Empty;
        [MaxLength(12)]
        public string Telephone { get; set; } = string.Empty; // max 12
        [Required]
        [MaxLength(50)]
        public string EmailAddress { get; set; } = string.Empty; // max 50
        public DateTime CustomerBirthday { get; set; }
        public EntityStatus CustomerStatus { get; set; } = EntityStatus.Active;
        [MaxLength(50)]
        public string Password { get; set; } = string.Empty; // max 50
        public ICollection<BookingReservation> BookingReservations { get; set; }
    }
}
