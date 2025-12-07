using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ο τίτλος είναι υποχρεωτικός")]
        [Display(Name = "Τίτλος")]
        [StringLength(200, ErrorMessage = "Μέχρι 200 χαρακτήρες")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "ISBN")]
        [StringLength(20, ErrorMessage = "Μέχρι 20 χαρακτήρες")]
        public string? ISBN { get; set; }

        [Display(Name = "Περιγραφή")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Display(Name = "Έκδοση")]
        public string? Edition { get; set; }

        [Required(ErrorMessage = "Το έτος έκδοσης είναι υποχρεωτικό")]
        [Display(Name = "Έτος Έκδοσης")]
        [Range(1000, 2100, ErrorMessage = "Μη έγκυρο έτος")]
        public int PublicationYear { get; set; }

        [Display(Name = "Συγγραφέας")]
        public int AuthorId { get; set; }
        public virtual Author Author { get; set; } = null!; //  virtual

        [Display(Name = "Εκδότης")]
        public int? PublisherId { get; set; }
        public virtual Publisher? Publisher { get; set; } //  virtual

        public virtual ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>(); //  virtual
    }
}