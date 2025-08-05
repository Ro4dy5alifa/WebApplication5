using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required, StringLength(20)]
        public string FirstName { get; set; }
        [Required, StringLength(20)]
        public string LastName { get; set; }
     

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please Enter A Valid Email")]
        public string Email { get; set; }
        [Required, DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }
    }
}
