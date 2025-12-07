using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Publisher
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Το όνομα είναι υποχρεωτικό")]
        [Display(Name = "Εκδότης")]
        [StringLength(100, ErrorMessage = "Μέχρι 100 χαρακτήρες")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Διεύθυνση")]
        public string? Address { get; set; }

        [Phone(ErrorMessage = "Μη έγκυρο τηλέφωνο")]
        [Display(Name = "Τηλέφωνο")]
        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "Μη έγκυρο email")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>(); //  virtual
    }
}