
Option Strict On

Imports System
Imports System.Windows.Forms

' Modul utama untuk menjalankan aplikasi Windows Forms.
Friend Module Program

    ' Menjalankan aplikasi dan menampilkan Form1 sebagai form utama.
    <STAThread>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New Form1())
    End Sub

End Module
