Public Class FrmLivros

    Private livroSelecionado As Livro = Nothing

    Private Sub FrmLivros_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarDataGridView()
        CarregarLivros()
        LimparCampos()
    End Sub

    Private Sub ConfigurarDataGridView()
        dgvLivros.AutoGenerateColumns = False
        dgvLivros.AllowUserToAddRows = False
        dgvLivros.AllowUserToDeleteRows = False
        dgvLivros.ReadOnly = True
        dgvLivros.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLivros.MultiSelect = False

        dgvLivros.Columns.Clear()
        dgvLivros.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Id", .HeaderText = "ID", .Width = 50})
        dgvLivros.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Titulo", .HeaderText = "Título", .Width = 250})
        dgvLivros.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Autor", .HeaderText = "Autor", .Width = 180})
        dgvLivros.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Categoria", .HeaderText = "Categoria", .Width = 120})
        dgvLivros.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "QuantidadeTotal", .HeaderText = "Qtd Total", .Width = 80})
        dgvLivros.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "QuantidadeDisponivel", .HeaderText = "Disponível", .Width = 90})
        dgvLivros.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Estado", .HeaderText = "Estado", .Width = 100})
    End Sub

    Private Sub CarregarLivros()
        Try
            Dim lista As List(Of Livro) = LivroDAL.ObterTodos()
            dgvLivros.DataSource = lista
            lblTotal.Text = $"Total: {lista.Count} livros"
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar livros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvLivros_SelectionChanged(sender As Object, e As EventArgs) Handles dgvLivros.SelectionChanged
        If dgvLivros.SelectedRows.Count > 0 Then
            livroSelecionado = CType(dgvLivros.SelectedRows(0).DataBoundItem, Livro)
            PreencherCampos()
        End If
    End Sub

    Private Sub PreencherCampos()
        If livroSelecionado IsNot Nothing Then
            txtTitulo.Text = livroSelecionado.Titulo
            txtAutor.Text = livroSelecionado.Autor
            txtISBN.Text = livroSelecionado.ISBN
            txtEditora.Text = livroSelecionado.Editora
            If livroSelecionado.AnoPublicacao > 0 Then
                txtAno.Text = livroSelecionado.AnoPublicacao.ToString()
            Else
                txtAno.Clear()
            End If
            txtCategoria.Text = livroSelecionado.Categoria
            numQuantidadeTotal.Value = livroSelecionado.QuantidadeTotal
            numQuantidadeDisponivel.Value = livroSelecionado.QuantidadeDisponivel
            txtLocalizacao.Text = livroSelecionado.Localizacao
            cboEstado.SelectedItem = livroSelecionado.Estado
            If livroSelecionado.DataAquisicao.HasValue Then
                dtpDataAquisicao.Value = livroSelecionado.DataAquisicao.Value
                dtpDataAquisicao.Checked = True
            Else
                dtpDataAquisicao.Checked = False
            End If
            txtObservacoes.Text = livroSelecionado.Observacoes
        End If
    End Sub

    Private Sub LimparCampos()
        livroSelecionado = Nothing
        txtTitulo.Clear()
        txtAutor.Clear()
        txtISBN.Clear()
        txtEditora.Clear()
        txtAno.Clear()
        txtCategoria.Clear()
        numQuantidadeTotal.Value = 1
        numQuantidadeDisponivel.Value = 1
        txtLocalizacao.Clear()
        cboEstado.SelectedIndex = 0
        dtpDataAquisicao.Value = DateTime.Now
        dtpDataAquisicao.Checked = False
        txtObservacoes.Clear()
        txtTitulo.Focus()
    End Sub

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtTitulo.Text) Then
            MessageBox.Show("Por favor, insira o título do livro.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTitulo.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtAutor.Text) Then
            MessageBox.Show("Por favor, insira o autor do livro.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAutor.Focus()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(txtISBN.Text) Then
            Dim idExcluir As Integer = If(livroSelecionado IsNot Nothing, livroSelecionado.Id, 0)
            If LivroDAL.VerificarISBNExiste(txtISBN.Text.Trim(), idExcluir) Then
                MessageBox.Show("Este ISBN já está registrado.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtISBN.Focus()
                Return False
            End If
        End If

        If numQuantidadeDisponivel.Value > numQuantidadeTotal.Value Then
            MessageBox.Show("Quantidade disponível não pode ser maior que quantidade total.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            numQuantidadeDisponivel.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnNovo_Click(sender As Object, e As EventArgs) Handles btnNovo.Click
        LimparCampos()
    End Sub

    Private Sub btnGravar_Click(sender As Object, e As EventArgs) Handles btnGravar.Click
        If Not ValidarCampos() Then Return

        Try
            Dim livro As New Livro With {
                .Titulo = txtTitulo.Text.Trim(),
                .Autor = txtAutor.Text.Trim(),
                .ISBN = txtISBN.Text.Trim(),
                .Editora = txtEditora.Text.Trim(),
                .Categoria = txtCategoria.Text.Trim(),
                .QuantidadeTotal = CInt(numQuantidadeTotal.Value),
                .QuantidadeDisponivel = CInt(numQuantidadeDisponivel.Value),
                .Localizacao = txtLocalizacao.Text.Trim(),
                .Estado = cboEstado.SelectedItem.ToString(),
                .Observacoes = txtObservacoes.Text.Trim()
            }

            If Not String.IsNullOrWhiteSpace(txtAno.Text) AndAlso IsNumeric(txtAno.Text) Then
                livro.AnoPublicacao = CInt(txtAno.Text)
            End If

            If dtpDataAquisicao.Checked Then
                livro.DataAquisicao = dtpDataAquisicao.Value.Date
            End If

            Dim sucesso As Boolean = False
            If livroSelecionado Is Nothing Then
                sucesso = LivroDAL.Inserir(livro)
                If sucesso Then
                    MessageBox.Show("Livro inserido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                livro.Id = livroSelecionado.Id
                sucesso = LivroDAL.Atualizar(livro)
                If sucesso Then
                    MessageBox.Show("Livro atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If

            If sucesso Then
                CarregarLivros()
                LimparCampos()
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao gravar livro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExcluir_Click(sender As Object, e As EventArgs) Handles btnExcluir.Click
        If livroSelecionado Is Nothing Then
            MessageBox.Show("Selecione um livro para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Deseja realmente excluir o livro '{livroSelecionado.Titulo}'?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                If LivroDAL.Excluir(livroSelecionado.Id) Then
                    MessageBox.Show("Livro excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CarregarLivros()
                    LimparCampos()
                End If
            Catch ex As Exception
                MessageBox.Show("Erro ao excluir livro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub txtPesquisar_TextChanged(sender As Object, e As EventArgs) Handles txtPesquisar.TextChanged
        If String.IsNullOrWhiteSpace(txtPesquisar.Text) Then
            CarregarLivros()
        Else
            Try
                Dim lista As List(Of Livro) = LivroDAL.Pesquisar(txtPesquisar.Text.Trim())
                dgvLivros.DataSource = lista
                lblTotal.Text = $"Total: {lista.Count} livros"
            Catch ex As Exception
                MessageBox.Show("Erro ao pesquisar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub numQuantidadeTotal_ValueChanged(sender As Object, e As EventArgs) Handles numQuantidadeTotal.ValueChanged
        If numQuantidadeDisponivel.Value > numQuantidadeTotal.Value Then
            numQuantidadeDisponivel.Value = numQuantidadeTotal.Value
        End If
    End Sub

    Private Sub btnFechar_Click(sender As Object, e As EventArgs) Handles btnFechar.Click
        Me.Close()
    End Sub

End Class
