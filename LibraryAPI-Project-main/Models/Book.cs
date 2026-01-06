using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int Year { get; set; }

        // İlişki: Yazar
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        // İlişki: Kopyalar (Task'ta istenmiş)
        public List<Copy> Copies { get; set; } = new();
    }
}