using System.ComponentModel.DataAnnotations;
namespace BookManagementApplication.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Author cannot exceed 50 characters.")]
        public string Author { get; set; }

        [Required]
        [Range(0, 1000, ErrorMessage = "Price must be between 0 and 1000.")]
        public decimal Price { get; set; }
    }
}
