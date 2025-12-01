using System.ComponentModel.DataAnnotations;

namespace Human.Models.Dtos
{
    public class LoginDto
    {
        [EmailAddress]
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
