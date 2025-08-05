using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebApplication5.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [DisplayName("Product Name")]
        [Required(ErrorMessage = "Product name is required")]
        [MinLength(3, ErrorMessage = "Product name Min Length Is 3")]
        [MaxLength(50, ErrorMessage = "Product name Max Length Is 50")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-\.,]+$",
    ErrorMessage = "Title can only contain letters, numbers, spaces, dashes, commas, and periods.")]

        public string Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required, Range(0.01, 100000)]
        public decimal Price { get; set; }
        public required string ImagePath {  get; set; }
        [Required, Range(0, 999)]
        public int Quantity { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [ValidateNever]
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
    }
}
