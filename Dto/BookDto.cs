using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Dto
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ISBN { get; set; }
        public int? PublishedYear { get; set; }
        public int PublisherId { get; set; }
    }

    public class CreateBookDto 
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(20)]
        public string? ISBN { get; set; }

        [Range(1000, 2100)]
        public int? PublishedYear { get; set; }

        [Required]
        public int PublisherId { get; set; }

        [Required]
        public ICollection<int> AuthorIds { get; set; } = [];

        [Required]
        public ICollection<int> CategoryIds { get; set; } = [];
    }

    public class UpdateBookDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(20)]
        public string? ISBN { get; set; }

        [Range(1000, 2100)]
        public int? PublishedYear { get; set; }


        [Required]
        public int PublisherId { get; set; }


        [Required]
        public ICollection<int> AuthorIds { get; set; } = [];


        [Required]
        public ICollection<int> CategoryIds { get; set; } = [];
    }
}
