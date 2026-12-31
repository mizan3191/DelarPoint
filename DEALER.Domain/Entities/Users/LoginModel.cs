using System.ComponentModel.DataAnnotations;

namespace DEALER.Domain
{
    public class LoginModel
    {
        [Required(ErrorMessage = "ইউজার নাম দিন")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "পাসওয়ার্ড দিন")]
        public string Password { get; set; }
    }
}
