
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Categories.Update
{
    public class UpdateCategoryRequest
    {
       
        public string NameAr { get; set; } = string.Empty;

      
        public string NameEn { get; set; } = string.Empty;

        public string? DescriptionAr { get; set; }

        public string? DescriptionEn { get; set; }
    }
}
