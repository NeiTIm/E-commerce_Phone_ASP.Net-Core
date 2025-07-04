using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;

namespace WebBanHang_KhoaLuan.Models.Repository.Validation
{
    public class FileExtensionAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant(); // ví dụ: .jpg
                string[] extensions = { ".jpg", ".jpeg", ".png", ".webp" }; // CHUẨN HÓA ĐÚNG

                if (!extensions.Contains(extension))
                {
                    return new ValidationResult("Chỉ cho phép các định dạng: .jpg, .jpeg, .png, .webp");
                }
            }

            return ValidationResult.Success;
        }
    }
}
