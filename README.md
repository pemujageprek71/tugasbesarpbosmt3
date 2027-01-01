# Jelajah

Tugas besar Pemrograman II (PBO) — website katalog wisata gunung di Jawa Barat.
ASP.NET Core MVC (.NET 10), Entity Framework Core + SQL Server, ASP.NET Core Identity.

Cara menjalankan: lihat [SETUP.md](SETUP.md).

## Fitur
- Beranda dengan destinasi unggulan
- Katalog: cari nama, filter wilayah & aktivitas, pagination
- Detail destinasi (kategori, fasilitas, tautan Google Maps, destinasi terkait)
- Panel admin: dashboard statistik, tambah/edit destinasi, upload foto, aktif/nonaktifkan

## Struktur
| Folder | Isi |
|---|---|
| `Models/` | `Destination`, `Category`, `Facility`, tabel penghubung `DestinationCategory`, `DestinationFacility` |
| `Data/` | `ApplicationDbContext`, `SeedData` (admin, kategori, fasilitas, destinasi contoh) |
| `Services/` | Lapisan logika yang menerapkan konsep PBO (tabel di bawah) |
| `Controllers/` | `Home`, `Destinations`, `Account`, `Admin` |
| `Views/`, `wwwroot/` | Tampilan Razor, CSS, JS |

## Penerapan konsep PBO
| Konsep | File | Dipakai di |
|---|---|---|
| Interface | `Services/Interfaces/IDestinationAction.cs` | Disuntik ke `DestinationsController` & `AdminController` lewat DI |
| Abstract class | `Services/Base/ContentActionBase.cs`, `DestinationCollectionBase` | Induk `DestinationActionService` & `DestinationCollection` |
| Inheritance + polymorphism | `DestinationActionService` (override `Execute`), `DestinationCollection` (override `GetItems`) | Pencarian katalog, statistik dashboard |
| Encapsulation | `Services/DestinationPropertyService.cs` | Validasi & normalisasi nama/wilayah saat tambah/edit |
| Collection | `Services/Collections/DestinationCollection.cs` | Destinasi unggulan (beranda), statistik & urutan (dashboard) |
| Dictionary + delegate | `Services/Filters/DestinationFilterDictionary.cs` | Filter wilayah & kategori di katalog |
| Generic | `Services/Generic/GenericCollectionService.cs` (`GenericCollectionService<T>`, `PageResult<T>`) | Pagination katalog |

## Akun admin awal
`admin@jelajahgunung.id` / `Admin@12345` — ubah di `Data/SeedData.cs` sebelum deploy.
