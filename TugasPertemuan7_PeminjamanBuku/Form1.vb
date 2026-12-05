Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

' Form utama untuk mencatat peminjaman buku perpustakaan.
Public Class Form1

    ' Menyimpan kode buku yang sedang dipinjam agar tidak dipinjam dua kali.
    Private ReadOnly daftarKodeDipinjam As New List(Of String)()

    ' Menyimpan data terstruktur untuk menghasilkan setiap baris CSV.
    Private ReadOnly dataCsv As New List(Of String())()

    ' Membuat form dan menginisialisasi kontrol dari Windows Forms Designer.
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Memeriksa seluruh isian sekaligus dan menandai kesalahan menggunakan ErrorProvider.
    Private Function ValidasiInput() As Boolean
        Dim semuaValid As Boolean = True
        errPinjam.Clear()

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()

        If kode.Length = 0 Then
            errPinjam.SetError(txtKodeBuku, "Kode buku wajib diisi.")
            semuaValid = False
        ElseIf Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, "Format kode harus BK diikuti 4 digit, contoh BK0012.")
            semuaValid = False
        ElseIf daftarKodeDipinjam.Contains(kode) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
            semuaValid = False
        End If

        If String.IsNullOrWhiteSpace(txtJudul.Text) Then
            errPinjam.SetError(txtJudul, "Judul buku wajib diisi.")
            semuaValid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errPinjam.SetError(cboKategori, "Silakan pilih kategori buku.")
            semuaValid = False
        End If

        Dim namaPeminjam As String = txtNamaPeminjam.Text.Trim()
        If namaPeminjam.Length < 3 Then
            errPinjam.SetError(txtNamaPeminjam, "Nama peminjam minimal 3 karakter.")
            semuaValid = False
        End If

        Dim lamaPinjam As Integer
        If Not Integer.TryParse(txtLamaPinjam.Text.Trim(), lamaPinjam) Then
            errPinjam.SetError(txtLamaPinjam, "Lama pinjam harus berupa bilangan bulat.")
            semuaValid = False
        ElseIf lamaPinjam < 1 OrElse lamaPinjam > 14 Then
            errPinjam.SetError(txtLamaPinjam, "Lama pinjam harus antara 1 sampai 14 hari.")
            semuaValid = False
        End If

        Return semuaValid
    End Function

    ' Mencatat peminjaman jika semua isian valid, lalu memperbarui daftar dan status.
    Private Sub btnPinjam_Click(sender As Object, e As EventArgs) Handles btnPinjam.Click
        If Not ValidasiInput() Then
            Return
        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim judul As String = txtJudul.Text.Trim()
        Dim kategori As String = cboKategori.SelectedItem.ToString()
        Dim namaPeminjam As String = txtNamaPeminjam.Text.Trim()

        Dim lamaPinjam As Integer
        Integer.TryParse(txtLamaPinjam.Text.Trim(), lamaPinjam)

        Dim tanggalKembali As String =
            Date.Today.AddDays(lamaPinjam).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)

        Dim barisTampilan As String =
            $"{kode} | {judul} | {kategori} | {namaPeminjam} | {lamaPinjam} hari | kembali {tanggalKembali}"

        lstPeminjaman.Items.Add(barisTampilan)
        daftarKodeDipinjam.Add(kode)

        dataCsv.Add(New String() {
            kode,
            judul,
            kategori,
            namaPeminjam,
            lamaPinjam.ToString(CultureInfo.InvariantCulture),
            tanggalKembali
        })

        lblStatus.Text = $"Jumlah peminjaman: {lstPeminjaman.Items.Count}"
        BersihkanForm()
    End Sub

    ' Mengosongkan seluruh isian form dan menghapus tanda kesalahan.
    Private Sub BersihkanForm()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        cboKategori.SelectedIndex = -1
        txtNamaPeminjam.Clear()
        txtLamaPinjam.Clear()
        errPinjam.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Menjalankan proses pembersihan ketika tombol Bersihkan ditekan.
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanForm()
    End Sub

    ' Memeriksa format kode buku saat fokus berpindah tanpa membatalkan perpindahan fokus.
    Private Sub txtKodeBuku_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtKodeBuku.Validating
        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()

        If kode.Length = 0 Then
            errPinjam.SetError(txtKodeBuku, "Kode buku wajib diisi.")
        ElseIf Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku, "Format kode harus BK diikuti 4 digit, contoh BK0012.")
        ElseIf daftarKodeDipinjam.Contains(kode) Then
            errPinjam.SetError(txtKodeBuku, "Buku ini sedang dipinjam.")
        Else
            errPinjam.SetError(txtKodeBuku, String.Empty)
        End If
    End Sub

    ' Mengubah teks menjadi format CSV yang aman untuk pemisah titik koma dan tanda kutip.
    Private Function EscapeCsv(nilai As String) As String
        Dim teks As String = If(nilai, String.Empty)
        Dim perluKutip As Boolean =
            teks.Contains(";") OrElse teks.Contains("""") OrElse
            teks.Contains(vbCr) OrElse teks.Contains(vbLf)

        If teks.Contains("""") Then
            teks = teks.Replace("""", """""")
        End If

        If perluKutip Then
            Return """" & teks & """"
        End If

        Return teks
    End Function

    ' Mengekspor daftar peminjaman ke folder Documents dengan penanganan exception.
    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If lstPeminjaman.Items.Count = 0 Then
            MessageBox.Show(
                "Belum ada data peminjaman yang dapat diekspor.",
                "Ekspor CSV",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)
            Return
        End If

        Dim penulis As StreamWriter = Nothing
        Dim terjadiKesalahan As Boolean = False
        Dim lokasiFile As String = String.Empty

        Try
            lokasiFile = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "peminjaman.csv")

            penulis = New StreamWriter(lokasiFile, False, New UTF8Encoding(True))
            penulis.WriteLine("Kode Buku;Judul Buku;Kategori;Nama Peminjam;Lama Pinjam (Hari);Tanggal Kembali")

            ' Jumlah baris CSV mengikuti jumlah item yang tampil pada ListBox.
            For indeks As Integer = 0 To lstPeminjaman.Items.Count - 1
                Dim kolom As String() = dataCsv(indeks)
                Dim kolomAman(kolom.Length - 1) As String

                For nomorKolom As Integer = 0 To kolom.Length - 1
                    kolomAman(nomorKolom) = EscapeCsv(kolom(nomorKolom))
                Next

                penulis.WriteLine(String.Join(";", kolomAman))
            Next

            penulis.Flush()

        Catch ex As IOException
            terjadiKesalahan = True
            MessageBox.Show(
                "File tidak dapat ditulis. Jika peminjaman.csv sedang dibuka di Excel, tutup file tersebut lalu klik Ekspor kembali." &
                Environment.NewLine & "Detail: " & ex.Message,
                "Gagal Mengekspor",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        Catch ex As UnauthorizedAccessException
            terjadiKesalahan = True
            MessageBox.Show(
                "Akses ke folder Documents ditolak. Periksa izin tulis akun Windows atau gunakan folder yang dapat diakses, kemudian coba ekspor kembali." &
                Environment.NewLine & "Detail: " & ex.Message,
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        Finally
            If penulis IsNot Nothing Then
                Try
                    penulis.Close()
                Catch ex As IOException
                    terjadiKesalahan = True
                    MessageBox.Show(
                        "File gagal ditutup dengan sempurna. Tutup aplikasi lain yang menggunakan file tersebut, lalu coba ekspor kembali." &
                        Environment.NewLine & "Detail: " & ex.Message,
                        "Gagal Menutup File",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
                Catch ex As UnauthorizedAccessException
                    terjadiKesalahan = True
                    MessageBox.Show(
                        "Akses ditolak ketika menutup file. Periksa izin folder Documents, kemudian coba kembali." &
                        Environment.NewLine & "Detail: " & ex.Message,
                        "Akses Ditolak",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
                End Try
            End If
        End Try

        If Not terjadiKesalahan Then
            MessageBox.Show(
                "Data peminjaman berhasil diekspor ke:" & Environment.NewLine & lokasiFile,
                "Ekspor Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)
        End If
    End Sub

End Class
