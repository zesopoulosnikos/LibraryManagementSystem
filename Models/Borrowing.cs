using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class Borrowing
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ημερομηνία Δανεισμού")]
        [DataType(DataType.Date)]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        [Display(Name = "Ημερομηνία Επιστροφής")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; } // Null αν δεν έχει επιστραφεί

        [Required]
        [Display(Name = "Προθεσμία Επιστροφής")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Κατάσταση")]
        public bool IsReturned => ReturnDate != null;

        [Display(Name = "Καθυστέρηση (μέρες)")]
        public int? DaysLate
        {
            get
            {
                if (IsReturned)
                    return null;

                var today = DateTime.Today;
                if (today > DueDate)
                    return (today - DueDate).Days;

                return 0;
            }
        }

        // Foreign keys
        [Display(Name = "Αντίτυπο Βιβλίου")]
        public int BookCopyId { get; set; }

        [Display(Name = "Μέλος")]
        public int MemberId { get; set; }

        // Navigation properties
        public virtual BookCopy BookCopy { get; set; } = null!; //   virtual
        public virtual Member Member { get; set; } = null!; //  virtual
    }
}