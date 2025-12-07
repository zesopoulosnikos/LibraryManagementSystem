using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Seeders;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;  //  ΠΡΟΣΘΗΚΗ
using LibraryManagementSystem.Services;      //  ΠΡΟΣΘΗΚΗ
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//  ΠΡΟΣΘΗΚΗ: REGISTER REPOSITORIES & SERVICES
builder.Services.AddScoped<IBookRepository, BookRepository>();
// Θα προσθέσω κι άλλα repositories αργότερα αν θελω

builder.Services.AddScoped<IBookService, BookService>();
// Θα προσθέσω κι άλλα services αργότερα αν θελω

//  ΠΡΟΣΘΗΚΗ: AUTHORS REPOSITORY & SERVICE
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IAuthorService, AuthorService>();

//  ΠΡΟΣΘΗΚΗ: BORROWINGS REPOSITORY & SERVICE
builder.Services.AddScoped<IBorrowingRepository, BorrowingRepository>();
builder.Services.AddScoped<IBorrowingService, BorrowingService>();

//  ΑΛΛΑΓΗ: Χρήση ApplicationUser και προσθήκη ρόλων
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Αλλαγή σε false για ευκολία testing
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Δημιουργούμε scope για seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Εφαρμόζουμε τυχόν εκκρεμη migrations
        context.Database.Migrate();

        // Τρέχουμε το seed data
        await ApplicationDbContextSeed.SeedAsync(context, userManager, roleManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Σφάλμα κατά το seed της βάσης δεδομένων.");
    }
}

await app.RunAsync();

public partial class Program { }