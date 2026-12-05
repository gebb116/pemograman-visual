TUGAS PERTEMUAN 8 - INVENTARIS BUKU PERPUSTAKAAN
Mata Kuliah: Pemrograman Visual (TIF 3 031)
Bahasa: Visual Basic .NET
Target: Windows Forms .NET 10

PENTING: CARA MEMBUKA PROYEK YANG BENAR
Jangan menggunakan File > Open > Folder.
Agar Visual Studio membuka proyek dan mengenali Windows Forms Designer:

1. Ekstrak ZIP ke folder kerja, misalnya D:\Tugas08_InventarisBuku.
2. Buka Visual Studio 2026.
3. Pilih File > Open > Project/Solution.
4. Pilih file Tugas08_InventarisBuku.sln.
   (Bisa juga memilih Tugas08_InventarisBuku.vbproj.)
5. Tunggu NuGet restore selesai.
6. Di Solution Explorer, klik kanan Form1.vb > View Designer.
7. Tekan F5 untuk menjalankan aplikasi.

CARA MENJALANKAN DARI CMD
Buka CMD di folder proyek, kemudian jalankan:
  dotnet restore Tugas08_InventarisBuku.vbproj
  dotnet build Tugas08_InventarisBuku.vbproj
  dotnet run --project Tugas08_InventarisBuku.vbproj

Persyaratan:
- Windows 10/11.
- .NET 10 SDK.
- Workload Visual Studio: .NET desktop development.
- Aplikasi Windows Forms hanya berjalan di Windows.

STRUKTUR PROYEK
- Tugas08_InventarisBuku.sln       : solution Visual Studio.
- Tugas08_InventarisBuku.vbproj   : konfigurasi proyek .NET 10.
- Program.vb                      : titik masuk aplikasi.
- Form1.vb                        : logika DataTable, validasi, filter, sort, dan ringkasan.
- Form1.Designer.vb               : seluruh kontrol dan komponen Windows Forms.
- ModulValidasi.vb                : fungsi KodeBukuValid.
- .gitignore                      : mengecualikan bin, obj, dan .vs.

FITUR WAJIB
- DataTable berisi 10 buku awal dari empat kategori.
- Minimal dua buku memiliki stok 0.
- BindingSource menjadi perantara DataTable dan DataGridView.
- Kode buku BK diikuti empat digit dan harus unik.
- Validasi semua isian memakai satu Function ValidasiInput() dan ErrorProvider.
- Pencarian judul atau penulis digabung dengan filter kategori memakai AND.
- Tanda kutip tunggal dan karakter wildcard pencarian diamankan.
- Jumlah buku dan total stok dihitung dari baris yang tampil di DataGridView.
- Buku baru ditambahkan melalui DataTable.Rows.Add dan langsung terlihat di grid.
- Tantangan tambahan: pengurutan buku dan filter hanya stok habis.

DATA UNTUK PENGUJIAN SCREENSHOT
Data awal sudah berisi 10 buku. Untuk screenshot penambahan buku, masukkan:
  Kode Buku : BK0011
  Judul     : Algoritma Pemrograman
  Penulis   : Rizky Pratama
  Kategori  : Nonfiksi
  Tahun     : 2024
  Stok      : 10
Klik Tambah Buku. Grid akan menampilkan 11 buku.

BUKTI SCREENSHOT YANG DIMINTA DOSEN
1. Grid setelah satu buku baru ditambahkan.
2. ErrorProvider ketika kode BK0011 dimasukkan lagi (kode sudah terdaftar).
   Isi kolom lain dengan data valid, lalu klik Tambah Buku.
3. Pencarian gabungan:
   - txtCari = an
   - cboFilterKategori = Fiksi
   - chkStokHabis tidak dicentang
   Hasil yang dirancang: 2 dari 11 buku, total stok 8.
4. Ketik tanda kutip tunggal (') pada txtCari.
   Aplikasi tidak boleh crash; hasil pencarian boleh 0 baris.

Catatan:
Semua kontrol visual, BindingSource (bsBuku), dan ErrorProvider (errBuku) dideklarasikan
pada Form1.Designer.vb. Tidak ada kontrol yang dibuat secara dinamis pada Form1.vb.
Untuk mengedit tata letak secara visual, buka Form1.vb dengan View Designer di Visual Studio.
