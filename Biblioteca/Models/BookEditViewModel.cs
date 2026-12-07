using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class BookEditViewModel
    {
        public int ID { get; set; }

        [Required]
        public string Title { get; set; } = "";

        public int Year { get; set; }

        public decimal Price { get; set; }

        public string? Description { get; set; }

        public int? AuthorID { get; set; }

        public int? GenreID { get; set; }
    }
}