Imports System.Configuration
Imports MySql.Data.MySqlClient

Public Class DatabaseConnection
    Private Shared connectionString As String = ConfigurationManager.ConnectionStrings("BibliotecaDB").ConnectionString

    Public Shared Function GetConnection() As MySqlConnection
        Try
            Dim conn As New MySqlConnection(connectionString)
            Return conn
        Catch ex As Exception
            MessageBox.Show("Erro ao conectar à base de dados: " & ex.Message & vbCrLf & vbCrLf & 
                          "Verifique se:" & vbCrLf & 
                          "1. O XAMPP está em execução" & vbCrLf & 
                          "2. O serviço MySQL está ativo" & vbCrLf & 
                          "3. A base de dados 'biblioteca_db' foi criada" & vbCrLf & 
                          "4. As credenciais no App.config estão corretas", 
                          "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Shared Function TestConnection() As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    conn.Close()
                    Return True
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Falha ao testar conexão: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function
End Class
