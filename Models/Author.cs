using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Το όνομα είναι υποχρεωτικό")]
        [Display(Name = "Όνομα")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Το όνομα πρέπει να είναι 2-50 χαρακτήρες")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Το επίθετο είναι υποχρεωτικό")]
        [Display(Name = "Επίθετο")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Το επίθετο πρέπει να είναι 2-50 χαρακτήρες")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Βιογραφία")]
        [DataType(DataType.MultilineText)]
        public string? Biography { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>(); //  virtual

        [Display(Name = "Πλήρες Όνομα")]
        public string FullName => $"{FirstName} {LastName}";
    }
}