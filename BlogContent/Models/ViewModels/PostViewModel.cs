using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BlogContent.Models.ViewModels
{
    public class PostViewModel
    {
        public Post Postview { get; set; }//Post object stored here

        [ValidateNever]
        public IEnumerable<SelectListItem> PostviewCategories{get;set;}


        //public class SelectListItem
        //{
        //    public string? Text { get; set; }   // Dropdown မှာ ပြမယ့်စာ
        //    public string? Value { get; set; }  // Backend ကို ပို့မယ့် value
        //    public bool Selected { get; set; }  // Default ရွေးထားမယ့် item
        //}

        public IFormFile PostviewFeatureImage { get; set; }

         //File upload ကိုချိတ်ဖို့သုံးတယ်
         //   Image, PDF, Word, Video မည့်သည့် file တစ်ခုမဆို ထောက်ပံ့တယ်
    }
}
