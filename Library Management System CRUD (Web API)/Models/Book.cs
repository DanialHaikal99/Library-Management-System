using System.ComponentModel.DataAnnotations;

namespace Library_Management_System_CRUD__Web_API_.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Author { get; set; } = string.Empty;
    }
}