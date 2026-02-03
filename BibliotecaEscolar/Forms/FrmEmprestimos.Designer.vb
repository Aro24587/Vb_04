<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmEmprestimos
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvEmprestimos = New System.Windows.Forms.DataGridView()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnAtualizar = New System.Windows.Forms.Button()
        Me.chkApenasAtivos = New System.Windows.Forms.CheckBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.numDias = New System.Windows.Forms.NumericUpDown()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboLivro = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cboUtilizador = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnNovoEmprestimo = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lblDetalhesDiasRestantes = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lblDetalhesDevolucaoEfetiva = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.lblDetalhesEstado = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblDetalhesDataDevolucao = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.lblDetalhesDataEmprestimo = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblDetalhesLivro = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblDetalhesUtilizador = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnDevolucao = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnFechar = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvEmprestimos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.numDias, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1200, 60)
        Me.Panel1.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1200, 60)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Gestão de Empréstimos"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvEmprestimos)
        Me.GroupBox1.Controls.Add(Me.Panel2)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 75)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(870, 540)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Lista de Empréstimos"
        '
        'dgvEmprestimos
        '
        Me.dgvEmprestimos.BackgroundColor = System.Drawing.Color.White
        Me.dgvEmprestimos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEmprestimos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvEmprestimos.Location = New System.Drawing.Point(3, 77)
        Me.dgvEmprestimos.Name = "dgvEmprestimos"
        Me.dgvEmprestimos.RowHeadersWidth = 51
        Me.dgvEmprestimos.Size = New System.Drawing.Size(864, 460)
        Me.dgvEmprestimos.TabIndex = 1
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnAtualizar)
        Me.Panel2.Controls.Add(Me.chkApenasAtivos)
        Me.Panel2.Controls.Add(Me.lblTotal)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(3, 23)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(864, 54)
        Me.Panel2.TabIndex = 0
        '
        'btnAtualizar
        '
        Me.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnAtualizar.FlatAppearance.BorderSize = 0
        Me.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAtualizar.ForeColor = System.Drawing.Color.White
        Me.btnAtualizar.Location = New System.Drawing.Point(730, 10)
        Me.btnAtualizar.Name = "btnAtualizar"
        Me.btnAtualizar.Size = New System.Drawing.Size(120, 35)
        Me.btnAtualizar.TabIndex = 2
        Me.btnAtualizar.Text = "🔄 Atualizar"
        Me.btnAtualizar.UseVisualStyleBackColor = False
        '
        'chkApenasAtivos
        '
        Me.chkApenasAtivos.AutoSize = True
        Me.chkApenasAtivos.Checked = True
        Me.chkApenasAtivos.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkApenasAtivos.Location = New System.Drawing.Point(9, 17)
        Me.chkApenasAtivos.Name = "chkApenasAtivos"
        Me.chkApenasAtivos.Size = New System.Drawing.Size(185, 24)
        Me.chkApenasAtivos.TabIndex = 1
        Me.chkApenasAtivos.Text = "Apenas empréstimos ativos"
        Me.chkApenasAtivos.UseVisualStyleBackColor = True
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Location = New System.Drawing.Point(500, 18)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(163, 20)
        Me.lblTotal.TabIndex = 0
        Me.lblTotal.Text = "Total: 0 empréstimos"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.numDias)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.cboLivro)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.cboUtilizador)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.btnNovoEmprestimo)
        Me.GroupBox2.Location = New System.Drawing.Point(888, 75)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(300, 250)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Novo Empréstimo"
        '
        'numDias
        '
        Me.numDias.Location = New System.Drawing.Point(20, 165)
        Me.numDias.Maximum = New Decimal(New Integer() {90, 0, 0, 0})
        Me.numDias.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numDias.Name = "numDias"
        Me.numDias.Size = New System.Drawing.Size(260, 27)
        Me.numDias.TabIndex = 6
        Me.numDias.Value = New Decimal(New Integer() {14, 0, 0, 0})
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(20, 142)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(149, 20)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Dias de Empréstimo:"
        '
        'cboLivro
        '
        Me.cboLivro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLivro.FormattingEnabled = True
        Me.cboLivro.Location = New System.Drawing.Point(20, 105)
        Me.cboLivro.Name = "cboLivro"
        Me.cboLivro.Size = New System.Drawing.Size(260, 28)
        Me.cboLivro.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(20, 82)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 20)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Livro:"
        '
        'cboUtilizador
        '
        Me.cboUtilizador.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUtilizador.FormattingEnabled = True
        Me.cboUtilizador.Location = New System.Drawing.Point(20, 48)
        Me.cboUtilizador.Name = "cboUtilizador"
        Me.cboUtilizador.Size = New System.Drawing.Size(260, 28)
        Me.cboUtilizador.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(20, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Utilizador:"
        '
        'btnNovoEmprestimo
        '
        Me.btnNovoEmprestimo.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnNovoEmprestimo.FlatAppearance.BorderSize = 0
        Me.btnNovoEmprestimo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNovoEmprestimo.ForeColor = System.Drawing.Color.White
        Me.btnNovoEmprestimo.Location = New System.Drawing.Point(20, 198)
        Me.btnNovoEmprestimo.Name = "btnNovoEmprestimo"
        Me.btnNovoEmprestimo.Size = New System.Drawing.Size(260, 40)
        Me.btnNovoEmprestimo.TabIndex = 0
        Me.btnNovoEmprestimo.Text = "Registrar Empréstimo"
        Me.btnNovoEmprestimo.UseVisualStyleBackColor = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lblDetalhesDiasRestantes)
        Me.GroupBox3.Controls.Add(Me.Label13)
        Me.GroupBox3.Controls.Add(Me.lblDetalhesDevolucaoEfetiva)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.lblDetalhesEstado)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.lblDetalhesDataDevolucao)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.lblDetalhesDataEmprestimo)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.lblDetalhesLivro)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.lblDetalhesUtilizador)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.btnDevolucao)
        Me.GroupBox3.Location = New System.Drawing.Point(888, 331)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(300, 340)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Detalhes do Empréstimo"
        '
        'lblDetalhesDiasRestantes
        '
        Me.lblDetalhesDiasRestantes.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetalhesDiasRestantes.Location = New System.Drawing.Point(20, 240)
        Me.lblDetalhesDiasRestantes.Name = "lblDetalhesDiasRestantes"
        Me.lblDetalhesDiasRestantes.Size = New System.Drawing.Size(260, 20)
        Me.lblDetalhesDiasRestantes.TabIndex = 14
        Me.lblDetalhesDiasRestantes.Text = "-"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(20, 220)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(110, 20)
        Me.Label13.TabIndex = 13
        Me.Label13.Text = "Dias Restantes:"
        '
        'lblDetalhesDevolucaoEfetiva
        '
        Me.lblDetalhesDevolucaoEfetiva.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetalhesDevolucaoEfetiva.Location = New System.Drawing.Point(20, 200)
        Me.lblDetalhesDevolucaoEfetiva.Name = "lblDetalhesDevolucaoEfetiva"
        Me.lblDetalhesDevolucaoEfetiva.Size = New System.Drawing.Size(260, 20)
        Me.lblDetalhesDevolucaoEfetiva.TabIndex = 12
        Me.lblDetalhesDevolucaoEfetiva.Text = "-"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(20, 180)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(133, 20)
        Me.Label11.TabIndex = 11
        Me.Label11.Text = "Devolução Efetiva:"
        '
        'lblDetalhesEstado
        '
        Me.lblDetalhesEstado.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetalhesEstado.Location = New System.Drawing.Point(20, 160)
        Me.lblDetalhesEstado.Name = "lblDetalhesEstado"
        Me.lblDetalhesEstado.Size = New System.Drawing.Size(260, 20)
        Me.lblDetalhesEstado.TabIndex = 10
        Me.lblDetalhesEstado.Text = "-"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(20, 140)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 20)
        Me.Label9.TabIndex = 9
        Me.Label9.Text = "Estado:"
        '
        'lblDetalhesDataDevolucao
        '
        Me.lblDetalhesDataDevolucao.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetalhesDataDevolucao.Location = New System.Drawing.Point(20, 120)
        Me.lblDetalhesDataDevolucao.Name = "lblDetalhesDataDevolucao"
        Me.lblDetalhesDataDevolucao.Size = New System.Drawing.Size(260, 20)
        Me.lblDetalhesDataDevolucao.TabIndex = 8
        Me.lblDetalhesDataDevolucao.Text = "-"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(20, 100)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(142, 20)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Devolução Prevista:"
        '
        'lblDetalhesDataEmprestimo
        '
        Me.lblDetalhesDataEmprestimo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetalhesDataEmprestimo.Location = New System.Drawing.Point(20, 80)
        Me.lblDetalhesDataEmprestimo.Name = "lblDetalhesDataEmprestimo"
        Me.lblDetalhesDataEmprestimo.Size = New System.Drawing.Size(260, 20)
        Me.lblDetalhesDataEmprestimo.TabIndex = 6
        Me.lblDetalhesDataEmprestimo.Text = "-"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(20, 60)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(134, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Data Empréstimo:"
        '
        'lblDetalhesLivro
        '
        Me.lblDetalhesLivro.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetalhesLivro.Location = New System.Drawing.Point(20, 160)
        Me.lblDetalhesLivro.Name = "lblDetalhesLivro"
        Me.lblDetalhesLivro.Size = New System.Drawing.Size(260, 40)
        Me.lblDetalhesLivro.TabIndex = 4
        Me.lblDetalhesLivro.Text = "-"
        Me.lblDetalhesLivro.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(20, 140)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(45, 20)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "Livro:"
        Me.Label8.Visible = False
        '
        'lblDetalhesUtilizador
        '
        Me.lblDetalhesUtilizador.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetalhesUtilizador.Location = New System.Drawing.Point(20, 40)
        Me.lblDetalhesUtilizador.Name = "lblDetalhesUtilizador"
        Me.lblDetalhesUtilizador.Size = New System.Drawing.Size(260, 20)
        Me.lblDetalhesUtilizador.TabIndex = 2
        Me.lblDetalhesUtilizador.Text = "-"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(20, 20)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(78, 20)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Utilizador:"
        '
        'btnDevolucao
        '
        Me.btnDevolucao.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnDevolucao.Enabled = False
        Me.btnDevolucao.FlatAppearance.BorderSize = 0
        Me.btnDevolucao.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDevolucao.ForeColor = System.Drawing.Color.White
        Me.btnDevolucao.Location = New System.Drawing.Point(20, 280)
        Me.btnDevolucao.Name = "btnDevolucao"
        Me.btnDevolucao.Size = New System.Drawing.Size(260, 45)
        Me.btnDevolucao.TabIndex = 0
        Me.btnDevolucao.Text = "✓ Registrar Devolução"
        Me.btnDevolucao.UseVisualStyleBackColor = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnFechar)
        Me.Panel3.Location = New System.Drawing.Point(12, 621)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(870, 50)
        Me.Panel3.TabIndex = 4
        '
        'btnFechar
        '
        Me.btnFechar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnFechar.FlatAppearance.BorderSize = 0
        Me.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFechar.ForeColor = System.Drawing.Color.White
        Me.btnFechar.Location = New System.Drawing.Point(370, 5)
        Me.btnFechar.Name = "btnFechar"
        Me.btnFechar.Size = New System.Drawing.Size(130, 40)
        Me.btnFechar.TabIndex = 0
        Me.btnFechar.Text = "Fechar"
        Me.btnFechar.UseVisualStyleBackColor = False
        '
        'FrmEmprestimos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1200, 683)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.Name = "FrmEmprestimos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Gestão de Empréstimos"
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvEmprestimos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.numDias, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dgvEmprestimos As DataGridView
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblTotal As Label
    Friend WithEvents chkApenasAtivos As CheckBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnNovoEmprestimo As Button
    Friend WithEvents cboUtilizador As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboLivro As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents numDias As NumericUpDown
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents btnDevolucao As Button
    Friend WithEvents lblDetalhesUtilizador As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblDetalhesLivro As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblDetalhesDataEmprestimo As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblDetalhesDataDevolucao As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblDetalhesEstado As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents lblDetalhesDevolucaoEfetiva As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents lblDetalhesDiasRestantes As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnFechar As Button
    Friend WithEvents btnAtualizar As Button
End Class
