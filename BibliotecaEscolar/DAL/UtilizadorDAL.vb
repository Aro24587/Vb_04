Imports MySql.Data.MySqlClient

Public Class UtilizadorDAL

    Public Shared Function ObterTodos() As List(Of Utilizador)
        Dim lista As New List(Of Utilizador)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT * FROM utilizadores ORDER BY nome"
                    Using cmd As New MySqlCommand(sql, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                lista.Add(New Utilizador(
                                    reader.GetInt32("id"),
                                    reader.GetString("nome"),
                                    reader.GetString("email"),
                                    If(reader.IsDBNull(reader.GetOrdinal("telefone")), "", reader.GetString("telefone")),
                                    reader.GetString("tipo_utilizador"),
                                    reader.GetString("numero_identificacao"),
                                    reader.GetDateTime("data_registo"),
                                    reader.GetBoolean("ativo")
                                ))
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao obter utilizadores: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Shared Function ObterPorId(id As Integer) As Utilizador
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT * FROM utilizadores WHERE id = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                Return New Utilizador(
                                    reader.GetInt32("id"),
                                    reader.GetString("nome"),
                                    reader.GetString("email"),
                                    If(reader.IsDBNull(reader.GetOrdinal("telefone")), "", reader.GetString("telefone")),
                                    reader.GetString("tipo_utilizador"),
                                    reader.GetString("numero_identificacao"),
                                    reader.GetDateTime("data_registo"),
                                    reader.GetBoolean("ativo")
                                )
                            End If
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao obter utilizador: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return Nothing
    End Function

    Public Shared Function Pesquisar(termo As String) As List(Of Utilizador)
        Dim lista As New List(Of Utilizador)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT * FROM utilizadores WHERE nome LIKE @termo OR email LIKE @termo OR numero_identificacao LIKE @termo ORDER BY nome"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@termo", "%" & termo & "%")
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                lista.Add(New Utilizador(
                                    reader.GetInt32("id"),
                                    reader.GetString("nome"),
                                    reader.GetString("email"),
                                    If(reader.IsDBNull(reader.GetOrdinal("telefone")), "", reader.GetString("telefone")),
                                    reader.GetString("tipo_utilizador"),
                                    reader.GetString("numero_identificacao"),
                                    reader.GetDateTime("data_registo"),
                                    reader.GetBoolean("ativo")
                                ))
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao pesquisar utilizadores: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return lista
    End Function

    Public Shared Function Inserir(utilizador As Utilizador) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "INSERT INTO utilizadores (nome, email, telefone, tipo_utilizador, numero_identificacao, ativo) " &
                                      "VALUES (@nome, @email, @telefone, @tipo, @numero, @ativo)"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@nome", utilizador.Nome)
                        cmd.Parameters.AddWithValue("@email", utilizador.Email)
                        cmd.Parameters.AddWithValue("@telefone", If(String.IsNullOrEmpty(utilizador.Telefone), DBNull.Value, utilizador.Telefone))
                        cmd.Parameters.AddWithValue("@tipo", utilizador.TipoUtilizador)
                        cmd.Parameters.AddWithValue("@numero", utilizador.NumeroIdentificacao)
                        cmd.Parameters.AddWithValue("@ativo", utilizador.Ativo)
                        Return cmd.ExecuteNonQuery() > 0
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao inserir utilizador: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function Atualizar(utilizador As Utilizador) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "UPDATE utilizadores SET nome = @nome, email = @email, telefone = @telefone, " &
                                      "tipo_utilizador = @tipo, numero_identificacao = @numero, ativo = @ativo WHERE id = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", utilizador.Id)
                        cmd.Parameters.AddWithValue("@nome", utilizador.Nome)
                        cmd.Parameters.AddWithValue("@email", utilizador.Email)
                        cmd.Parameters.AddWithValue("@telefone", If(String.IsNullOrEmpty(utilizador.Telefone), DBNull.Value, utilizador.Telefone))
                        cmd.Parameters.AddWithValue("@tipo", utilizador.TipoUtilizador)
                        cmd.Parameters.AddWithValue("@numero", utilizador.NumeroIdentificacao)
                        cmd.Parameters.AddWithValue("@ativo", utilizador.Ativo)
                        Return cmd.ExecuteNonQuery() > 0
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao atualizar utilizador: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function Excluir(id As Integer) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "DELETE FROM utilizadores WHERE id = @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        Return cmd.ExecuteNonQuery() > 0
                    End Using
                End If
            End Using
        Catch ex As MySqlException When ex.Number = 1451
            MessageBox.Show("Não é possível excluir este utilizador pois possui empréstimos associados.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Erro ao excluir utilizador: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function VerificarEmailExiste(email As String, Optional idExcluir As Integer = 0) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT COUNT(*) FROM utilizadores WHERE email = @email AND id <> @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@email", email)
                        cmd.Parameters.AddWithValue("@id", idExcluir)
                        Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao verificar email: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

    Public Shared Function VerificarNumeroExiste(numero As String, Optional idExcluir As Integer = 0) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    conn.Open()
                    Dim sql As String = "SELECT COUNT(*) FROM utilizadores WHERE numero_identificacao = @numero AND id <> @id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@numero", numero)
                        cmd.Parameters.AddWithValue("@id", idExcluir)
                        Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
                    End Using
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao verificar número de identificação: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False
    End Function

End Class
