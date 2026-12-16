using System.ComponentModel.DataAnnotations;

namespace BookCrud.Models
{
    public class Book
    {

        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = String.Empty;
        
        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Description { get; set; } = String.Empty;

        [Required]
        public string Author { get; set; } = String.Empty;
        
        public DateTime Created { get; set; } = DateTime.Now; 

        [Required]
        public double Price { get; set; } = 0.0;

    }
}
