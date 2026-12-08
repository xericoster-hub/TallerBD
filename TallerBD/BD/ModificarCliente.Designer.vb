<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ModificarCliente
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Label1 = New Label()
        b_cancelar = New Button()
        b_borrar = New Button()
        b_guardar = New Button()
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        te = New TextBox()
        co = New TextBox()
        nc = New TextBox()
        fc = New TextBox()
        consulta_b = New Button()
        Label2 = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(89), CByte(71), CByte(17))
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(-80, 1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(961, 87)
        Panel1.TabIndex = 66
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Bauhaus 93", 21F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(354, 22)
        Label1.Margin = New Padding(0)
        Label1.MaximumSize = New Size(500, 500)
        Label1.Name = "Label1"
        Label1.Size = New Size(272, 29)
        Label1.TabIndex = 0
        Label1.Text = "MODIFICAR CLIENTE"
        ' 
        ' b_cancelar
        ' 
        b_cancelar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_cancelar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_cancelar.ForeColor = SystemColors.ButtonHighlight
        b_cancelar.Location = New Point(9, 406)
        b_cancelar.Margin = New Padding(0)
        b_cancelar.Name = "b_cancelar"
        b_cancelar.Size = New Size(98, 37)
        b_cancelar.TabIndex = 75
        b_cancelar.Text = "CANCELAR"
        b_cancelar.UseVisualStyleBackColor = False
        ' 
        ' b_borrar
        ' 
        b_borrar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_borrar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_borrar.ForeColor = SystemColors.ButtonHighlight
        b_borrar.Location = New Point(353, 401)
        b_borrar.Margin = New Padding(0)
        b_borrar.Name = "b_borrar"
        b_borrar.Size = New Size(98, 37)
        b_borrar.TabIndex = 74
        b_borrar.Text = "BORRAR"
        b_borrar.UseVisualStyleBackColor = False
        ' 
        ' b_guardar
        ' 
        b_guardar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_guardar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_guardar.ForeColor = SystemColors.ButtonHighlight
        b_guardar.Location = New Point(681, 397)
        b_guardar.Margin = New Padding(0)
        b_guardar.Name = "b_guardar"
        b_guardar.Size = New Size(110, 41)
        b_guardar.TabIndex = 67
        b_guardar.Text = "GUARDAR CAMBIOS"
        b_guardar.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(197, 285)
        Label6.Margin = New Padding(0)
        Label6.MaximumSize = New Size(500, 500)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 20)
        Label6.TabIndex = 110
        Label6.Text = "Telefono:"
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(197, 234)
        Label5.Margin = New Padding(0)
        Label5.MaximumSize = New Size(500, 500)
        Label5.Name = "Label5"
        Label5.Size = New Size(69, 20)
        Label5.TabIndex = 109
        Label5.Text = "Correo:"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(197, 191)
        Label3.Margin = New Padding(0)
        Label3.MaximumSize = New Size(500, 500)
        Label3.Name = "Label3"
        Label3.Size = New Size(155, 20)
        Label3.TabIndex = 108
        Label3.Text = "Nombre del cliente:"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(197, 143)
        Label4.Margin = New Padding(0)
        Label4.MaximumSize = New Size(500, 500)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 20)
        Label4.TabIndex = 107
        Label4.Text = "Clave del cliente:"
        ' 
        ' te
        ' 
        te.BackColor = Color.White
        te.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        te.ForeColor = SystemColors.InfoText
        te.Location = New Point(382, 285)
        te.Margin = New Padding(3, 2, 3, 2)
        te.MaxLength = 10
        te.Name = "te"
        te.Size = New Size(209, 30)
        te.TabIndex = 106
        ' 
        ' co
        ' 
        co.BackColor = Color.White
        co.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        co.ForeColor = SystemColors.InfoText
        co.Location = New Point(382, 234)
        co.Margin = New Padding(3, 2, 3, 2)
        co.Name = "co"
        co.Size = New Size(209, 30)
        co.TabIndex = 105
        ' 
        ' nc
        ' 
        nc.BackColor = Color.White
        nc.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        nc.ForeColor = SystemColors.InfoText
        nc.Location = New Point(382, 184)
        nc.Margin = New Padding(3, 2, 3, 2)
        nc.Name = "nc"
        nc.Size = New Size(209, 30)
        nc.TabIndex = 104
        ' 
        ' fc
        ' 
        fc.BackColor = Color.White
        fc.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        fc.ForeColor = SystemColors.InfoText
        fc.Location = New Point(382, 136)
        fc.Margin = New Padding(3, 2, 3, 2)
        fc.Name = "fc"
        fc.Size = New Size(100, 30)
        fc.TabIndex = 103
        ' 
        ' consulta_b
        ' 
        consulta_b.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        consulta_b.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        consulta_b.ForeColor = SystemColors.ButtonHighlight
        consulta_b.Location = New Point(502, 136)
        consulta_b.Margin = New Padding(0)
        consulta_b.Name = "consulta_b"
        consulta_b.Size = New Size(102, 35)
        consulta_b.TabIndex = 102
        consulta_b.Text = "CONSULTAR"
        consulta_b.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(544, 201)
        Label2.Margin = New Padding(0)
        Label2.MaximumSize = New Size(500, 500)
        Label2.Name = "Label2"
        Label2.Size = New Size(28, 20)
        Label2.TabIndex = 101
        ' 
        ' ModificarCliente
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Label4)
        Controls.Add(te)
        Controls.Add(co)
        Controls.Add(nc)
        Controls.Add(fc)
        Controls.Add(consulta_b)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        Controls.Add(b_cancelar)
        Controls.Add(b_borrar)
        Controls.Add(b_guardar)
        Name = "ModificarCliente"
        Text = "ModificarCliente"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents b_cancelar As Button
    Friend WithEvents b_borrar As Button
    Friend WithEvents b_guardar As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents te As TextBox
    Friend WithEvents co As TextBox
    Friend WithEvents nc As TextBox
    Friend WithEvents fc As TextBox
    Friend WithEvents consulta_b As Button
    Friend WithEvents Label2 As Label
End Class
