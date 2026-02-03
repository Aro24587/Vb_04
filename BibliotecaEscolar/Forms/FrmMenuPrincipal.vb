Public Class FrmMenuPrincipal

    Private Sub FrmMenuPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        EmprestimoDAL.AtualizarEstadosAtrasados()
        AtualizarEstatisticas()
    End Sub

    Private Sub AtualizarEstatisticas()
        Try
            Dim totalUtilizadores As Integer = UtilizadorDAL.ObterTodos().Count
            Dim totalLivros As Integer = LivroDAL.ObterTodos().Count
            Dim emprestimosAtivos As Integer = EmprestimoDAL.ObterAtivos().Count

            lblTotalUtilizadores.Text = totalUtilizadores.ToString()
            lblTotalLivros.Text = totalLivros.ToString()
            lblEmprestimosAtivos.Text = emprestimosAtivos.ToString()
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar estatísticas: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUtilizadores_Click(sender As Object, e As EventArgs) Handles btnUtilizadores.Click
        Dim frm As New FrmUtilizadores()
        frm.ShowDialog()
        AtualizarEstatisticas()
    End Sub

    Private Sub btnLivros_Click(sender As Object, e As EventArgs) Handles btnLivros.Click
        Dim frm As New FrmLivros()
        frm.ShowDialog()
        AtualizarEstatisticas()
    End Sub

    Private Sub btnEmprestimos_Click(sender As Object, e As EventArgs) Handles btnEmprestimos.Click
        Dim frm As New FrmEmprestimos()
        frm.ShowDialog()
        AtualizarEstatisticas()
    End Sub

    Private Sub btnSair_Click(sender As Object, e As EventArgs) Handles btnSair.Click
        If MessageBox.Show("Deseja realmente sair do sistema?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

End Class
