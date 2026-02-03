Public Class FrmEmprestimos

    Private emprestimoSelecionado As Emprestimo = Nothing

    Private Sub FrmEmprestimos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarDataGridView()
        CarregarEmprestimos()
        CarregarUtilizadores()
        CarregarLivrosDisponiveis()
        LimparCampos()
        EmprestimoDAL.AtualizarEstadosAtrasados()
    End Sub

    Private Sub ConfigurarDataGridView()
        dgvEmprestimos.AutoGenerateColumns = False
        dgvEmprestimos.AllowUserToAddRows = False
        dgvEmprestimos.AllowUserToDeleteRows = False
        dgvEmprestimos.ReadOnly = True
        dgvEmprestimos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEmprestimos.MultiSelect = False

        dgvEmprestimos.Columns.Clear()
        dgvEmprestimos.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Id", .HeaderText = "ID", .Width = 50})
        dgvEmprestimos.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "UtilizadorNome", .HeaderText = "Utilizador", .Width = 180})
        dgvEmprestimos.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "LivroTitulo", .HeaderText = "Livro", .Width = 250})
        dgvEmprestimos.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "DataEmprestimo", .HeaderText = "Data Empréstimo", .Width = 130, .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "dd/MM/yyyy HH:mm"}})
        dgvEmprestimos.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "DataDevolucaoPrevista", .HeaderText = "Devolução Prevista", .Width = 130, .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "dd/MM/yyyy"}})
        dgvEmprestimos.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "DiasRestantes", .HeaderText = "Dias Restantes", .Width = 100})
        dgvEmprestimos.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Estado", .HeaderText = "Estado", .Width = 100})
    End Sub

    Private Sub CarregarEmprestimos()
        Try
            Dim lista As List(Of Emprestimo)
            If chkApenasAtivos.Checked Then
                lista = EmprestimoDAL.ObterAtivos()
            Else
                lista = EmprestimoDAL.ObterTodos()
            End If
            dgvEmprestimos.DataSource = lista
            lblTotal.Text = $"Total: {lista.Count} empréstimos"

            For Each row As DataGridViewRow In dgvEmprestimos.Rows
                Dim emprestimo As Emprestimo = CType(row.DataBoundItem, Emprestimo)
                If emprestimo.EstaAtrasado Then
                    row.DefaultCellStyle.BackColor = Color.LightCoral
                ElseIf emprestimo.DiasRestantes <= 3 AndAlso emprestimo.DiasRestantes >= 0 Then
                    row.DefaultCellStyle.BackColor = Color.LightYellow
                End If
            Next
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar empréstimos: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CarregarUtilizadores()
        Try
            Dim utilizadores As List(Of Utilizador) = UtilizadorDAL.ObterTodos().Where(Function(u) u.Ativo).ToList()
            cboUtilizador.DataSource = utilizadores
            cboUtilizador.DisplayMember = "Nome"
            cboUtilizador.ValueMember = "Id"
            If utilizadores.Count > 0 Then
                cboUtilizador.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar utilizadores: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CarregarLivrosDisponiveis()
        Try
            Dim livros As List(Of Livro) = LivroDAL.ObterDisponiveis()
            cboLivro.DataSource = livros
            cboLivro.DisplayMember = "Titulo"
            cboLivro.ValueMember = "Id"
            If livros.Count > 0 Then
                cboLivro.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar livros: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvEmprestimos_SelectionChanged(sender As Object, e As EventArgs) Handles dgvEmprestimos.SelectionChanged
        If dgvEmprestimos.SelectedRows.Count > 0 Then
            emprestimoSelecionado = CType(dgvEmprestimos.SelectedRows(0).DataBoundItem, Emprestimo)
            PreencherDetalhes()
        End If
    End Sub

    Private Sub PreencherDetalhes()
        If emprestimoSelecionado IsNot Nothing Then
            lblDetalhesUtilizador.Text = $"{emprestimoSelecionado.UtilizadorNome} ({emprestimoSelecionado.UtilizadorNumero})"
            lblDetalhesLivro.Text = $"{emprestimoSelecionado.LivroTitulo} - {emprestimoSelecionado.LivroAutor}"
            lblDetalhesDataEmprestimo.Text = emprestimoSelecionado.DataEmprestimo.ToString("dd/MM/yyyy HH:mm")
            lblDetalhesDataDevolucao.Text = emprestimoSelecionado.DataDevolucaoPrevista.ToString("dd/MM/yyyy")
            lblDetalhesEstado.Text = emprestimoSelecionado.Estado

            If emprestimoSelecionado.DataDevolucaoEfetiva.HasValue Then
                lblDetalhesDevolucaoEfetiva.Text = emprestimoSelecionado.DataDevolucaoEfetiva.Value.ToString("dd/MM/yyyy HH:mm")
            Else
                lblDetalhesDevolucaoEfetiva.Text = "Não devolvido"
            End If

            If emprestimoSelecionado.EstaAtrasado Then
                lblDetalhesEstado.ForeColor = Color.Red
                lblDetalhesDiasRestantes.Text = $"{Math.Abs(emprestimoSelecionado.DiasRestantes)} dias de atraso"
                lblDetalhesDiasRestantes.ForeColor = Color.Red
            ElseIf emprestimoSelecionado.DiasRestantes <= 3 AndAlso emprestimoSelecionado.DiasRestantes >= 0 Then
                lblDetalhesEstado.ForeColor = Color.Orange
                lblDetalhesDiasRestantes.Text = $"{emprestimoSelecionado.DiasRestantes} dias restantes"
                lblDetalhesDiasRestantes.ForeColor = Color.Orange
            Else
                lblDetalhesEstado.ForeColor = Color.Green
                lblDetalhesDiasRestantes.Text = $"{emprestimoSelecionado.DiasRestantes} dias restantes"
                lblDetalhesDiasRestantes.ForeColor = Color.Green
            End If

            btnDevolucao.Enabled = (emprestimoSelecionado.Estado = "Ativo" OrElse emprestimoSelecionado.Estado = "Atrasado")
        End If
    End Sub

    Private Sub LimparCampos()
        If cboUtilizador.Items.Count > 0 Then cboUtilizador.SelectedIndex = 0
        If cboLivro.Items.Count > 0 Then cboLivro.SelectedIndex = 0
        numDias.Value = 14
        emprestimoSelecionado = Nothing
        btnDevolucao.Enabled = False
    End Sub

    Private Function ValidarNovoEmprestimo() As Boolean
        If cboUtilizador.SelectedValue Is Nothing Then
            MessageBox.Show("Selecione um utilizador.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboUtilizador.Focus()
            Return False
        End If

        If cboLivro.SelectedValue Is Nothing Then
            MessageBox.Show("Selecione um livro.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboLivro.Focus()
            Return False
        End If

        If numDias.Value <= 0 Then
            MessageBox.Show("Número de dias deve ser maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            numDias.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnNovoEmprestimo_Click(sender As Object, e As EventArgs) Handles btnNovoEmprestimo.Click
        If Not ValidarNovoEmprestimo() Then Return

        Try
            Dim utilizadorId As Integer = CInt(cboUtilizador.SelectedValue)
            Dim livroId As Integer = CInt(cboLivro.SelectedValue)
            Dim dias As Integer = CInt(numDias.Value)

            If EmprestimoDAL.RegistrarEmprestimo(utilizadorId, livroId, dias) Then
                MessageBox.Show("Empréstimo registrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CarregarEmprestimos()
                CarregarLivrosDisponiveis()
                LimparCampos()
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao registrar empréstimo: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDevolucao_Click(sender As Object, e As EventArgs) Handles btnDevolucao.Click
        If emprestimoSelecionado Is Nothing Then
            MessageBox.Show("Selecione um empréstimo para registrar a devolução.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If emprestimoSelecionado.Estado <> "Ativo" AndAlso emprestimoSelecionado.Estado <> "Atrasado" Then
            MessageBox.Show("Este empréstimo já foi devolvido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Confirmar devolução do livro '{emprestimoSelecionado.LivroTitulo}'?", "Confirmar Devolução", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                If EmprestimoDAL.RegistrarDevolucao(emprestimoSelecionado.Id) Then
                    MessageBox.Show("Devolução registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CarregarEmprestimos()
                    CarregarLivrosDisponiveis()
                    LimparCampos()
                End If
            Catch ex As Exception
                MessageBox.Show("Erro ao registrar devolução: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub chkApenasAtivos_CheckedChanged(sender As Object, e As EventArgs) Handles chkApenasAtivos.CheckedChanged
        CarregarEmprestimos()
    End Sub

    Private Sub btnAtualizar_Click(sender As Object, e As EventArgs) Handles btnAtualizar.Click
        EmprestimoDAL.AtualizarEstadosAtrasados()
        CarregarEmprestimos()
    End Sub

    Private Sub btnFechar_Click(sender As Object, e As EventArgs) Handles btnFechar.Click
        Me.Close()
    End Sub

End Class
