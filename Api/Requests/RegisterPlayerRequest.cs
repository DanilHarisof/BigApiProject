using System.ComponentModel.DataAnnotations;

namespace Api.Requests
{
    public class RegisterPlayerRequest : IValidatableObject
    {
        [Required(ErrorMessage = "Пустой ник")]
        [StringLength(30, MinimumLength =3, ErrorMessage = "ник короче 3 или длиннее 30 символов")]
        public string Nickname { get; set; }

        [Required(ErrorMessage = "Пустое или не email-формат поле")]
        [EmailAddress(ErrorMessage = "Пустое или не email-формат поле")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль короче 8 символов или без цифры/буквы")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль короче 8 символов или без цифры/буквы")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,}$", ErrorMessage = "Пароль короче 8 символов или без цифры/буквы")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Не введено подтверждение пароля")]
        public string ConfirmPassword { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (Password != ConfirmPassword || string.IsNullOrEmpty(ConfirmPassword))
            {
                yield return new ValidationResult("Пароли не совпадают", new[] { nameof(ConfirmPassword) });
            }
        }

    }
}
