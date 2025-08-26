using System.ComponentModel.DataAnnotations;

namespace SecureAuthApp.Models
{
    public class LoginModel
    {
        [Key]
        public string username { get; set; }

        [Required]
        public string password { get; set; }
    }
}
