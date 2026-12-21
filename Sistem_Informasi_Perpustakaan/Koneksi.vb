Imports MySql.Data.MySqlClient

Public Class Koneksi

    Private Shared conn As MySqlConnection

    Public Shared Sub BukaKoneksi()
        Try
            If conn Is Nothing Then
                conn = New MySqlConnection("server=localhost;user id=root;password=Malinovka_one123;database=db_perpustakaan")
            End If

            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
        Catch ex As Exception


        End Try

    End Sub

    Public Shared Function GetConnection() As MySqlConnection
        BukaKoneksi()
        Return conn
    End Function

    Public Shared Sub TutupKoneksi()
        If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub
End Class
