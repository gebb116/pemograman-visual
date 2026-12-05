Option Strict On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports System.Text
Imports System.Windows.Forms

' Form utama untuk mengelola inventaris buku perpustakaan.
Public Class Form1

    ' Menyimpan seluruh data buku di memori menggunakan DataTable.
    Private tabelBuku As DataTable

    ' Menandai proses inisialisasi agar event filter tidak berjalan sebelum data siap.
    Private sedangInisialisasi As Boolean = False

    ' Membuat form dan menginisialisasi kontrol dari Windows Forms Designer.
    Public Sub New()
        InitializeComponent()
    End Sub

    ' Menyiapkan data awal, menghubungkan BindingSource, dan menampilkan ringkasan.
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sedangInisialisasi = True

        BuatDataAwal()

        bsBuku.DataSource = tabelBuku
        dgvBuku.DataSource = bsBuku

        AturKolomGrid()

        cboFilterKategori.SelectedIndex = 0
        cboUrut.SelectedIndex = 0
        chkStokHabis.Checked = False

        sedangInisialisasi = False

        TerapkanFilterDanUrutan()
        PerbaruiRingkasan()
    End Sub

    ' Membuat struktur DataTable dan mengisi sepuluh data buku awal.
    Private Sub BuatDataAwal()
        tabelBuku = New DataTable("InventarisBuku")

        tabelBuku.Columns.Add("KodeBuku", GetType(String))
        tabelBuku.Columns.Add("Judul", GetType(String))
        tabelBuku.Columns.Add("Penulis", GetType(String))
        tabelBuku.Columns.Add("Kategori", GetType(String))
        tabelBuku.Columns.Add("Tahun", GetType(Integer))
        tabelBuku.Columns.Add("Stok", GetType(Integer))

        tabelBuku.Rows.Add("BK0001", "Laskar Pelangi", "Andrea Hirata", "Fiksi", 2005, 8)
        tabelBuku.Rows.Add("BK0002", "Bintang", "Tere Liye", "Fiksi", 2020, 0)
        tabelBuku.Rows.Add("BK0003", "The Hobbit", "J.R.R. Tolkien", "Fiksi", 1937, 4)
        tabelBuku.Rows.Add("BK0004", "Sherlock Holmes", "A. C. Doyle", "Fiksi", 1902, 3)
        tabelBuku.Rows.Add("BK0005", "Sapiens", "Yuval Noah Harari", "Nonfiksi", 2011, 5)
        tabelBuku.Rows.Add("BK0006", "Atomic Habits", "James Clear", "Nonfiksi", 2018, 7)
        tabelBuku.Rows.Add("BK0007", "Kamus Besar Bahasa Indonesia", "Tim Redaksi", "Referensi", 2016, 3)
        tabelBuku.Rows.Add("BK0008", "Ensiklopedia Sains", "Tim Pustaka", "Referensi", 2019, 0)
        tabelBuku.Rows.Add("BK0009", "National Geographic", "Redaksi National Geographic", "Majalah", 2024, 12)
        tabelBuku.Rows.Add("BK0010", "Teknologi Digital", "Tim Media", "Majalah", 2025, 9)
    End Sub

    ' Mengatur judul, lebar, perataan, dan ukuran otomatis kolom DataGridView.
    Private Sub AturKolomGrid()
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        If dgvBuku.Columns.Contains("KodeBuku") Then
            dgvBuku.Columns("KodeBuku").HeaderText = "Kode Buku"
            dgvBuku.Columns("KodeBuku").FillWeight = 75
        End If

        If dgvBuku.Columns.Contains("Judul") Then
            dgvBuku.Columns("Judul").HeaderText = "Judul Buku"
            dgvBuku.Columns("Judul").FillWeight = 165
        End If

        If dgvBuku.Columns.Contains("Penulis") Then
            dgvBuku.Columns("Penulis").HeaderText = "Penulis"
            dgvBuku.Columns("Penulis").FillWeight = 125
        End If

        If dgvBuku.Columns.Contains("Kategori") Then
            dgvBuku.Columns("Kategori").HeaderText = "Kategori"
            dgvBuku.Columns("Kategori").FillWeight = 85
        End If

        If dgvBuku.Columns.Contains("Tahun") Then
            dgvBuku.Columns("Tahun").HeaderText = "Tahun"
            dgvBuku.Columns("Tahun").FillWeight = 60
            dgvBuku.Columns("Tahun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If

        If dgvBuku.Columns.Contains("Stok") Then
            dgvBuku.Columns("Stok").HeaderText = "Stok"
            dgvBuku.Columns("Stok").FillWeight = 55
            dgvBuku.Columns("Stok").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If
    End Sub

    ' Memeriksa seluruh isian sekaligus dan menandai semua kesalahan dengan ErrorProvider.
    Private Function ValidasiInput() As Boolean
        Dim semuaValid As Boolean = True
        errBuku.Clear()

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()

        If kode.Length = 0 Then
            errBuku.SetError(txtKodeBuku, "Kode buku wajib diisi.")
            semuaValid = False
        ElseIf Not KodeBukuValid(kode) Then
            errBuku.SetError(txtKodeBuku, "Format kode harus BK diikuti 4 digit, contoh BK0011.")
            semuaValid = False
        ElseIf KodeSudahAda(kode) Then
            errBuku.SetError(txtKodeBuku, "Kode buku sudah terdaftar di inventaris.")
            semuaValid = False
        End If

        If String.IsNullOrWhiteSpace(txtJudul.Text) Then
            errBuku.SetError(txtJudul, "Judul buku wajib diisi.")
            semuaValid = False
        End If

        If String.IsNullOrWhiteSpace(txtPenulis.Text) Then
            errBuku.SetError(txtPenulis, "Nama penulis wajib diisi.")
            semuaValid = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errBuku.SetError(cboKategori, "Silakan pilih kategori buku.")
            semuaValid = False
        End If

        Dim tahun As Integer
        If Not Integer.TryParse(txtTahun.Text.Trim(), tahun) Then
            errBuku.SetError(txtTahun, "Tahun harus berupa bilangan bulat.")
            semuaValid = False
        ElseIf tahun < 1900 OrElse tahun > Date.Today.Year Then
            errBuku.SetError(txtTahun, "Tahun harus antara 1900 sampai tahun ini.")
            semuaValid = False
        End If

        Dim stok As Integer
        If Not Integer.TryParse(txtStok.Text.Trim(), stok) Then
            errBuku.SetError(txtStok, "Stok harus berupa bilangan bulat.")
            semuaValid = False
        ElseIf stok < 0 Then
            errBuku.SetError(txtStok, "Stok tidak boleh kurang dari 0.")
            semuaValid = False
        End If

        Return semuaValid
    End Function

    ' Memeriksa keunikan kode buku dengan menelusuri seluruh baris DataTable.
    Private Function KodeSudahAda(kode As String) As Boolean
        For Each baris As DataRow In tabelBuku.Rows
            If baris.RowState <> DataRowState.Deleted Then
                Dim kodeTersimpan As String = baris("KodeBuku").ToString()
                If String.Equals(kodeTersimpan, kode, StringComparison.OrdinalIgnoreCase) Then
                    Return True
                End If
            End If
        Next

        Return False
    End Function

    ' Menambahkan buku baru ke DataTable jika seluruh isian sudah valid.
    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidasiInput() Then
            Return
        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim judul As String = txtJudul.Text.Trim()
        Dim penulis As String = txtPenulis.Text.Trim()
        Dim kategori As String = cboKategori.SelectedItem.ToString()

        Dim tahun As Integer
        Dim stok As Integer
        Integer.TryParse(txtTahun.Text.Trim(), tahun)
        Integer.TryParse(txtStok.Text.Trim(), stok)

        tabelBuku.Rows.Add(kode, judul, penulis, kategori, tahun, stok)

        ' Menghapus filter sementara agar buku yang baru ditambahkan langsung terlihat.
        sedangInisialisasi = True
        txtCari.Clear()
        cboFilterKategori.SelectedIndex = 0
        cboUrut.SelectedIndex = 0
        chkStokHabis.Checked = False
        sedangInisialisasi = False

        TerapkanFilterDanUrutan()
        PerbaruiRingkasan()

        If dgvBuku.Rows.Count > 0 Then
            dgvBuku.FirstDisplayedScrollingRowIndex = dgvBuku.Rows.Count - 1
        End If

        BersihkanIsian()
    End Sub

    ' Mengosongkan seluruh isian buku dan menghapus ikon ErrorProvider.
    Private Sub BersihkanIsian()
        txtKodeBuku.Clear()
        txtJudul.Clear()
        txtPenulis.Clear()
        cboKategori.SelectedIndex = -1
        txtTahun.Clear()
        txtStok.Clear()
        errBuku.Clear()
        txtKodeBuku.Focus()
    End Sub

    ' Menjalankan pembersihan isian ketika tombol Bersihkan ditekan.
    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click
        BersihkanIsian()
    End Sub

    ' Mengamankan karakter khusus agar teks pencarian aman digunakan dalam ekspresi DataView.
    Private Function AmankanTeksFilter(teks As String) As String
        Dim hasil As New StringBuilder()

        For Each karakter As Char In teks
            Select Case karakter
                Case "'"c
                    hasil.Append("''")
                Case "%"c
                    hasil.Append("[%]")
                Case "*"c
                    hasil.Append("[*]")
                Case "["c
                    hasil.Append("[[]")
                Case "]"c
                    hasil.Append("[]]")
                Case Else
                    hasil.Append(karakter)
            End Select
        Next

        Return hasil.ToString()
    End Function

    ' Menggabungkan filter pencarian, kategori, dan stok habis pada BindingSource.
    Private Sub TerapkanFilterDanUrutan()
        If tabelBuku Is Nothing OrElse bsBuku.DataSource Is Nothing Then
            Return
        End If

        Dim bagianFilter As New List(Of String)()
        Dim kataCari As String = txtCari.Text.Trim()

        If kataCari.Length > 0 Then
            Dim kataAman As String = AmankanTeksFilter(kataCari)
            bagianFilter.Add("(Judul LIKE '%" & kataAman & "%' OR Penulis LIKE '%" & kataAman & "%')")
        End If

        If cboFilterKategori.SelectedIndex > 0 Then
            Dim kategori As String = cboFilterKategori.SelectedItem.ToString().Replace("'", "''")
            bagianFilter.Add("Kategori = '" & kategori & "'")
        End If

        If chkStokHabis.Checked Then
            bagianFilter.Add("Stok = 0")
        End If

        bsBuku.Filter = String.Join(" AND ", bagianFilter)

        Select Case cboUrut.SelectedIndex
            Case 1
                bsBuku.Sort = "Judul ASC"
            Case 2
                bsBuku.Sort = "Tahun DESC"
            Case 3
                bsBuku.Sort = "Stok DESC"
            Case Else
                bsBuku.Sort = String.Empty
        End Select

        PerbaruiRingkasan()
    End Sub

    ' Memperbarui jumlah buku yang tampil dan total stok berdasarkan baris DataGridView.
    Private Sub PerbaruiRingkasan()
        If tabelBuku Is Nothing OrElse Not dgvBuku.Columns.Contains("Stok") Then
            Return
        End If

        Dim totalStok As Integer = 0
        Dim jumlahTampil As Integer = 0

        For Each baris As DataGridViewRow In dgvBuku.Rows
            If Not baris.IsNewRow Then
                jumlahTampil += 1

                Dim nilaiStok As String =
                    Convert.ToString(baris.Cells("Stok").Value, CultureInfo.InvariantCulture)

                Dim stokBaris As Integer
                If Integer.TryParse(nilaiStok, stokBaris) Then
                    totalStok += stokBaris
                End If
            End If
        Next

        lblJumlah.Text = $"Menampilkan {jumlahTampil} dari {tabelBuku.Rows.Count} buku"
        lblTotalStok.Text = $"Total stok: {totalStok}"
    End Sub

    ' Menerapkan ulang filter ketika kata pencarian berubah.
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        If Not sedangInisialisasi Then
            TerapkanFilterDanUrutan()
        End If
    End Sub

    ' Menerapkan ulang filter ketika kategori pencarian berubah.
    Private Sub cboFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged
        If Not sedangInisialisasi Then
            TerapkanFilterDanUrutan()
        End If
    End Sub

    ' Menerapkan ulang urutan ketika pilihan pengurutan berubah.
    Private Sub cboUrut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboUrut.SelectedIndexChanged
        If Not sedangInisialisasi Then
            TerapkanFilterDanUrutan()
        End If
    End Sub

    ' Menambahkan atau menghapus syarat stok habis dari filter aktif.
    Private Sub chkStokHabis_CheckedChanged(sender As Object, e As EventArgs) Handles chkStokHabis.CheckedChanged
        If Not sedangInisialisasi Then
            TerapkanFilterDanUrutan()
        End If
    End Sub

End Class
