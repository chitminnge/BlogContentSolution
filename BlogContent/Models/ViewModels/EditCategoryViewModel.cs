using System.ComponentModel.DataAnnotations;

namespace BlogContent.Models.ViewModels
{
    public class EditCategoryViewModel
    {
        public int Eid { get; set; }


        [Required(ErrorMessage = "CategoryName is required")]
        public string EditcategoryName { get; set; }


    }
}
