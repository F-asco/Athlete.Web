using System.ComponentModel.DataAnnotations;

namespace Athlete.Web.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public int CartId { get; set; }
        public Cart Cart { get; set; }

        [Required]
        public int EquipmentId { get; set; }
        public Equipment Equipment { get; set; }

        [Range(1, 99)]
        public int Quantity { get; set; } = 1;
    }
}
