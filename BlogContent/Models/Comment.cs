using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogContent.Models
{
    public class Comment
    {
        public int CommentId { get; set; }
        [Required(ErrorMessage ="The UseName is required ")]
        [MaxLength(100,ErrorMessage ="The title cannot exceed 100 characters")]
        public string CommentUserName { get; set; }
        [DataType(DataType.Date)]
        public DateTime CommentDate { get; set; }
        [Required]
        public string CommentContent { get; set; }
        [ForeignKey("Post")]
        public int PostId { get; set; }

        public Post CommentPost { get; set; }
    }
}
