Public Class Livro
    Public Property Id As Integer
    Public Property Titulo As String
    Public Property Autor As String
    Public Property ISBN As String
    Public Property Editora As String
    Public Property AnoPublicacao As Integer
    Public Property Categoria As String
    Public Property QuantidadeTotal As Integer
    Public Property QuantidadeDisponivel As Integer
    Public Property Localizacao As String
    Public Property Estado As String
    Public Property DataAquisicao As Date?
    Public Property Observacoes As String

    Public Sub New()
        Id = 0
        Titulo = String.Empty
        Autor = String.Empty
        ISBN = String.Empty
        Editora = String.Empty
        AnoPublicacao = DateTime.Now.Year
        Categoria = String.Empty
        QuantidadeTotal = 1
        QuantidadeDisponivel = 1
        Localizacao = String.Empty
        Estado = "Disponivel"
        DataAquisicao = Nothing
        Observacoes = String.Empty
    End Sub

    Public Sub New(id As Integer, titulo As String, autor As String, isbn As String,
                   editora As String, anoPublicacao As Integer, categoria As String,
                   quantidadeTotal As Integer, quantidadeDisponivel As Integer,
                   localizacao As String, estado As String, dataAquisicao As Date?,
                   observacoes As String)
        Me.Id = id
        Me.Titulo = titulo
        Me.Autor = autor
        Me.ISBN = isbn
        Me.Editora = editora
        Me.AnoPublicacao = anoPublicacao
        Me.Categoria = categoria
        Me.QuantidadeTotal = quantidadeTotal
        Me.QuantidadeDisponivel = quantidadeDisponivel
        Me.Localizacao = localizacao
        Me.Estado = estado
        Me.DataAquisicao = dataAquisicao
        Me.Observacoes = observacoes
    End Sub
End Class
