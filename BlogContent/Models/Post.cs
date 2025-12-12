using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogContent.Models
{
    public class Post
    {
        [Key]//this is primay key reference
        public int PostId { get; set; }


        [DisplayName("Title")]//this is UI show Create.cshtml add PostTitel you give 'Title' name
        [Required(ErrorMessage ="The Title is Require")]

        [MaxLength(400,ErrorMessage ="The title cannot exceed 400 characters")]
      
        public string PostTitle { get; set; }


        [Required(ErrorMessage ="The Content is Required")]
        public string PostContent { get; set; }
        [Required(ErrorMessage ="The Author is Required")]
        [MaxLength(100,ErrorMessage="The Name cannot exceed 100 characters")]
        public string PostAuthor { get;set; }

        [ValidateNever]
        public string PostFeatureImagePath { get; set; }

        [DataType(DataType.Date)]//UI top Date only show output
        public DateTime PostPublishedDate { get; set; } = DateTime.Now;

        [DisplayName("CategoryName")]
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
      
        [ValidateNever]//// Skip validation completely
        public Category PostCategory { get; set; }


        [ValidateNever]
        public ICollection<Comment> PostComments { get; set; }



    }
}
