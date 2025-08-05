using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace WebApplication5.Models
{
    public class Category
    {
        [Key]
        [DisplayName("Category Id")]
        public int CategoryId { get; set; }
        [StringLength(250)]
        public string? Description { get; set; }
        [Required, StringLength(100)]
        //[Index(IsUnique = true)]
        public string CategoryName { get; set; }
        public virtual ICollection<Product> Products { get; set; }=new HashSet<Product>();
    }
}
