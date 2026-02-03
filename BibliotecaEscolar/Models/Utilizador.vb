Public Class Utilizador
    Public Property Id As Integer
    Public Property Nome As String
    Public Property Email As String
    Public Property Telefone As String
    Public Property TipoUtilizador As String
    Public Property NumeroIdentificacao As String
    Public Property DataRegisto As DateTime
    Public Property Ativo As Boolean

    Public Sub New()
        Id = 0
        Nome = String.Empty
        Email = String.Empty
        Telefone = String.Empty
        TipoUtilizador = "Aluno"
        NumeroIdentificacao = String.Empty
        DataRegisto = DateTime.Now
        Ativo = True
    End Sub

    Public Sub New(id As Integer, nome As String, email As String, telefone As String, 
                   tipoUtilizador As String, numeroIdentificacao As String, 
                   dataRegisto As DateTime, ativo As Boolean)
        Me.Id = id
        Me.Nome = nome
        Me.Email = email
        Me.Telefone = telefone
        Me.TipoUtilizador = tipoUtilizador
        Me.NumeroIdentificacao = numeroIdentificacao
        Me.DataRegisto = dataRegisto
        Me.Ativo = ativo
    End Sub
End Class
