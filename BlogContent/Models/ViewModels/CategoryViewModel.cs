using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BlogContent.Models.ViewModels
{
    public class CategoryViewModel
    {
        public int cid { get; set; }
        [Required(ErrorMessage ="Category is required")]
        [DisplayName("CategoryName")]
        public string categoryName { get; set; }
   
    }
}
