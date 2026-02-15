using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "الاسم الأول مطلوب")]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "الاسم الأخير مطلوب")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد غير صحيحة")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون 6 أحرف على الأقل")]
        public required string Password { get; set; }

        
    }
}