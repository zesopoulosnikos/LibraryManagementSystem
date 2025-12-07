using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Κωδικός Μέλους")]
        [StringLength(20, ErrorMessage = "Μέχρι 20 χαρακτήρες")]
        public string MemberCode { get; set; } = string.Empty;

        [Display(Name = "Ημερομηνία Εγγραφής")]
        [DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Display(Name = "Κατάσταση")]
        public bool IsActive { get; set; } = true;

        // Σύνδεση με το ASP.NET Core Identity User
        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!; //   virtual

        // Navigation property: Ένα μέλος έχει πολλούς δανεισμούς
        public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>(); // ⬅ virtual

        // Computed property: Αριθμός τρεχόντων δανεισμών
        [Display(Name = "Τρεχόντες Δανεισμών")]
        public int ActiveBorrowings => Borrowings?.Count(b => b.ReturnDate == null) ?? 0;
    }
}