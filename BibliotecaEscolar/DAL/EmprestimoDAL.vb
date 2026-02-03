Imports MySql.Data.MySqlClient

Public Class EmprestimoDAL

    Public Shared Function ObterTodos() As List(Of Emprestimo)
        Dim lista As New List(Of Emprestimo)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT e.*, u.nome AS utilizador_nome, u.numero_identificacao AS utilizador_numero, " &
                                      "l.titulo AS livro_titulo, l.autor AS livro_autor, l.isbn AS livro_isbn " &
                                      "FROM emprestimos e " &
                                      "INNER JOIN utilizadores u ON e.utilizador_id = u.id " &
                                      "INNER JOIN livros l ON e.livro_id = l.id " &
                                      "ORDER BY e.data_emprestimo DESC"
                    Using cmd As New MySqlCommand(sql, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                lista.Add(LerEmprestimoDoReader(reader))
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao obter empréstimos: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Shared Function ObterAtivos() As List(Of Emprestimo)
        Dim lista As New List(Of Emprestimo)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT e.*, u.nome AS utilizador_nome, u.numero_identificacao AS utilizador_numero, " &
                                      "l.titulo AS livro_titulo, l.autor AS livro_autor, l.isbn AS livro_isbn " &
                                      "FROM emprestimos e " &
                                      "INNER JOIN utilizadores u ON e.utilizador_id = u.id " &
                                      "INNER JOIN livros l ON e.livro_id = l.id " &
                                      "WHERE e.estado IN ('Ativo', 'Atrasado') " &
                                      "ORDER BY e.data_devolucao_prevista"
                    Using cmd As New MySqlCommand(sql, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                lista.Add(LerEmprestimoDoReader(reader))
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao obter empréstimos ativos: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Shared Function ObterPorUtilizador(utilizadorId As Integer) As List(Of Emprestimo)
        Dim lista As New List(Of Emprestimo)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT e.*, u.nome AS utilizador_nome, u.numero_identificacao AS utilizador_numero, " &
                                      "l.titulo AS livro_titulo, l.autor AS livro_autor, l.isbn AS livro_isbn " &
                                      "FROM emprestimos e " &
                                      "INNER JOIN utilizadores u ON e.utilizador_id = u.id " &
                                      "INNER JOIN livros l ON e.livro_id = l.id " &
                                      "WHERE e.utilizador_id = @utilizadorId " &
                                      "ORDER BY e.data_emprestimo DESC"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@utilizadorId", utilizadorId)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                lista.Add(LerEmprestimoDoReader(reader))
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao obter empréstimos do utilizador: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Shared Function RegistrarEmprestimo(utilizadorId As Integer, livroId As Integer, diasEmprestimo As Integer) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()

                    Dim checkUtilizador As String = "SELECT ativo FROM utilizadores WHERE id = @utilizadorId"
                    Using cmdCheck As New MySqlCommand(checkUtilizador, conn)
                        cmdCheck.Parameters.AddWithValue("@utilizadorId", utilizadorId)
                        Dim ativo = cmdCheck.ExecuteScalar()
                        If ativo Is Nothing OrElse Not Convert.ToBoolean(ativo) Then
                            MessageBox.Show("Utilizador não está ativo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return False
                        End If
                    End Using

                    Dim checkDisponibilidade As String = "SELECT quantidade_disponivel FROM livros WHERE id = @livroId"
                    Dim quantidadeDisponivel As Integer = 0
                    Using cmdCheck As New MySqlCommand(checkDisponibilidade, conn)
                        cmdCheck.Parameters.AddWithValue("@livroId", livroId)
                        Dim result = cmdCheck.ExecuteScalar()
                        If result Is Nothing Then
                            MessageBox.Show("Livro não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return False
                        End If
                        quantidadeDisponivel = Convert.ToInt32(result)
                    End Using

                    If quantidadeDisponivel <= 0 Then
                        MessageBox.Show("Livro não disponível para empréstimo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If

                    Using transaction = conn.BeginTransaction()
                        Try
                            Dim sqlEmprestimo As String = "INSERT INTO emprestimos (utilizador_id, livro_id, data_emprestimo, data_devolucao_prevista, estado) " &
                                                        "VALUES (@utilizadorId, @livroId, NOW(), DATE_ADD(CURDATE(), INTERVAL @dias DAY), 'Ativo')"
                            Using cmd As New MySqlCommand(sqlEmprestimo, conn, transaction)
                                cmd.Parameters.AddWithValue("@utilizadorId", utilizadorId)
                                cmd.Parameters.AddWithValue("@livroId", livroId)
                                cmd.Parameters.AddWithValue("@dias", diasEmprestimo)
                                cmd.ExecuteNonQuery()
                            End Using

                            Dim sqlAtualizarLivro As String = "UPDATE livros SET quantidade_disponivel = quantidade_disponivel - 1, " &
                                                            "estado = CASE WHEN quantidade_disponivel - 1 = 0 THEN 'Emprestado' ELSE estado END " &
                                                            "WHERE id = @livroId"
                            Using cmd As New MySqlCommand(sqlAtualizarLivro, conn, transaction)
                                cmd.Parameters.AddWithValue("@livroId", livroId)
                                cmd.ExecuteNonQuery()
                            End Using

                            transaction.Commit()
                            Return True
                        Catch ex As Exception
                            transaction.Rollback()
                            Throw
                        End Try
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao registrar empréstimo: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function RegistrarDevolucao(emprestimoId As Integer) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()

                    Dim sqlGetInfo As String = "SELECT livro_id, estado FROM emprestimos WHERE id = @id"
                    Dim livroId As Integer = 0
                    Dim estado As String = ""
                    Using cmd As New MySqlCommand(sqlGetInfo, conn)
                        cmd.Parameters.AddWithValue("@id", emprestimoId)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                livroId = reader.GetInt32("livro_id")
                                estado = reader.GetString("estado")
                            Else
                                MessageBox.Show("Empréstimo não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Return False
                            End If
                        End Using
                    End Using

                    If estado <> "Ativo" AndAlso estado <> "Atrasado" Then
                        MessageBox.Show("Este empréstimo já foi devolvido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If

                    Using transaction = conn.BeginTransaction()
                        Try
                            Dim sqlEmprestimo As String = "UPDATE emprestimos SET data_devolucao_efetiva = NOW(), estado = 'Devolvido' WHERE id = @id"
                            Using cmd As New MySqlCommand(sqlEmprestimo, conn, transaction)
                                cmd.Parameters.AddWithValue("@id", emprestimoId)
                                cmd.ExecuteNonQuery()
                            End Using

                            Dim sqlLivro As String = "UPDATE livros SET quantidade_disponivel = quantidade_disponivel + 1, estado = 'Disponivel' WHERE id = @livroId"
                            Using cmd As New MySqlCommand(sqlLivro, conn, transaction)
                                cmd.Parameters.AddWithValue("@livroId", livroId)
                                cmd.ExecuteNonQuery()
                            End Using

                            transaction.Commit()
                            Return True
                        Catch ex As Exception
                            transaction.Rollback()
                            Throw
                        End Try
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao registrar devolução: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function AtualizarEstadosAtrasados() As Integer
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "UPDATE emprestimos SET estado = 'Atrasado' WHERE estado = 'Ativo' AND data_devolucao_prevista < CURDATE()"
                    Using cmd As New MySqlCommand(sql, conn)
                        Return cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao atualizar estados atrasados: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return 0
    End Function

    Private Shared Function LerEmprestimoDoReader(reader As MySqlDataReader) As Emprestimo
        Dim dataDevolucaoEfetiva As DateTime? = Nothing
        If Not reader.IsDBNull(reader.GetOrdinal("data_devolucao_efetiva")) Then
            dataDevolucaoEfetiva = reader.GetDateTime("data_devolucao_efetiva")
        End If

        Dim emprestimo As New Emprestimo(
            reader.GetInt32("id"),
            reader.GetInt32("utilizador_id"),
            reader.GetInt32("livro_id"),
            reader.GetDateTime("data_emprestimo"),
            reader.GetDateTime("data_devolucao_prevista"),
            dataDevolucaoEfetiva,
            reader.GetString("estado"),
            If(reader.IsDBNull(reader.GetOrdinal("observacoes")), "", reader.GetString("observacoes"))
        )

        emprestimo.UtilizadorNome = reader.GetString("utilizador_nome")
        emprestimo.UtilizadorNumero = reader.GetString("utilizador_numero")
        emprestimo.LivroTitulo = reader.GetString("livro_titulo")
        emprestimo.LivroAutor = reader.GetString("livro_autor")
        emprestimo.LivroISBN = If(reader.IsDBNull(reader.GetOrdinal("livro_isbn")), "", reader.GetString("livro_isbn"))

        Return emprestimo
    End Function

End Class
