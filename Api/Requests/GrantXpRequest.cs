using Core.ServiceData;
using System.ComponentModel.DataAnnotations;

namespace Api.Requests
{
    public class GrantXpRequest
    {
        [Range(1, 10000, ErrorMessage = "Опыт < 0 или больше 10000")]
        public double Amount { get; set; }

        [Required(ErrorMessage = "Пустой или недопустимый источник")]
        [StringLength(50, MinimumLength =2, ErrorMessage = "Пустой или недопустимый источник")]
        [RegularExpression(@"^[A-Z0-9a-zА-Яа-яёЁ_]+$", ErrorMessage = "Пустой или недопустимый источник")]
        public string Source { get; set; }
    }
}
