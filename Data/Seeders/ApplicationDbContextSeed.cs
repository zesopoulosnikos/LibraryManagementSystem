using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data; 
using LibraryManagementSystem.Models; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Data.Seeders
{
    public static class ApplicationDbContextSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Ελέγχουμε αν υπάρχουν ήδη δεδομένα
            if (await context.Authors.AnyAsync())
            {
                return; // Η βάση έχει ήδη seed data
            }

            await SeedRolesAsync(roleManager);
            await SeedUsersAsync(userManager);
            await SeedPublishersAsync(context);
            await SeedAuthorsAsync(context);
            await SeedBooksAsync(context);
            await SeedBookCopiesAsync(context);
            await SeedMembersAsync(context, userManager);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Librarian", "Member" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
        {
            // Admin user
            var adminUser = new ApplicationUser
            {
                UserName = "admin@library.com",
                Email = "admin@library.com",
                EmailConfirmed = true,
                FullName = "Διονύσης Αντωνίου"
            };

            if (await userManager.FindByEmailAsync(adminUser.Email) == null)
            {
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Librarian user
            var librarianUser = new ApplicationUser
            {
                UserName = "librarian@library.com",
                Email = "librarian@library.com",
                EmailConfirmed = true,
                FullName = "Μαρία Παπαδοπούλου"
            };

            if (await userManager.FindByEmailAsync(librarianUser.Email) == null)
            {
                await userManager.CreateAsync(librarianUser, "Librarian123!");
                await userManager.AddToRoleAsync(librarianUser, "Librarian");
            }

            // Member user
            var memberUser = new ApplicationUser
            {
                UserName = "member@library.com",
                Email = "member@library.com",
                EmailConfirmed = true,
                FullName = "Γιώργος Νικολάου"
            };

            if (await userManager.FindByEmailAsync(memberUser.Email) == null)
            {
                await userManager.CreateAsync(memberUser, "Member123!");
                await userManager.AddToRoleAsync(memberUser, "Member");
            }
        }

        private static async Task SeedPublishersAsync(ApplicationDbContext context)
        {
            var publishers = new[]
            {
                new Publisher { Name = "Κάκτος", Address = "Αθήνα", Phone = "2101234567", Email = "info@kaktos.gr" },
                new Publisher { Name = "Γκοβόστης", Address = "Θεσσαλονίκη", Phone = "2310987654", Email = "contact@govostis.gr" },
                new Publisher { Name = "Πατάκης", Address = "Αθήνα", Phone = "2105678901", Email = "info@patakis.gr" },
                new Publisher { Name = "Λιβάνης", Address = "Αθήνα", Phone = "2102345678", Email = "info@livanis.gr" }
            };

            await context.Publishers.AddRangeAsync(publishers);
            await context.SaveChangesAsync();
        }

        private static async Task SeedAuthorsAsync(ApplicationDbContext context)
        {
            var authors = new[]
            {
                new Author { FirstName = "Νίκος", LastName = "Καζαντζάκης", Biography = "Ένας από τους σημαντικότερους Έλληνες συγγραφείς του 20ού αιώνα." },
                new Author { FirstName = "Οδυσσέας", LastName = "Ελύτης", Biography = "Ελληνός ποιητής, βραβευμένος με Νόμπελ Λογοτεχνίας." },
                new Author { FirstName = "Άλκη", LastName = "Ζέη", Biography = "Ελληνίδα συγγραφέας παιδικής και εφηβικής λογοτεχνίας." },
                new Author { FirstName = "Πέτρος", LastName = "Μάρκαρης", Biography = "Ελληνας συγγραφέας αστυνομικών μυθιστορημάτων." },
                new Author { FirstName = "Βασίλης", LastName = "Αλεξάκης", Biography = "Σύγχρονος Έλληνας συγγραφέας." }
            };

            await context.Authors.AddRangeAsync(authors);
            await context.SaveChangesAsync();
        }

        private static async Task SeedBooksAsync(ApplicationDbContext context)
        {
            var publishers = await context.Publishers.ToListAsync();
            var authors = await context.Authors.ToListAsync();

            var books = new[]
            {
                new Book
                {
                    Title = "Ο Αλέξης Ζορμπάς",
                    ISBN = "9789603820123",
                    Description = "Το πιο γνωστό έργο του Καζαντζάκη που εξερευνά τη ζωή και τον έρωτα.",
                    Edition = "1η",
                    PublicationYear = 1946,
                    AuthorId = authors[0].Id,
                    PublisherId = publishers[0].Id
                },
                new Book
                {
                    Title = "Ο Όσιος και ο Πειρασμός",
                    ISBN = "9789603820451",
                    Description = "Μυθιστόρημα που ασχολείται με τη θρησκευτική εμπειρία.",
                    Edition = "2η",
                    PublicationYear = 1955,
                    AuthorId = authors[0].Id,
                    PublisherId = publishers[0].Id
                },
                new Book
                {
                    Title = "Το Άξιον Εστί",
                    ISBN = "9789602211567",
                    Description = "Επικό ποιηματικό έργο του Ελύτη.",
                    Edition = "3η",
                    PublicationYear = 1959,
                    AuthorId = authors[1].Id,
                    PublisherId = publishers[1].Id
                },
                new Book
                {
                    Title = "Ο Ύπνος του Σιδήρου",
                    ISBN = "9789602210980",
                    Description = "Αφήγηση για τα παιδικά χρόνια κατά τη διάρκεια της Κατοχής.",
                    Edition = "4η",
                    PublicationYear = 1995,
                    AuthorId = authors[2].Id,
                    PublisherId = publishers[2].Id
                },
                new Book
                {
                    Title = "Ο Ταξιδιώτης του Αίματος",
                    ISBN = "9789601431584",
                    Description = "Αστυνομικό μυθιστόρημα με ήρωα τον αστυνόμο Κώστα Χαρίτο.",
                    Edition = "1η",
                    PublicationYear = 1995,
                    AuthorId = authors[3].Id,
                    PublisherId = publishers[3].Id
                }
            };

            await context.Books.AddRangeAsync(books);
            await context.SaveChangesAsync();
        }

        private static async Task SeedBookCopiesAsync(ApplicationDbContext context)
        {
            var books = await context.Books.ToListAsync();
            var random = new Random();

            var copies = new List<BookCopy>();

            foreach (var book in books)
            {
                // Δημιουργούμε 2-3 αντίτυπα για κάθε βιβλίο
                int copyCount = random.Next(2, 4);

                for (int i = 1; i <= copyCount; i++)
                {
                    // Χρήση null-conditional operator και έλεγχος μήκους
                    string isbnPrefix = !string.IsNullOrEmpty(book.ISBN) && book.ISBN.Length >= 5
                        ? book.ISBN.Substring(0, 5)
                        : "NOISBN";

                    copies.Add(new BookCopy
                    {
                        CopyCode = $"{isbnPrefix}-C{i:00}",
                        IsAvailable = true,
                        Notes = $"Αντίτυπο {i} του βιβλίου {book.Title}",
                        BookId = book.Id
                    });
                }
            }

            await context.BookCopies.AddRangeAsync(copies);
            await context.SaveChangesAsync();
        }

        private static async Task SeedMembersAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            var memberUser = await userManager.FindByEmailAsync("member@library.com");
            var adminUser = await userManager.FindByEmailAsync("admin@library.com");
            var librarianUser = await userManager.FindByEmailAsync("librarian@library.com");

            // Ελέγχουμε αν βρέθηκαν όλοι οι χρήστες
            if (memberUser == null || adminUser == null || librarianUser == null)
            {
                // Αν λείπει κάποιος χρήστης, δεν δημιουργούμε members
                return;
            }

            var members = new[]
            {
        new Member
        {
            MemberCode = "MEM001",
            RegistrationDate = DateTime.Now.AddMonths(-6),
            IsActive = true,
            UserId = memberUser.Id
        },
        new Member
        {
            MemberCode = "MEM002",
            RegistrationDate = DateTime.Now.AddMonths(-3),
            IsActive = true,
            UserId = adminUser.Id
        },
        new Member
        {
            MemberCode = "MEM003",
            RegistrationDate = DateTime.Now.AddMonths(-1),
            IsActive = true,
            UserId = librarianUser.Id
        }
    };

            await context.Members.AddRangeAsync(members);
            await context.SaveChangesAsync();
        }
    }
}