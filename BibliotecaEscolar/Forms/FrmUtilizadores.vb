Public Class FrmUtilizadores

    Private utilizadorSelecionado As Utilizador = Nothing

    Private Sub FrmUtilizadores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarDataGridView()
        CarregarUtilizadores()
        LimparCampos()
    End Sub

    Private Sub ConfigurarDataGridView()
        dgvUtilizadores.AutoGenerateColumns = False
        dgvUtilizadores.AllowUserToAddRows = False
        dgvUtilizadores.AllowUserToDeleteRows = False
        dgvUtilizadores.ReadOnly = True
        dgvUtilizadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUtilizadores.MultiSelect = False

        dgvUtilizadores.Columns.Clear()
        dgvUtilizadores.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Id", .HeaderText = "ID", .Width = 50})
        dgvUtilizadores.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Nome", .HeaderText = "Nome", .Width = 200})
        dgvUtilizadores.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "Email", .HeaderText = "Email", .Width = 200})
        dgvUtilizadores.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "TipoUtilizador", .HeaderText = "Tipo", .Width = 100})
        dgvUtilizadores.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = "NumeroIdentificacao", .HeaderText = "Nº Identificação", .Width = 120})
        dgvUtilizadores.Columns.Add(New DataGridViewCheckBoxColumn With {.DataPropertyName = "Ativo", .HeaderText = "Ativo", .Width = 60})
    End Sub

    Private Sub CarregarUtilizadores()
        Try
            Dim lista As List(Of Utilizador) = UtilizadorDAL.ObterTodos()
            dgvUtilizadores.DataSource = lista
            lblTotal.Text = $"Total: {lista.Count} utilizadores"
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar utilizadores: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvUtilizadores_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUtilizadores.SelectionChanged
        If dgvUtilizadores.SelectedRows.Count > 0 Then
            utilizadorSelecionado = CType(dgvUtilizadores.SelectedRows(0).DataBoundItem, Utilizador)
            PreencherCampos()
        End If
    End Sub

    Private Sub PreencherCampos()
        If utilizadorSelecionado IsNot Nothing Then
            txtNome.Text = utilizadorSelecionado.Nome
            txtEmail.Text = utilizadorSelecionado.Email
            txtTelefone.Text = utilizadorSelecionado.Telefone
            cboTipo.SelectedItem = utilizadorSelecionado.TipoUtilizador
            txtNumero.Text = utilizadorSelecionado.NumeroIdentificacao
            chkAtivo.Checked = utilizadorSelecionado.Ativo
        End If
    End Sub

    Private Sub LimparCampos()
        utilizadorSelecionado = Nothing
        txtNome.Clear()
        txtEmail.Clear()
        txtTelefone.Clear()
        cboTipo.SelectedIndex = 0
        txtNumero.Clear()
        chkAtivo.Checked = True
        txtNome.Focus()
    End Sub

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtNome.Text) Then
            MessageBox.Show("Por favor, insira o nome.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNome.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtEmail.Text) Then
            MessageBox.Show("Por favor, insira o email.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return False
        End If

        If Not txtEmail.Text.Contains("@") Then
            MessageBox.Show("Por favor, insira um email válido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtNumero.Text) Then
            MessageBox.Show("Por favor, insira o número de identificação.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNumero.Focus()
            Return False
        End If

        Dim idExcluir As Integer = If(utilizadorSelecionado IsNot Nothing, utilizadorSelecionado.Id, 0)

        If UtilizadorDAL.VerificarEmailExiste(txtEmail.Text.Trim(), idExcluir) Then
            MessageBox.Show("Este email já está registrado.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return False
        End If

        If UtilizadorDAL.VerificarNumeroExiste(txtNumero.Text.Trim(), idExcluir) Then
            MessageBox.Show("Este número de identificação já está registrado.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNumero.Focus()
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
            Dim utilizador As New Utilizador With {
                .Nome = txtNome.Text.Trim(),
                .Email = txtEmail.Text.Trim(),
                .Telefone = txtTelefone.Text.Trim(),
                .TipoUtilizador = cboTipo.SelectedItem.ToString(),
                .NumeroIdentificacao = txtNumero.Text.Trim(),
                .Ativo = chkAtivo.Checked
            }

            Dim sucesso As Boolean = False
            If utilizadorSelecionado Is Nothing Then
                sucesso = UtilizadorDAL.Inserir(utilizador)
                If sucesso Then
                    MessageBox.Show("Utilizador inserido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                utilizador.Id = utilizadorSelecionado.Id
                sucesso = UtilizadorDAL.Atualizar(utilizador)
                If sucesso Then
                    MessageBox.Show("Utilizador atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If

            If sucesso Then
                CarregarUtilizadores()
                LimparCampos()
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao gravar utilizador: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExcluir_Click(sender As Object, e As EventArgs) Handles btnExcluir.Click
        If utilizadorSelecionado Is Nothing Then
            MessageBox.Show("Selecione um utilizador para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Deseja realmente excluir o utilizador '{utilizadorSelecionado.Nome}'?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                If UtilizadorDAL.Excluir(utilizadorSelecionado.Id) Then
                    MessageBox.Show("Utilizador excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CarregarUtilizadores()
                    LimparCampos()
                End If
            Catch ex As Exception
                MessageBox.Show("Erro ao excluir utilizador: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub txtPesquisar_TextChanged(sender As Object, e As EventArgs) Handles txtPesquisar.TextChanged
        If String.IsNullOrWhiteSpace(txtPesquisar.Text) Then
            CarregarUtilizadores()
        Else
            Try
                Dim lista As List(Of Utilizador) = UtilizadorDAL.Pesquisar(txtPesquisar.Text.Trim())
                dgvUtilizadores.DataSource = lista
                lblTotal.Text = $"Total: {lista.Count} utilizadores"
            Catch ex As Exception
                MessageBox.Show("Erro ao pesquisar: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnFechar_Click(sender As Object, e As EventArgs) Handles btnFechar.Click
        Me.Close()
    End Sub

End Class
