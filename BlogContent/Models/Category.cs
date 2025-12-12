using System.ComponentModel.DataAnnotations;

namespace BlogContent.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required(ErrorMessage ="The Category Name is required")]
        [MaxLength(100,ErrorMessage ="Category Name Cannot Exceed 200 characters")]
        public string CategoryName { get; set; }
        public string ?CategoryDescription { get; set; }//this is ? null happen if never error
  
  public ICollection<Post> posts { get; set; }//post1 can connection many relationpost
    
    }
}
