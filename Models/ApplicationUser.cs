using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "Πλήρες Όνομα")]
        [StringLength(100)]
        public string? FullName { get; set; }

        // Navigation property to Member
        public Member? Member { get; set; }
    }
}