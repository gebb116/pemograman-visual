Option Strict On

' Modul berisi fungsi validasi format kode buku.
Public Module ModulValidasi

    ' Memeriksa apakah kode buku terdiri dari BK dan tepat empat digit angka.
    Public Function KodeBukuValid(kode As String) As Boolean
        If String.IsNullOrWhiteSpace(kode) Then
            Return False
        End If

        Dim kodeBersih As String = kode.Trim().ToUpperInvariant()

        If kodeBersih.Length <> 6 Then
            Return False
        End If

        If Not kodeBersih.StartsWith("BK", StringComparison.Ordinal) Then
            Return False
        End If

        For Each karakter As Char In kodeBersih.Substring(2)
            If karakter < "0"c OrElse karakter > "9"c Then
                Return False
            End If
        Next

        Return True
    End Function

End Module
