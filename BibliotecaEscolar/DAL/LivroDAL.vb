Imports MySql.Data.MySqlClient

Public Class LivroDAL

    Public Shared Function ObterTodos() As List(Of Livro)
        Dim lista As New List(Of Livro)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT * FROM livros ORDER BY titulo"
                    Using cmd As New MySqlCommand(sql, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                lista.Add(LerLivroDoReader(reader))
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao obter livros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Shared Function ObterPorId(id As Integer) As Livro
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT * FROM livros WHERE id = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                Return LerLivroDoReader(reader)
                            End If
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao obter livro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return Nothing
    End Function

    Public Shared Function Pesquisar(termo As String) As List(Of Livro)
        Dim lista As New List(Of Livro)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT * FROM livros WHERE titulo LIKE @termo OR autor LIKE @termo OR isbn LIKE @termo OR categoria LIKE @termo ORDER BY titulo"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@termo", "%" & termo & "%")
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                lista.Add(LerLivroDoReader(reader))
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao pesquisar livros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Shared Function ObterDisponiveis() As List(Of Livro)
        Dim lista As New List(Of Livro)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT * FROM livros WHERE quantidade_disponivel > 0 ORDER BY titulo"
                    Using cmd As New MySqlCommand(sql, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                lista.Add(LerLivroDoReader(reader))
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao obter livros disponíveis: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Shared Function Inserir(livro As Livro) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "INSERT INTO livros (titulo, autor, isbn, editora, ano_publicacao, categoria, " &
                                      "quantidade_total, quantidade_disponivel, localizacao, estado, data_aquisicao, observacoes) " &
                                      "VALUES (@titulo, @autor, @isbn, @editora, @ano, @categoria, @qtd_total, @qtd_disp, " &
                                      "@localizacao, @estado, @data_aquisicao, @observacoes)"
                    Using cmd As New MySqlCommand(sql, conn)
                        AdicionarParametrosLivro(cmd, livro)
                        Return cmd.ExecuteNonQuery() > 0
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao inserir livro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function Atualizar(livro As Livro) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "UPDATE livros SET titulo = @titulo, autor = @autor, isbn = @isbn, editora = @editora, " &
                                      "ano_publicacao = @ano, categoria = @categoria, quantidade_total = @qtd_total, " &
                                      "quantidade_disponivel = @qtd_disp, localizacao = @localizacao, estado = @estado, " &
                                      "data_aquisicao = @data_aquisicao, observacoes = @observacoes WHERE id = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", livro.Id)
                        AdicionarParametrosLivro(cmd, livro)
                        Return cmd.ExecuteNonQuery() > 0
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao atualizar livro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function Excluir(id As Integer) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "DELETE FROM livros WHERE id = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        Return cmd.ExecuteNonQuery() > 0
                    End Using
                End If
            End Using
        Catch ex As MySqlException When ex.Number = 1451
            MessageBox.Show("Não é possível excluir este livro pois possui empréstimos associados.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Erro ao excluir livro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function VerificarISBNExiste(isbn As String, Optional idExcluir As Integer = 0) As Boolean
        If String.IsNullOrWhiteSpace(isbn) Then Return False
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT COUNT(*) FROM livros WHERE isbn = @isbn AND id <> @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@isbn", isbn)
                        cmd.Parameters.AddWithValue("@id", idExcluir)
                        Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao verificar ISBN: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Private Shared Function LerLivroDoReader(reader As MySqlDataReader) As Livro
        Dim dataAquisicao As Date? = Nothing
        If Not reader.IsDBNull(reader.GetOrdinal("data_aquisicao")) Then
            dataAquisicao = reader.GetDateTime("data_aquisicao")
        End If

        Return New Livro(
            reader.GetInt32("id"),
            reader.GetString("titulo"),
            reader.GetString("autor"),
            If(reader.IsDBNull(reader.GetOrdinal("isbn")), "", reader.GetString("isbn")),
            If(reader.IsDBNull(reader.GetOrdinal("editora")), "", reader.GetString("editora")),
            If(reader.IsDBNull(reader.GetOrdinal("ano_publicacao")), 0, reader.GetInt32("ano_publicacao")),
            If(reader.IsDBNull(reader.GetOrdinal("categoria")), "", reader.GetString("categoria")),
            reader.GetInt32("quantidade_total"),
            reader.GetInt32("quantidade_disponivel"),
            If(reader.IsDBNull(reader.GetOrdinal("localizacao")), "", reader.GetString("localizacao")),
            reader.GetString("estado"),
            dataAquisicao,
            If(reader.IsDBNull(reader.GetOrdinal("observacoes")), "", reader.GetString("observacoes"))
        )
    End Function

    Private Shared Sub AdicionarParametrosLivro(cmd As MySqlCommand, livro As Livro)
        cmd.Parameters.AddWithValue("@titulo", livro.Titulo)
        cmd.Parameters.AddWithValue("@autor", livro.Autor)
        cmd.Parameters.AddWithValue("@isbn", If(String.IsNullOrEmpty(livro.ISBN), DBNull.Value, livro.ISBN))
        cmd.Parameters.AddWithValue("@editora", If(String.IsNullOrEmpty(livro.Editora), DBNull.Value, livro.Editora))
        cmd.Parameters.AddWithValue("@ano", If(livro.AnoPublicacao = 0, DBNull.Value, livro.AnoPublicacao))
        cmd.Parameters.AddWithValue("@categoria", If(String.IsNullOrEmpty(livro.Categoria), DBNull.Value, livro.Categoria))
        cmd.Parameters.AddWithValue("@qtd_total", livro.QuantidadeTotal)
        cmd.Parameters.AddWithValue("@qtd_disp", livro.QuantidadeDisponivel)
        cmd.Parameters.AddWithValue("@localizacao", If(String.IsNullOrEmpty(livro.Localizacao), DBNull.Value, livro.Localizacao))
        cmd.Parameters.AddWithValue("@estado", livro.Estado)
        cmd.Parameters.AddWithValue("@data_aquisicao", If(livro.DataAquisicao.HasValue, livro.DataAquisicao.Value, DBNull.Value))
        cmd.Parameters.AddWithValue("@observacoes", If(String.IsNullOrEmpty(livro.Observacoes), DBNull.Value, livro.Observacoes))
    End Sub

End Class
