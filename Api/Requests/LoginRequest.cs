using System.ComponentModel.DataAnnotations;

namespace Api.Requests
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Пустые учётные данные")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пустые учётные данные")]
        public string Password { get; set; }
    }
}
