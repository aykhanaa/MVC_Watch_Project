using KarmaWatchFinalApp.Models;
using System.ComponentModel.DataAnnotations;

namespace KarmaWatchFinalApp.ViewModels.Product
{
    public class ProductEditVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public List<ProductImage> Images { get; set; }
        public List<IFormFile> Photos { get; set; }

        public bool IsPriceValid()
        {
            return Price > 0;
        }
    }
}
