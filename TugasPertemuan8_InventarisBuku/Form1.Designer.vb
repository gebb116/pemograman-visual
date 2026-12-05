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

    ' Menginisialisasi seluruh kontrol dan komponen melalui Windows Forms Designer.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblJudulForm = New System.Windows.Forms.Label()
        Me.lblSubjudul = New System.Windows.Forms.Label()
        Me.grpInput = New System.Windows.Forms.GroupBox()
        Me.lblStok = New System.Windows.Forms.Label()
        Me.txtStok = New System.Windows.Forms.TextBox()
        Me.lblTahun = New System.Windows.Forms.Label()
        Me.txtTahun = New System.Windows.Forms.TextBox()
        Me.lblKategori = New System.Windows.Forms.Label()
        Me.cboKategori = New System.Windows.Forms.ComboBox()
        Me.lblPenulis = New System.Windows.Forms.Label()
        Me.txtPenulis = New System.Windows.Forms.TextBox()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.txtJudul = New System.Windows.Forms.TextBox()
        Me.lblKodeBuku = New System.Windows.Forms.Label()
        Me.txtKodeBuku = New System.Windows.Forms.TextBox()
        Me.btnBersihkan = New System.Windows.Forms.Button()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.grpInventaris = New System.Windows.Forms.GroupBox()
        Me.lblTotalStok = New System.Windows.Forms.Label()
        Me.lblJumlah = New System.Windows.Forms.Label()
        Me.dgvBuku = New System.Windows.Forms.DataGridView()
        Me.chkStokHabis = New System.Windows.Forms.CheckBox()
        Me.cboUrut = New System.Windows.Forms.ComboBox()
        Me.lblUrut = New System.Windows.Forms.Label()
        Me.cboFilterKategori = New System.Windows.Forms.ComboBox()
        Me.lblFilterKategori = New System.Windows.Forms.Label()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.lblCari = New System.Windows.Forms.Label()
        Me.lblPetunjuk = New System.Windows.Forms.Label()
        Me.bsBuku = New System.Windows.Forms.BindingSource(Me.components)
        Me.errBuku = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.grpInput.SuspendLayout()
        Me.grpInventaris.SuspendLayout()
        CType(Me.dgvBuku, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bsBuku, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errBuku, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblJudulForm
        '
        Me.lblJudulForm.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudulForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.lblJudulForm.Location = New System.Drawing.Point(24, 17)
        Me.lblJudulForm.Name = "lblJudulForm"
        Me.lblJudulForm.Size = New System.Drawing.Size(1160, 43)
        Me.lblJudulForm.TabIndex = 0
        Me.lblJudulForm.Text = "Inventaris Buku Perpustakaan"
        Me.lblJudulForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSubjudul
        '
        Me.lblSubjudul.AutoSize = True
        Me.lblSubjudul.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblSubjudul.ForeColor = System.Drawing.Color.DimGray
        Me.lblSubjudul.Location = New System.Drawing.Point(28, 63)
        Me.lblSubjudul.Name = "lblSubjudul"
        Me.lblSubjudul.Size = New System.Drawing.Size(298, 17)
        Me.lblSubjudul.TabIndex = 1
        Me.lblSubjudul.Text = "Kelola koleksi, stok, dan pencarian buku perpustakaan"
        '
        'grpInput
        '
        Me.grpInput.Controls.Add(Me.lblStok)
        Me.grpInput.Controls.Add(Me.txtStok)
        Me.grpInput.Controls.Add(Me.lblTahun)
        Me.grpInput.Controls.Add(Me.txtTahun)
        Me.grpInput.Controls.Add(Me.lblKategori)
        Me.grpInput.Controls.Add(Me.cboKategori)
        Me.grpInput.Controls.Add(Me.lblPenulis)
        Me.grpInput.Controls.Add(Me.txtPenulis)
        Me.grpInput.Controls.Add(Me.lblJudul)
        Me.grpInput.Controls.Add(Me.txtJudul)
        Me.grpInput.Controls.Add(Me.lblKodeBuku)
        Me.grpInput.Controls.Add(Me.txtKodeBuku)
        Me.grpInput.Controls.Add(Me.btnBersihkan)
        Me.grpInput.Controls.Add(Me.btnTambah)
        Me.grpInput.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.grpInput.Location = New System.Drawing.Point(24, 105)
        Me.grpInput.Name = "grpInput"
        Me.grpInput.Padding = New System.Windows.Forms.Padding(14, 12, 14, 12)
        Me.grpInput.Size = New System.Drawing.Size(345, 620)
        Me.grpInput.TabIndex = 2
        Me.grpInput.TabStop = False
        Me.grpInput.Text = "Tambah Buku"
        '
        'lblStok
        '
        Me.lblStok.AutoSize = True
        Me.lblStok.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblStok.Location = New System.Drawing.Point(20, 423)
        Me.lblStok.Name = "lblStok"
        Me.lblStok.Size = New System.Drawing.Size(34, 17)
        Me.lblStok.TabIndex = 12
        Me.lblStok.Text = "Stok"
        '
        'txtStok
        '
        Me.txtStok.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtStok.Location = New System.Drawing.Point(20, 447)
        Me.txtStok.Name = "txtStok"
        Me.txtStok.Size = New System.Drawing.Size(300, 25)
        Me.txtStok.TabIndex = 11
        '
        'lblTahun
        '
        Me.lblTahun.AutoSize = True
        Me.lblTahun.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTahun.Location = New System.Drawing.Point(20, 349)
        Me.lblTahun.Name = "lblTahun"
        Me.lblTahun.Size = New System.Drawing.Size(44, 17)
        Me.lblTahun.TabIndex = 10
        Me.lblTahun.Text = "Tahun"
        '
        'txtTahun
        '
        Me.txtTahun.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtTahun.Location = New System.Drawing.Point(20, 373)
        Me.txtTahun.MaxLength = 4
        Me.txtTahun.Name = "txtTahun"
        Me.txtTahun.Size = New System.Drawing.Size(300, 25)
        Me.txtTahun.TabIndex = 9
        '
        'lblKategori
        '
        Me.lblKategori.AutoSize = True
        Me.lblKategori.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKategori.Location = New System.Drawing.Point(20, 275)
        Me.lblKategori.Name = "lblKategori"
        Me.lblKategori.Size = New System.Drawing.Size(57, 17)
        Me.lblKategori.TabIndex = 8
        Me.lblKategori.Text = "Kategori"
        '
        'cboKategori
        '
        Me.cboKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboKategori.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.cboKategori.FormattingEnabled = True
        Me.cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        Me.cboKategori.Location = New System.Drawing.Point(20, 299)
        Me.cboKategori.Name = "cboKategori"
        Me.cboKategori.Size = New System.Drawing.Size(300, 25)
        Me.cboKategori.TabIndex = 7
        '
        'lblPenulis
        '
        Me.lblPenulis.AutoSize = True
        Me.lblPenulis.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblPenulis.Location = New System.Drawing.Point(20, 201)
        Me.lblPenulis.Name = "lblPenulis"
        Me.lblPenulis.Size = New System.Drawing.Size(51, 17)
        Me.lblPenulis.TabIndex = 6
        Me.lblPenulis.Text = "Penulis"
        '
        'txtPenulis
        '
        Me.txtPenulis.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtPenulis.Location = New System.Drawing.Point(20, 225)
        Me.txtPenulis.Name = "txtPenulis"
        Me.txtPenulis.Size = New System.Drawing.Size(300, 25)
        Me.txtPenulis.TabIndex = 5
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJudul.Location = New System.Drawing.Point(20, 127)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(79, 17)
        Me.lblJudul.TabIndex = 4
        Me.lblJudul.Text = "Judul Buku"
        '
        'txtJudul
        '
        Me.txtJudul.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtJudul.Location = New System.Drawing.Point(20, 151)
        Me.txtJudul.Name = "txtJudul"
        Me.txtJudul.Size = New System.Drawing.Size(300, 25)
        Me.txtJudul.TabIndex = 3
        '
        'lblKodeBuku
        '
        Me.lblKodeBuku.AutoSize = True
        Me.lblKodeBuku.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblKodeBuku.Location = New System.Drawing.Point(20, 53)
        Me.lblKodeBuku.Name = "lblKodeBuku"
        Me.lblKodeBuku.Size = New System.Drawing.Size(72, 17)
        Me.lblKodeBuku.TabIndex = 2
        Me.lblKodeBuku.Text = "Kode Buku"
        '
        'txtKodeBuku
        '
        Me.txtKodeBuku.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtKodeBuku.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtKodeBuku.Location = New System.Drawing.Point(20, 77)
        Me.txtKodeBuku.MaxLength = 6
        Me.txtKodeBuku.Name = "txtKodeBuku"
        Me.txtKodeBuku.Size = New System.Drawing.Size(300, 25)
        Me.txtKodeBuku.TabIndex = 1
        '
        'btnBersihkan
        '
        Me.btnBersihkan.CausesValidation = False
        Me.btnBersihkan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnBersihkan.Location = New System.Drawing.Point(178, 520)
        Me.btnBersihkan.Name = "btnBersihkan"
        Me.btnBersihkan.Size = New System.Drawing.Size(142, 43)
        Me.btnBersihkan.TabIndex = 14
        Me.btnBersihkan.Text = "Bersihkan"
        Me.btnBersihkan.UseVisualStyleBackColor = True
        '
        'btnTambah
        '
        Me.btnTambah.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnTambah.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnTambah.ForeColor = System.Drawing.Color.White
        Me.btnTambah.Location = New System.Drawing.Point(20, 520)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(142, 43)
        Me.btnTambah.TabIndex = 13
        Me.btnTambah.Text = "Tambah Buku"
        Me.btnTambah.UseVisualStyleBackColor = False
        '
        'grpInventaris
        '
        Me.grpInventaris.Controls.Add(Me.lblTotalStok)
        Me.grpInventaris.Controls.Add(Me.lblJumlah)
        Me.grpInventaris.Controls.Add(Me.dgvBuku)
        Me.grpInventaris.Controls.Add(Me.chkStokHabis)
        Me.grpInventaris.Controls.Add(Me.cboUrut)
        Me.grpInventaris.Controls.Add(Me.lblUrut)
        Me.grpInventaris.Controls.Add(Me.cboFilterKategori)
        Me.grpInventaris.Controls.Add(Me.lblFilterKategori)
        Me.grpInventaris.Controls.Add(Me.txtCari)
        Me.grpInventaris.Controls.Add(Me.lblCari)
        Me.grpInventaris.Controls.Add(Me.lblPetunjuk)
        Me.grpInventaris.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.grpInventaris.Location = New System.Drawing.Point(389, 105)
        Me.grpInventaris.Name = "grpInventaris"
        Me.grpInventaris.Padding = New System.Windows.Forms.Padding(14, 12, 14, 12)
        Me.grpInventaris.Size = New System.Drawing.Size(865, 620)
        Me.grpInventaris.TabIndex = 3
        Me.grpInventaris.TabStop = False
        Me.grpInventaris.Text = "Daftar Inventaris"
        '
        'lblTotalStok
        '
        Me.lblTotalStok.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotalStok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.lblTotalStok.Location = New System.Drawing.Point(600, 560)
        Me.lblTotalStok.Name = "lblTotalStok"
        Me.lblTotalStok.Size = New System.Drawing.Size(230, 28)
        Me.lblTotalStok.TabIndex = 10
        Me.lblTotalStok.Text = "Total stok: 0"
        Me.lblTotalStok.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblJumlah
        '
        Me.lblJumlah.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblJumlah.ForeColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.lblJumlah.Location = New System.Drawing.Point(20, 560)
        Me.lblJumlah.Name = "lblJumlah"
        Me.lblJumlah.Size = New System.Drawing.Size(450, 28)
        Me.lblJumlah.TabIndex = 9
        Me.lblJumlah.Text = "Menampilkan 0 dari 0 buku"
        Me.lblJumlah.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dgvBuku
        '
        Me.dgvBuku.AllowUserToAddRows = False
        Me.dgvBuku.AllowUserToDeleteRows = False
        Me.dgvBuku.AllowUserToResizeRows = False
        Me.dgvBuku.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBuku.BackgroundColor = System.Drawing.Color.White
        Me.dgvBuku.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvBuku.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBuku.Location = New System.Drawing.Point(20, 145)
        Me.dgvBuku.MultiSelect = False
        Me.dgvBuku.Name = "dgvBuku"
        Me.dgvBuku.ReadOnly = True
        Me.dgvBuku.RowHeadersVisible = False
        Me.dgvBuku.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBuku.Size = New System.Drawing.Size(825, 395)
        Me.dgvBuku.TabIndex = 8
        '
        'chkStokHabis
        '
        Me.chkStokHabis.AutoSize = True
        Me.chkStokHabis.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.chkStokHabis.Location = New System.Drawing.Point(20, 112)
        Me.chkStokHabis.Name = "chkStokHabis"
        Me.chkStokHabis.Size = New System.Drawing.Size(112, 19)
        Me.chkStokHabis.TabIndex = 7
        Me.chkStokHabis.Text = "Hanya stok habis"
        Me.chkStokHabis.UseVisualStyleBackColor = True
        '
        'cboUrut
        '
        Me.cboUrut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUrut.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.cboUrut.FormattingEnabled = True
        Me.cboUrut.Items.AddRange(New Object() {"Urutan awal", "Judul A-Z", "Tahun terbaru", "Stok terbanyak"})
        Me.cboUrut.Location = New System.Drawing.Point(600, 70)
        Me.cboUrut.Name = "cboUrut"
        Me.cboUrut.Size = New System.Drawing.Size(245, 23)
        Me.cboUrut.TabIndex = 6
        '
        'lblUrut
        '
        Me.lblUrut.AutoSize = True
        Me.lblUrut.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblUrut.Location = New System.Drawing.Point(600, 45)
        Me.lblUrut.Name = "lblUrut"
        Me.lblUrut.Size = New System.Drawing.Size(83, 15)
        Me.lblUrut.TabIndex = 5
        Me.lblUrut.Text = "Urutkan buku"
        '
        'cboFilterKategori
        '
        Me.cboFilterKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterKategori.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.cboFilterKategori.FormattingEnabled = True
        Me.cboFilterKategori.Items.AddRange(New Object() {"Semua", "Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        Me.cboFilterKategori.Location = New System.Drawing.Point(385, 70)
        Me.cboFilterKategori.Name = "cboFilterKategori"
        Me.cboFilterKategori.Size = New System.Drawing.Size(195, 23)
        Me.cboFilterKategori.TabIndex = 4
        '
        'lblFilterKategori
        '
        Me.lblFilterKategori.AutoSize = True
        Me.lblFilterKategori.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblFilterKategori.Location = New System.Drawing.Point(385, 45)
        Me.lblFilterKategori.Name = "lblFilterKategori"
        Me.lblFilterKategori.Size = New System.Drawing.Size(94, 15)
        Me.lblFilterKategori.TabIndex = 3
        Me.lblFilterKategori.Text = "Filter kategori"
        '
        'txtCari
        '
        Me.txtCari.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtCari.Location = New System.Drawing.Point(20, 70)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.PlaceholderText = "Ketik judul atau penulis..."
        Me.txtCari.Size = New System.Drawing.Size(345, 24)
        Me.txtCari.TabIndex = 2
        '
        'lblCari
        '
        Me.lblCari.AutoSize = True
        Me.lblCari.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblCari.Location = New System.Drawing.Point(20, 45)
        Me.lblCari.Name = "lblCari"
        Me.lblCari.Size = New System.Drawing.Size(108, 15)
        Me.lblCari.TabIndex = 1
        Me.lblCari.Text = "Cari judul/penulis"
        '
        'lblPetunjuk
        '
        Me.lblPetunjuk.AutoSize = True
        Me.lblPetunjuk.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblPetunjuk.ForeColor = System.Drawing.Color.DimGray
        Me.lblPetunjuk.Location = New System.Drawing.Point(155, 113)
        Me.lblPetunjuk.Name = "lblPetunjuk"
        Me.lblPetunjuk.Size = New System.Drawing.Size(440, 15)
        Me.lblPetunjuk.TabIndex = 0
        Me.lblPetunjuk.Text = "Pencarian berlaku pada judul atau penulis dan dapat digabung dengan filter kategori."
        '
        'bsBuku
        '
        '
        'errBuku
        '
        Me.errBuku.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.errBuku.ContainerControl = Me
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(251, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1280, 755)
        Me.Controls.Add(Me.grpInventaris)
        Me.Controls.Add(Me.grpInput)
        Me.Controls.Add(Me.lblSubjudul)
        Me.Controls.Add(Me.lblJudulForm)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.MinimumSize = New System.Drawing.Size(1240, 790)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inventaris Buku Perpustakaan"
        Me.grpInput.ResumeLayout(False)
        Me.grpInput.PerformLayout()
        Me.grpInventaris.ResumeLayout(False)
        Me.grpInventaris.PerformLayout()
        CType(Me.dgvBuku, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bsBuku, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errBuku, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblJudulForm As System.Windows.Forms.Label
    Friend WithEvents lblSubjudul As System.Windows.Forms.Label
    Friend WithEvents grpInput As System.Windows.Forms.GroupBox
    Friend WithEvents lblStok As System.Windows.Forms.Label
    Friend WithEvents txtStok As System.Windows.Forms.TextBox
    Friend WithEvents lblTahun As System.Windows.Forms.Label
    Friend WithEvents txtTahun As System.Windows.Forms.TextBox
    Friend WithEvents lblKategori As System.Windows.Forms.Label
    Friend WithEvents cboKategori As System.Windows.Forms.ComboBox
    Friend WithEvents lblPenulis As System.Windows.Forms.Label
    Friend WithEvents txtPenulis As System.Windows.Forms.TextBox
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents txtJudul As System.Windows.Forms.TextBox
    Friend WithEvents lblKodeBuku As System.Windows.Forms.Label
    Friend WithEvents txtKodeBuku As System.Windows.Forms.TextBox
    Friend WithEvents btnBersihkan As System.Windows.Forms.Button
    Friend WithEvents btnTambah As System.Windows.Forms.Button
    Friend WithEvents grpInventaris As System.Windows.Forms.GroupBox
    Friend WithEvents lblTotalStok As System.Windows.Forms.Label
    Friend WithEvents lblJumlah As System.Windows.Forms.Label
    Friend WithEvents dgvBuku As System.Windows.Forms.DataGridView
    Friend WithEvents chkStokHabis As System.Windows.Forms.CheckBox
    Friend WithEvents cboUrut As System.Windows.Forms.ComboBox
    Friend WithEvents lblUrut As System.Windows.Forms.Label
    Friend WithEvents cboFilterKategori As System.Windows.Forms.ComboBox
    Friend WithEvents lblFilterKategori As System.Windows.Forms.Label
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents lblCari As System.Windows.Forms.Label
    Friend WithEvents lblPetunjuk As System.Windows.Forms.Label
    Friend WithEvents bsBuku As System.Windows.Forms.BindingSource
    Friend WithEvents errBuku As System.Windows.Forms.ErrorProvider

End Class
