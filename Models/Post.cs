using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirst1.Models
{
    [Table("Posts")]
    public class Post
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Title { get; set; }
        
        [Required]
        public string Content { get; set; }
        
        // Foreign key
        public int UserId { get; set; }
        
        // Navigation property for many-to-one relationship
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
