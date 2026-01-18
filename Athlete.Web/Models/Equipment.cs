using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Athlete.Web.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa jest wymagana")]
        [StringLength(100, ErrorMessage = "Nazwa może mieć maksymalnie 100 znaków")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Kategoria jest wymagana")]
        [StringLength(50, ErrorMessage = "Kategoria może mieć maksymalnie 50 znaków")]
        public string Category { get; set; }

        [Precision(10, 2)]
        [Range(1, 500, ErrorMessage = "Cena musi być między 1 a 500 zł")]
        public decimal Price { get; set; }
    }
}
