Public Class Emprestimo
    Public Property Id As Integer
    Public Property UtilizadorId As Integer
    Public Property LivroId As Integer
    Public Property DataEmprestimo As DateTime
    Public Property DataDevolucaoPrevista As Date
    Public Property DataDevolucaoEfetiva As DateTime?
    Public Property Estado As String
    Public Property Observacoes As String

    Public Property UtilizadorNome As String
    Public Property UtilizadorNumero As String
    Public Property LivroTitulo As String
    Public Property LivroAutor As String
    Public Property LivroISBN As String

    Public Sub New()
        Id = 0
        UtilizadorId = 0
        LivroId = 0
        DataEmprestimo = DateTime.Now
        DataDevolucaoPrevista = DateTime.Now.AddDays(14)
        DataDevolucaoEfetiva = Nothing
        Estado = "Ativo"
        Observacoes = String.Empty

        UtilizadorNome = String.Empty
        UtilizadorNumero = String.Empty
        LivroTitulo = String.Empty
        LivroAutor = String.Empty
        LivroISBN = String.Empty
    End Sub

    Public Sub New(id As Integer, utilizadorId As Integer, livroId As Integer,
                   dataEmprestimo As DateTime, dataDevolucaoPrevista As Date,
                   dataDevolucaoEfetiva As DateTime?, estado As String, observacoes As String)
        Me.Id = id
        Me.UtilizadorId = utilizadorId
        Me.LivroId = livroId
        Me.DataEmprestimo = dataEmprestimo
        Me.DataDevolucaoPrevista = dataDevolucaoPrevista
        Me.DataDevolucaoEfetiva = dataDevolucaoEfetiva
        Me.Estado = estado
        Me.Observacoes = observacoes

        UtilizadorNome = String.Empty
        UtilizadorNumero = String.Empty
        LivroTitulo = String.Empty
        LivroAutor = String.Empty
        LivroISBN = String.Empty
    End Sub

    Public ReadOnly Property DiasRestantes As Integer
        Get
            If Estado = "Ativo" Or Estado = "Atrasado" Then
                Return (DataDevolucaoPrevista - Date.Today).Days
            End If
            Return 0
        End Get
    End Property

    Public ReadOnly Property EstaAtrasado As Boolean
        Get
            Return DiasRestantes < 0 AndAlso (Estado = "Ativo" Or Estado = "Atrasado")
        End Get
    End Property
End Class
