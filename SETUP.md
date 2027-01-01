# Setup - Jelajah

Namespace project: `Jelajah` (sesuai `Jelajah.csproj`).

## 1. Prasyarat
- .NET SDK 10 (`dotnet --version`)
- SQL Server LocalDB (ikut Visual Studio) atau SQL Server Express
- Tool EF Core: `dotnet tool install --global dotnet-ef`

## 2. Restore & build
Di folder project:

    dotnet restore
    dotnet build

## 3. Database
Migrasi `InitialCreate` sudah ada di folder `Migrations/`. Database dibuat otomatis saat aplikasi
pertama dijalankan (`SeedData` memanggil `Migrate` lalu mengisi data awal).

Kalau model diubah, buat migrasi baru:

    dotnet ef migrations add NamaPerubahan

## 4. Jalankan

    dotnet run

Buka alamat yang tampil (https://localhost:xxxx).

Login admin awal: `admin@jelajahgunung.id` / `Admin@12345` (ganti di `Data/SeedData.cs` sebelum deploy).

## Catatan
- Connection string ada di `appsettings.json` (LocalDB). Jika tidak ada LocalDB, contoh untuk SQL Express:
  `Server=.\\SQLEXPRESS;Database=JelajahGunungJabarDb;Trusted_Connection=True;TrustServerCertificate=True`
- Foto hero/banner: taruh `hero-gunung.jpg` dan `cta-camping.jpg` di `wwwroot/images/`. Jika belum ada, tampil gradasi hijau.
- Foto destinasi yang diunggah admin tersimpan di `wwwroot/images/destinasi/`.
- Data destinasi contoh tidak mengisi harga tiket, jam buka, dan fasilitas (belum terverifikasi); isi lewat Dashboard Admin.
