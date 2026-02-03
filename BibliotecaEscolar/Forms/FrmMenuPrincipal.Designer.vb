<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMenuPrincipal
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
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.btnUtilizadores = New System.Windows.Forms.Button()
        Me.btnLivros = New System.Windows.Forms.Button()
        Me.btnEmprestimos = New System.Windows.Forms.Button()
        Me.btnSair = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblEmprestimosAtivos = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblTotalLivros = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblTotalUtilizadores = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitulo
        '
        Me.lblTitulo.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.ForeColor = System.Drawing.Color.White
        Me.lblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(700, 80)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Sistema de Gestão de Biblioteca Escolar"
        Me.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnUtilizadores
        '
        Me.btnUtilizadores.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnUtilizadores.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUtilizadores.FlatAppearance.BorderSize = 0
        Me.btnUtilizadores.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUtilizadores.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUtilizadores.ForeColor = System.Drawing.Color.White
        Me.btnUtilizadores.Location = New System.Drawing.Point(50, 270)
        Me.btnUtilizadores.Name = "btnUtilizadores"
        Me.btnUtilizadores.Size = New System.Drawing.Size(180, 80)
        Me.btnUtilizadores.TabIndex = 1
        Me.btnUtilizadores.Text = "👤 Utilizadores"
        Me.btnUtilizadores.UseVisualStyleBackColor = False
        '
        'btnLivros
        '
        Me.btnLivros.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnLivros.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLivros.FlatAppearance.BorderSize = 0
        Me.btnLivros.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLivros.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLivros.ForeColor = System.Drawing.Color.White
        Me.btnLivros.Location = New System.Drawing.Point(260, 270)
        Me.btnLivros.Name = "btnLivros"
        Me.btnLivros.Size = New System.Drawing.Size(180, 80)
        Me.btnLivros.TabIndex = 2
        Me.btnLivros.Text = "📚 Livros"
        Me.btnLivros.UseVisualStyleBackColor = False
        '
        'btnEmprestimos
        '
        Me.btnEmprestimos.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnEmprestimos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEmprestimos.FlatAppearance.BorderSize = 0
        Me.btnEmprestimos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEmprestimos.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEmprestimos.ForeColor = System.Drawing.Color.White
        Me.btnEmprestimos.Location = New System.Drawing.Point(470, 270)
        Me.btnEmprestimos.Name = "btnEmprestimos"
        Me.btnEmprestimos.Size = New System.Drawing.Size(180, 80)
        Me.btnEmprestimos.TabIndex = 3
        Me.btnEmprestimos.Text = "📖 Empréstimos"
        Me.btnEmprestimos.UseVisualStyleBackColor = False
        '
        'btnSair
        '
        Me.btnSair.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnSair.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSair.FlatAppearance.BorderSize = 0
        Me.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSair.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSair.ForeColor = System.Drawing.Color.White
        Me.btnSair.Location = New System.Drawing.Point(260, 380)
        Me.btnSair.Name = "btnSair"
        Me.btnSair.Size = New System.Drawing.Size(180, 50)
        Me.btnSair.TabIndex = 4
        Me.btnSair.Text = "✖ Sair"
        Me.btnSair.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblEmprestimosAtivos)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.lblTotalLivros)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.lblTotalUtilizadores)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(50, 110)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(600, 140)
        Me.GroupBox1.TabIndex = 5
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Estatísticas"
        '
        'lblEmprestimosAtivos
        '
        Me.lblEmprestimosAtivos.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmprestimosAtivos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.lblEmprestimosAtivos.Location = New System.Drawing.Point(420, 40)
        Me.lblEmprestimosAtivos.Name = "lblEmprestimosAtivos"
        Me.lblEmprestimosAtivos.Size = New System.Drawing.Size(150, 50)
        Me.lblEmprestimosAtivos.TabIndex = 5
        Me.lblEmprestimosAtivos.Text = "0"
        Me.lblEmprestimosAtivos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(420, 90)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(150, 30)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Empréstimos Ativos"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblTotalLivros
        '
        Me.lblTotalLivros.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalLivros.ForeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblTotalLivros.Location = New System.Drawing.Point(225, 40)
        Me.lblTotalLivros.Name = "lblTotalLivros"
        Me.lblTotalLivros.Size = New System.Drawing.Size(150, 50)
        Me.lblTotalLivros.TabIndex = 3
        Me.lblTotalLivros.Text = "0"
        Me.lblTotalLivros.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(225, 90)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(150, 30)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Total de Livros"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblTotalUtilizadores
        '
        Me.lblTotalUtilizadores.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalUtilizadores.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.lblTotalUtilizadores.Location = New System.Drawing.Point(30, 40)
        Me.lblTotalUtilizadores.Name = "lblTotalUtilizadores"
        Me.lblTotalUtilizadores.Size = New System.Drawing.Size(150, 50)
        Me.lblTotalUtilizadores.TabIndex = 1
        Me.lblTotalUtilizadores.Text = "0"
        Me.lblTotalUtilizadores.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(30, 90)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(150, 30)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Total de Utilizadores"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'FrmMenuPrincipal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(700, 460)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnSair)
        Me.Controls.Add(Me.btnEmprestimos)
        Me.Controls.Add(Me.btnLivros)
        Me.Controls.Add(Me.btnUtilizadores)
        Me.Controls.Add(Me.lblTitulo)
        Me.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.Name = "FrmMenuPrincipal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Biblioteca Escolar - Menu Principal"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents btnUtilizadores As Button
    Friend WithEvents btnLivros As Button
    Friend WithEvents btnEmprestimos As Button
    Friend WithEvents btnSair As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblTotalUtilizadores As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTotalLivros As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblEmprestimosAtivos As Label
    Friend WithEvents Label6 As Label
End Class
