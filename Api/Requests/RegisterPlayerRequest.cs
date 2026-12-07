using System.ComponentModel.DataAnnotations;

namespace Api.Requests
{
    public class RegisterPlayerRequest
    {
        [Required]
        public string Nickname { get; set; }
    }
}
