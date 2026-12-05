TUGAS PERTEMUAN 7 - FORM PEMINJAMAN BUKU
Pemrograman Visual (TIF 3 031)
VB.NET Windows Forms - .NET 10

ISI PROYEK
- Tugas07_PeminjamanBuku.vbproj : proyek Windows Forms .NET 10.
- Program.vb                    : titik awal aplikasi.
- Form1.vb                      : logika form, validasi, peminjaman, dan ekspor CSV.
- Form1.Designer.vb             : seluruh kontrol yang dibuat melalui Windows Forms Designer.
- ModulValidasi.vb              : fungsi KodeBukuValid.

CARA MEMBUKA DI VISUAL STUDIO 2026
1. Ekstrak ZIP ke folder kerja.
2. Buka file Tugas07_PeminjamanBuku.vbproj melalui Visual Studio 2026.
3. Pastikan workload ".NET desktop development" sudah terpasang.
4. Pastikan .NET 10 SDK tersedia.
5. Tunggu proses restore selesai.
6. Tekan F5 atau klik Start untuk menjalankan aplikasi.

CARA MENJALANKAN DENGAN VS CODE
1. Buka folder hasil ekstrak di VS Code.
2. Buka Terminal > New Terminal.
3. Pastikan .NET 10 SDK sudah terpasang.
4. Jalankan:
   dotnet run --project .\Tugas07_PeminjamanBuku.vbproj

Catatan:
- Windows Forms hanya dapat dijalankan pada Windows.
- VS Code dapat digunakan untuk mengedit dan menjalankan proyek, tetapi tidak menyediakan
  Windows Forms visual designer seperti Visual Studio.
- Untuk mengubah tata letak kontrol secara visual, buka proyek melalui Visual Studio.

FITUR
- Kode buku BK diikuti empat digit; input huruf kecil diterima dan dinormalisasi menjadi huruf besar.
- Validasi seluruh isian menggunakan satu fungsi ValidasiInput().
- ErrorProvider menampilkan seluruh kesalahan input sekaligus.
- Kode buku yang sudah dipinjam tidak dapat dipinjam kembali.
- Tanggal kembali dihitung dari tanggal hari ini ditambah lama pinjam.
- Tombol Bersihkan mengosongkan form dan menghapus ErrorProvider.
- Ekspor CSV menggunakan pemisah titik koma ke folder Documents.
- Ekspor menangani IOException dan UnauthorizedAccessException serta menutup StreamWriter
  di blok Finally.

PENGUJIAN YANG DISARANKAN
1. Klik Pinjam saat form kosong: semua isian wajib ditandai ErrorProvider.
2. Masukkan kode bk0012: kode diterima dan ditampilkan sebagai BK0012.
3. Masukkan kode yang sama lagi: muncul pesan "Buku ini sedang dipinjam."
4. Uji lama pinjam 0, 15, teks, dan angka desimal: semuanya ditolak.
5. Catat minimal tiga peminjaman.
6. Klik Ekspor dan periksa peminjaman.csv di folder Documents.
7. Buka peminjaman.csv di Excel, lalu klik Ekspor lagi untuk menguji IOException.
8. Ambil screenshot sesuai ketentuan tugas:
   - Form dengan beberapa ikon ErrorProvider.
   - ListBox berisi minimal tiga peminjaman.
   - Pesan ketika ekspor gagal karena file sedang dibuka di Excel.

PENGUMPULAN
Nama ZIP ini menggunakan NIM dan nama yang pernah digunakan pada tugas sebelumnya.
Periksa kembali identitasnya sebelum mengunggah ke LMS.
Jangan sertakan folder bin dan obj jika keduanya terbentuk setelah proses build.
