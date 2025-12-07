ΟΔΗΓΙΕΣ BUILD & DEPLOY
ΠΡΟΑΠΑΙΤΟΥΜΕΝΑ
.NET 8.0 SDK (κατέβασέ το από: https://dotnet.microsoft.com/download)

SQL Server (LocalDB, Express ή πλήρης έκδοση)

Visual Studio 2022 ή Visual Studio Code (προτείνεται)

ΒΗΜΑΤΑ ΕΚΚΙΝΗΣΗΣ
1. ΚΛΩΝΟΠΟΙΗΣΗ ΚΩΔΙΚΑ
git clone https://github.com/[ΟΝΟΜΑ-ΧΡΗΣΤΗ]/LibraryManagementSystem.git
cd LibraryManagementSystem

2. ΡΥΘΜΙΣΗ ΒΑΣΗΣ ΔΕΔΟΜΕΝΩΝ
Άνοιξε το αρχείο appsettings.json και έλεγξε/επεξεργάσου τη σύνδεση:

Για LocalDB (συνήθως υπάρχει ήδη):

"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}

Για SQL Server Express:

"Server=.\\SQLEXPRESS;Database=LibraryDB;Trusted_Connection=True;"

3. ΕΦΑΡΜΟΓΗ MIGRATIONS
Άνοιξε Package Manager Console στο Visual Studio και τρέξε:

Update-Database

Ή από command line:

dotnet ef database update

4. BUILD ΕΦΑΡΜΟΓΗΣ

dotnet restore
dotnet build

5. ΕΚΤΕΛΕΣΗ ΕΦΑΡΜΟΓΗΣ

dotnet run

Ή στο Visual Studio: F5 ή Ctrl+F5

6. ΠΡΟΣΒΑΣΗ ΣΤΗΝ ΕΦΑΡΜΟΓΗ
Άνοιξε browser και πήγαινε στο:

https://localhost:7164


ΧΡΗΣΤΕΣ ΓΙΑ ΔΟΚΙΜΗ
Ρόλος	Email	Κωδικός	Πρόσβαση
Admin	admin@library.com	Admin123!	Πλήρης πρόσβαση (όλες οι λειτουργίες)
Librarian	librarian@library.com	Librarian123!	Πλήρης πρόσβαση (όλες οι λειτουργίες)
Member	member@library.com	Member123!	Προβολή Books/Authors/Borrowings
Δανεισμός βιβλίων

###  Σημείωση για πρόσβαση
- **Όλοι οι συνδεδεμένοι χρήστες** (Admin, Librarian, Member) βλέπουν τα Books/Authors/Borrowings
 
- **Χωρίς σύνδεση:** Ανακατεύθυνση στη σελίδα σύνδεσης
 
 ΑΡΑ  (BASIC AUTHORIZATION):
✅ Μόνο logged in users μπορούν να δουν Books/Authors/Borrowings
✅ Χωρίς login → Σε πάει στο login page
✅ Member/Admin/Librarian → Όλοι βλέπουν τα ίδια.

### 🔐 Ασφάλεια & Πρόσβαση

#### Authentication
- ✅ **Εγγραφή/Σύνδεση/Αποσύνδεση** χρηστών
- ✅ **Τρεις ρόλοι χρηστών**: Admin, Librarian, Member
- ✅ **Pre-configured users** για δοκιμή (δες παραπάνω)

#### Authorization (Basic Level)
- ✅ **Μόνο συνδεδεμένοι χρήστες** έχουν πρόσβαση στο σύστημα
- ✅ **Χωρίς login** → Ανακατεύθυνση στη σελίδα σύνδεσης
- ✅ **Όλοι οι ρόλοι** βλέπουν Books/Authors/Borrowings
  - *Σημείωση: Σε production μπορεί να προστεθεί role-based access*
  
  #### Security Features
- ✅ **ASP.NET Core Identity** με custom ApplicationUser
- ✅ **Password hashing** και ασφαλείς κωδικοί
- ✅ **Session management** και αυτόματη αποσύνδεση
- ✅ **Protected routes** με `[Authorize]` attributes


ΑΝΑΚΤΗΣΗ ΣΦΑΛΜΑΤΩΝ
1. ΣΦΑΛΜΑ ΣΥΝΔΕΣΗΣ ΒΑΣΗΣ
Έλεγξε αν το SQL Server τρέχει

Έλεγξε το connection string στο appsettings.json

Βεβαιώσου ότι το όνομα βάσης δεδομένων δεν υπάρχει ήδη

2. MIGRATIONS ΔΕΝ ΕΦΑΡΜΟΖΟΝΤΑΙ

dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update


3. SEED DATA ΔΕΝ ΦΟΡΤΩΝΕΙ
Έλεγξε το ApplicationDbContextSeed.cs

Βεβαιώσου ότι οι χρήστες seed έχουν δημιουργηθεί

Έλεγξε αν η βάση έχει ήδη δεδομένα

4. ΣΦΑΛΜΑΤΑ BUILD

dotnet clean
dotnet restore
dotnet build



ΓΙΑ DEPLOY (ΠΑΡΑΓΩΓΗ)
1. PUBLISH ΣΕ ΦΑΚΕΛΟ

dotnet publish -c Release -o ./publish


2. DEPLOY ΣΕ IIS (Windows)
Εγκατάστησε .NET Core Hosting Bundle

Δημιούργησε νέο site στο IIS

Ορίσε το φυσικό path στον φάκελο publish

Ρύθμισε Application Pool για No Managed Code

3. DEPLOY ΣΕ DOCKER
Δημιούργησε Dockerfile:

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["LibraryManagementSystem.csproj", "."]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LibraryManagementSystem.dll"]


docker build -t library-system .
docker run -p 8080:80 library-system
