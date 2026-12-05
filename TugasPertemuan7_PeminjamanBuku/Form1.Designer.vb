<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    ' Membersihkan komponen yang digunakan oleh form.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    ' Menginisialisasi seluruh kontrol form melalui Windows Forms Designer.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblJudulForm = New System.Windows.Forms.Label()
        Me.lblSubjudul = New System.Windows.Forms.Label()
        Me.grpInput = New System.Windows.Forms.GroupBox()
        Me.lblPetunjuk = New System.Windows.Forms.Label()
        Me.btnBersihkan = New System.Windows.Forms.Button()
        Me.btnPinjam = New System.Windows.Forms.Button()
        Me.txtLamaPinjam = New System.Windows.Forms.TextBox()
        Me.lblLamaPinjam = New System.Windows.Forms.Label()
        Me.txtNamaPeminjam = New System.Windows.Forms.TextBox()
        Me.lblNamaPeminjam = New System.Windows.Forms.Label()
        Me.cboKategori = New System.Windows.Forms.ComboBox()
        Me.lblKategori = New System.Windows.Forms.Label()
        Me.txtJudul = New System.Windows.Forms.TextBox()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.txtKodeBuku = New System.Windows.Forms.TextBox()
        Me.lblKodeBuku = New System.Windows.Forms.Label()
        Me.grpDaftar = New System.Windows.Forms.GroupBox()
        Me.lblDaftarInfo = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnEkspor = New System.Windows.Forms.Button()
        Me.lstPeminjaman = New System.Windows.Forms.ListBox()
        Me.errPinjam = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.grpInput.SuspendLayout()
        Me.grpDaftar.SuspendLayout()
        CType(Me.errPinjam, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblJudulForm
        '
        Me.lblJudulForm.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.lblJudulForm.Location = New System.Drawing.Point(24, 18)
        Me.lblJudulForm.Name = "lblJudulForm"
        Me.lblJudulForm.Size = New System.Drawing.Size(1068, 43)
        Me.lblJudulForm.TabIndex = 0
        Me.lblJudulForm.Text = "Peminjaman Buku"
        Me.lblJudulForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSubjudul
        '
        Me.lblSubjudul.AutoSize = True
        Me.lblSubjudul.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblSubjudul.ForeColor = System.Drawing.Color.DimGray
        Me.lblSubjudul.Location = New System.Drawing.Point(28, 63)
        Me.lblSubjudul.Name = "lblSubjudul"
        Me.lblSubjudul.Size = New System.Drawing.Size(322, 17)
        Me.lblSubjudul.TabIndex = 1
        Me.lblSubjudul.Text = "Form pencatatan peminjaman perpustakaan program studi"
        '
        'grpInput
        '
        Me.grpInput.Controls.Add(Me.lblPetunjuk)
        Me.grpInput.Controls.Add(Me.btnBersihkan)
        Me.grpInput.Controls.Add(Me.btnPinjam)
        Me.grpInput.Controls.Add(Me.txtLamaPinjam)
        Me.grpInput.Controls.Add(Me.lblLamaPinjam)
        Me.grpInput.Controls.Add(Me.txtNamaPeminjam)
        Me.grpInput.Controls.Add(Me.lblNamaPeminjam)
        Me.grpInput.Controls.Add(Me.cboKategori)
        Me.grpInput.Controls.Add(Me.lblKategori)
        Me.grpInput.Controls.Add(Me.txtJudul)
        Me.grpInput.Controls.Add(Me.lblJudul)
        Me.grpInput.Controls.Add(Me.txtKodeBuku)
        Me.grpInput.Controls.Add(Me.lblKodeBuku)
        Me.grpInput.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.grpInput.Location = New System.Drawing.Point(24, 101)
        Me.grpInput.Name = "grpInput"
        Me.grpInput.Padding = New System.Windows.Forms.Padding(14, 12, 14, 12)
        Me.grpInput.Size = New System.Drawing.Size(420, 548)
        Me.grpInput.TabIndex = 2
        Me.grpInput.TabStop = False
        Me.grpInput.Text = "Data Peminjaman"
        '
        'lblPetunjuk
        '
        Me.lblPetunjuk.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblPetunjuk.ForeColor = System.Drawing.Color.DimGray
        Me.lblPetunjuk.Location = New System.Drawing.Point(22, 479)
        Me.lblPetunjuk.Name = "lblPetunjuk"
        Me.lblPetunjuk.Size = New System.Drawing.Size(370, 42)
        Me.lblPetunjuk.TabIndex = 12
        Me.lblPetunjuk.Text = "Petunjuk: kode buku menggunakan format BK diikuti 4 angka. Lama pinjam maksimal 14 hari."
        '
        'btnBersihkan
        '
        Me.btnBersihkan.CausesValidation = False
        Me.btnBersihkan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnBersihkan.Location = New System.Drawing.Point(218, 414)
        Me.btnBersihkan.Name = "btnBersihkan"
        Me.btnBersihkan.Size = New System.Drawing.Size(174, 43)
        Me.btnBersihkan.TabIndex = 11
        Me.btnBersihkan.Text = "Bersihkan"
        Me.btnBersihkan.UseVisualStyleBackColor = True
        '
        'btnPinjam
        '
        Me.btnPinjam.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnPinjam.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnPinjam.ForeColor = System.Drawing.Color.White
        Me.btnPinjam.Location = New System.Drawing.Point(22, 414)
        Me.btnPinjam.Name = "btnPinjam"
        Me.btnPinjam.Size = New System.Drawing.Size(174, 43)
        Me.btnPinjam.TabIndex = 10
        Me.btnPinjam.Text = "Pinjam Buku"
        Me.btnPinjam.UseVisualStyleBackColor = False
        '
        'txtLamaPinjam
        '
        Me.txtLamaPinjam.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtLamaPinjam.Location = New System.Drawing.Point(22, 365)
        Me.txtLamaPinjam.Name = "txtLamaPinjam"
        Me.txtLamaPinjam.Size = New System.Drawing.Size(370, 25)
        Me.txtLamaPinjam.TabIndex = 9
        '
        'lblLamaPinjam
        '
        Me.lblLamaPinjam.AutoSize = True
        Me.lblLamaPinjam.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblLamaPinjam.Location = New System.Drawing.Point(22, 341)
        Me.lblLamaPinjam.Name = "lblLamaPinjam"
        Me.lblLamaPinjam.Size = New System.Drawing.Size(133, 17)
        Me.lblLamaPinjam.TabIndex = 8
        Me.lblLamaPinjam.Text = "Lama Pinjam (hari)"
        '
        'txtNamaPeminjam
        '
        Me.txtNamaPeminjam.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtNamaPeminjam.Location = New System.Drawing.Point(22, 294)
        Me.txtNamaPeminjam.Name = "txtNamaPeminjam"
        Me.txtNamaPeminjam.Size = New System.Drawing.Size(370, 25)
        Me.txtNamaPeminjam.TabIndex = 7
        '
        'lblNamaPeminjam
        '
        Me.lblNamaPeminjam.AutoSize = True
        Me.lblNamaPeminjam.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblNamaPeminjam.Location = New System.Drawing.Point(22, 270)
        Me.lblNamaPeminjam.Name = "lblNamaPeminjam"
        Me.lblNamaPeminjam.Size = New System.Drawing.Size(105, 17)
        Me.lblNamaPeminjam.TabIndex = 6
        Me.lblNamaPeminjam.Text = "Nama Peminjam"
        '
        'cboKategori
        '
        Me.cboKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboKategori.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.cboKategori.FormattingEnabled = True
        Me.cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        Me.cboKategori.Location = New System.Drawing.Point(22, 223)
        Me.cboKategori.Name = "cboKategori"
        Me.cboKategori.Size = New System.Drawing.Size(370, 25)
        Me.cboKategori.TabIndex = 5
        '
        'lblKategori
        '
        Me.lblKategori.AutoSize = True
        Me.lblKategori.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKategori.Location = New System.Drawing.Point(22, 199)
        Me.lblKategori.Name = "lblKategori"
        Me.lblKategori.Size = New System.Drawing.Size(57, 17)
        Me.lblKategori.TabIndex = 4
        Me.lblKategori.Text = "Kategori"
        '
        'txtJudul
        '
        Me.txtJudul.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtJudul.Location = New System.Drawing.Point(22, 152)
        Me.txtJudul.Name = "txtJudul"
        Me.txtJudul.Size = New System.Drawing.Size(370, 25)
        Me.txtJudul.TabIndex = 3
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudul.Location = New System.Drawing.Point(22, 128)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(79, 17)
        Me.lblJudul.TabIndex = 2
        Me.lblJudul.Text = "Judul Buku"
        '
        'txtKodeBuku
        '
        Me.txtKodeBuku.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtKodeBuku.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtKodeBuku.Location = New System.Drawing.Point(22, 81)
        Me.txtKodeBuku.MaxLength = 6
        Me.txtKodeBuku.Name = "txtKodeBuku"
        Me.txtKodeBuku.Size = New System.Drawing.Size(370, 25)
        Me.txtKodeBuku.TabIndex = 1
        '
        'lblKodeBuku
        '
        Me.lblKodeBuku.AutoSize = True
        Me.lblKodeBuku.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKodeBuku.Location = New System.Drawing.Point(22, 57)
        Me.lblKodeBuku.Name = "lblKodeBuku"
        Me.lblKodeBuku.Size = New System.Drawing.Size(72, 17)
        Me.lblKodeBuku.TabIndex = 0
        Me.lblKodeBuku.Text = "Kode Buku"
        '
        'grpDaftar
        '
        Me.grpDaftar.Controls.Add(Me.lblDaftarInfo)
        Me.grpDaftar.Controls.Add(Me.lblStatus)
        Me.grpDaftar.Controls.Add(Me.btnEkspor)
        Me.grpDaftar.Controls.Add(Me.lstPeminjaman)
        Me.grpDaftar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.grpDaftar.Location = New System.Drawing.Point(464, 101)
        Me.grpDaftar.Name = "grpDaftar"
        Me.grpDaftar.Padding = New System.Windows.Forms.Padding(14, 12, 14, 12)
        Me.grpDaftar.Size = New System.Drawing.Size(632, 548)
        Me.grpDaftar.TabIndex = 3
        Me.grpDaftar.TabStop = False
        Me.grpDaftar.Text = "Daftar Peminjaman"
        '
        'lblDaftarInfo
        '
        Me.lblDaftarInfo.AutoSize = True
        Me.lblDaftarInfo.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblDaftarInfo.ForeColor = System.Drawing.Color.DimGray
        Me.lblDaftarInfo.Location = New System.Drawing.Point(20, 38)
        Me.lblDaftarInfo.Name = "lblDaftarInfo"
        Me.lblDaftarInfo.Size = New System.Drawing.Size(251, 15)
        Me.lblDaftarInfo.TabIndex = 3
        Me.lblDaftarInfo.Text = "Data yang berhasil divalidasi akan tampil di sini."
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(220, 474)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(380, 32)
        Me.lblStatus.TabIndex = 2
        Me.lblStatus.Text = "Jumlah peminjaman: 0"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnEkspor
        '
        Me.btnEkspor.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnEkspor.Location = New System.Drawing.Point(20, 468)
        Me.btnEkspor.Name = "btnEkspor"
        Me.btnEkspor.Size = New System.Drawing.Size(180, 43)
        Me.btnEkspor.TabIndex = 1
        Me.btnEkspor.Text = "Ekspor ke CSV"
        Me.btnEkspor.UseVisualStyleBackColor = True
        '
        'lstPeminjaman
        '
        Me.lstPeminjaman.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lstPeminjaman.HorizontalScrollbar = True
        Me.lstPeminjaman.IntegralHeight = False
        Me.lstPeminjaman.ItemHeight = 14
        Me.lstPeminjaman.Location = New System.Drawing.Point(20, 64)
        Me.lstPeminjaman.Name = "lstPeminjaman"
        Me.lstPeminjaman.Size = New System.Drawing.Size(580, 382)
        Me.lstPeminjaman.TabIndex = 0
        '
        'errPinjam
        '
        Me.errPinjam.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errPinjam.ContainerControl = Me
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1120, 680)
        Me.Controls.Add(Me.grpDaftar)
        Me.Controls.Add(Me.grpInput)
        Me.Controls.Add(Me.lblSubjudul)
        Me.Controls.Add(Me.lblJudulForm)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.MinimumSize = New System.Drawing.Size(1136, 719)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Aplikasi Peminjaman Buku"
        Me.grpInput.ResumeLayout(False)
        Me.grpInput.PerformLayout()
        Me.grpDaftar.ResumeLayout(False)
        Me.grpDaftar.PerformLayout()
        CType(Me.errPinjam, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblJudulForm As System.Windows.Forms.Label
    Friend WithEvents lblSubjudul As System.Windows.Forms.Label
    Friend WithEvents grpInput As System.Windows.Forms.GroupBox
    Friend WithEvents lblPetunjuk As System.Windows.Forms.Label
    Friend WithEvents btnBersihkan As System.Windows.Forms.Button
    Friend WithEvents btnPinjam As System.Windows.Forms.Button
    Friend WithEvents txtLamaPinjam As System.Windows.Forms.TextBox
    Friend WithEvents lblLamaPinjam As System.Windows.Forms.Label
    Friend WithEvents txtNamaPeminjam As System.Windows.Forms.TextBox
    Friend WithEvents lblNamaPeminjam As System.Windows.Forms.Label
    Friend WithEvents cboKategori As System.Windows.Forms.ComboBox
    Friend WithEvents lblKategori As System.Windows.Forms.Label
    Friend WithEvents txtJudul As System.Windows.Forms.TextBox
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents txtKodeBuku As System.Windows.Forms.TextBox
    Friend WithEvents lblKodeBuku As System.Windows.Forms.Label
    Friend WithEvents grpDaftar As System.Windows.Forms.GroupBox
    Friend WithEvents lblDaftarInfo As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnEkspor As System.Windows.Forms.Button
    Friend WithEvents lstPeminjaman As System.Windows.Forms.ListBox
    Friend WithEvents errPinjam As System.Windows.Forms.ErrorProvider

End Class
