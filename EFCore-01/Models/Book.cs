using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFCore_01.Models
{
    internal class Book
    {
        [Key]                                                  
        public int BookId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(13, MinimumLength = 10)]
        [Column("ISBN", TypeName = "varchar(13)")]             
        public string ISBN { get; set; } = null!;

        [Column(TypeName = "decimal(8,2)")]                    
        public decimal Price { get; set; }

        public int NumberOfPages { get; set; }

        [Column("PublishedYear")]
        public int YearPublished { get; set; }

        public bool InStock { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
