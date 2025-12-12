using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace BlogContent.Models.ViewModels
{
    public class EditViewModel
    {
        public Post EditPost { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> EditCategories { get; set; }
        [ValidateNever]
        public IFormFile EditFeatureImage { get; set; }
    }
}
