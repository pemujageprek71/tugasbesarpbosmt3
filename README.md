# Jelajah

Tugas besar Pemrograman II (PBO) — website katalog wisata gunung di Jawa Barat.
ASP.NET Core MVC (.NET 10), Entity Framework Core + SQL Server, ASP.NET Core Identity.

Cara menjalankan: lihat [SETUP.md](SETUP.md).

## Fitur
- Beranda dengan destinasi unggulan
- Katalog: cari nama, filter wilayah & aktivitas, pagination
- Detail destinasi (kategori, fasilitas, tautan Google Maps, destinasi terkait)
- Panel admin: dashboard statistik, tambah/edit destinasi, upload foto, aktif/nonaktifkan
- Ulasan pengunjung: rating 1–5 bintang, komentar, foto, galeri pengunjung
- Open trip: pengelola membuat jadwal trip, pengguna mendaftar, pengelola menerima/menolak peserta
- Jejak Pendakian: wishlist, tanda "sudah pernah", total mdpl, badge pencapaian
- Moderasi admin: sembunyikan/hapus ulasan, setujui pengajuan pengelola, batalkan trip

## Peran pengguna
| Peran | Bisa apa |
|---|---|
| User | Rating & foto, wishlist, ikut open trip, ajukan diri jadi pengelola |
| Pengelola | Membuat & mengelola open trip serta pesertanya |
| Admin | Kelola destinasi, moderasi ulasan, setujui pengelola, batalkan trip |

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
| Abstract class + inheritance | `Models/UserContent.cs` → `Models/Review.cs` | Ulasan mewarisi pemilik, tanggal, status moderasi, dan override `Summary` |
| Interface | `Models/IModeratable.cs`, `Services/Storage/IImageStorage.cs` | Moderasi admin; upload foto destinasi & ulasan lewat satu service |
| Encapsulation + enum | `Models/Trip.cs`, `Models/TripParticipant.cs` (`TripStatus`, `ParticipantStatus`) | Kuota & status hanya berubah lewat `Join`, `Accept`, `Reject`, `ChangeStatus` |
| Polymorphism | `Services/Badges/Badge.cs` (tiap badge override `IsEarned`) | Badge di halaman profil |

## Akun awal (seed)
- Admin: `admin@jelajahgunung.id` / `Admin@12345`
- Pengelola demo: `pengelola@jelajahgunung.id` / `Pengelola@123` (punya 2 open trip contoh)

Ubah di `Data/SeedData.cs` sebelum deploy.
