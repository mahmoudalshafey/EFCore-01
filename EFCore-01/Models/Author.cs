using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFCore_01.Models
{
    internal class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = null!;

        [MaxLength(1000)]                                      
        public string? Biography { get; set; }

        [Column(TypeName = "date")]                            
        public DateTime DateOfBirth { get; set; }

        [NotMapped]                                        
        public string FullName => $"{FirstName} {LastName}";

        public List<Book> Books { get; set; } = new();
    }
}
