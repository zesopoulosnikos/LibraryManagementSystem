using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class BookCopy
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ο κωδικός αντιτύπου είναι υποχρεωτικός")]
        [Display(Name = "Κωδικός Αντιτύπου")]
        [StringLength(20, ErrorMessage = "Μέχρι 20 χαρακτήρες")]
        public string CopyCode { get; set; } = string.Empty; // Π.χ., "BC001", "SHELF-A-12"

        [Display(Name = "Κατάσταση")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "Σημειώσεις")]
        public string? Notes { get; set; }

        // Foreign key to Book
        [Display(Name = "Βιβλίο")]
        public int BookId { get; set; }

        // Navigation property to Book
        public virtual Book Book { get; set; } = null!; //  virtual

        // Navigation property to Borrowings
        public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>(); //  virtual
    }
}