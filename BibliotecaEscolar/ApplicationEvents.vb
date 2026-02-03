Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication
        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            If Not DatabaseConnection.TestConnection() Then
                MessageBox.Show("Não foi possível conectar à base de dados." & vbCrLf & vbCrLf &
                              "Por favor, verifique:" & vbCrLf &
                              "1. O XAMPP está instalado e em execução" & vbCrLf &
                              "2. O serviço MySQL do XAMPP está ativo" & vbCrLf &
                              "3. O script SQL foi executado (Database/biblioteca_db.sql)" & vbCrLf &
                              "4. As configurações no App.config estão corretas", 
                              "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error)
                e.Cancel = True
            End If
        End Sub
    End Class
End Namespace
