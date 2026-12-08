<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ModificarMercancia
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
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        b_borrar = New Button()
        Label4 = New Label()
        ca = New TextBox()
        pr = New TextBox()
        Label2 = New Label()
        np = New TextBox()
        cpr = New TextBox()
        b_guardar = New Button()
        consulta_b = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(89), CByte(71), CByte(17))
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(-80, 4)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(961, 87)
        Panel1.TabIndex = 51
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Bauhaus 93", 21F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(312, 20)
        Label1.Margin = New Padding(0)
        Label1.MaximumSize = New Size(500, 500)
        Label1.Name = "Label1"
        Label1.Size = New Size(330, 29)
        Label1.TabIndex = 0
        Label1.Text = "MODIFICAR MERCANCIA"
        ' 
        ' b_cancelar
        ' 
        b_cancelar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_cancelar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_cancelar.ForeColor = SystemColors.ButtonHighlight
        b_cancelar.Location = New Point(9, 409)
        b_cancelar.Margin = New Padding(0)
        b_cancelar.Name = "b_cancelar"
        b_cancelar.Size = New Size(98, 37)
        b_cancelar.TabIndex = 61
        b_cancelar.Text = "CANCELAR"
        b_cancelar.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(153, 295)
        Label6.Margin = New Padding(0)
        Label6.MaximumSize = New Size(500, 500)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 20)
        Label6.TabIndex = 64
        Label6.Text = "Cantidad:"
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(153, 244)
        Label5.Margin = New Padding(0)
        Label5.MaximumSize = New Size(500, 500)
        Label5.Name = "Label5"
        Label5.Size = New Size(69, 20)
        Label5.TabIndex = 63
        Label5.Text = "Precio:"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(153, 201)
        Label3.Margin = New Padding(0)
        Label3.MaximumSize = New Size(500, 500)
        Label3.Name = "Label3"
        Label3.Size = New Size(168, 20)
        Label3.TabIndex = 62
        Label3.Text = "Nombre del producto:"
        ' 
        ' b_borrar
        ' 
        b_borrar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_borrar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_borrar.ForeColor = SystemColors.ButtonHighlight
        b_borrar.Location = New Point(353, 404)
        b_borrar.Margin = New Padding(0)
        b_borrar.Name = "b_borrar"
        b_borrar.Size = New Size(98, 37)
        b_borrar.TabIndex = 60
        b_borrar.Text = "BORRAR"
        b_borrar.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(153, 153)
        Label4.Margin = New Padding(0)
        Label4.MaximumSize = New Size(500, 500)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 20)
        Label4.TabIndex = 59
        Label4.Text = "Clave del producto:"
        ' 
        ' ca
        ' 
        ca.BackColor = Color.White
        ca.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ca.ForeColor = SystemColors.InfoText
        ca.Location = New Point(338, 295)
        ca.Margin = New Padding(3, 2, 3, 2)
        ca.Name = "ca"
        ca.Size = New Size(100, 30)
        ca.TabIndex = 58
        ' 
        ' pr
        ' 
        pr.BackColor = Color.White
        pr.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        pr.ForeColor = SystemColors.InfoText
        pr.Location = New Point(338, 244)
        pr.Margin = New Padding(3, 2, 3, 2)
        pr.Name = "pr"
        pr.Size = New Size(100, 30)
        pr.TabIndex = 57
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(519, 208)
        Label2.Margin = New Padding(0)
        Label2.MaximumSize = New Size(500, 500)
        Label2.Name = "Label2"
        Label2.Size = New Size(28, 20)
        Label2.TabIndex = 56
        ' 
        ' np
        ' 
        np.BackColor = Color.White
        np.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        np.ForeColor = SystemColors.InfoText
        np.Location = New Point(338, 194)
        np.Margin = New Padding(3, 2, 3, 2)
        np.Name = "np"
        np.Size = New Size(186, 30)
        np.TabIndex = 55
        ' 
        ' cpr
        ' 
        cpr.BackColor = Color.White
        cpr.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cpr.ForeColor = SystemColors.InfoText
        cpr.Location = New Point(338, 146)
        cpr.Margin = New Padding(3, 2, 3, 2)
        cpr.Name = "cpr"
        cpr.Size = New Size(100, 30)
        cpr.TabIndex = 54
        ' 
        ' b_guardar
        ' 
        b_guardar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_guardar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_guardar.ForeColor = SystemColors.ButtonHighlight
        b_guardar.Location = New Point(681, 400)
        b_guardar.Margin = New Padding(0)
        b_guardar.Name = "b_guardar"
        b_guardar.Size = New Size(110, 41)
        b_guardar.TabIndex = 53
        b_guardar.Text = "GUARDAR CAMBIOS"
        b_guardar.UseVisualStyleBackColor = False
        ' 
        ' consulta_b
        ' 
        consulta_b.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        consulta_b.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        consulta_b.ForeColor = SystemColors.ButtonHighlight
        consulta_b.Location = New Point(471, 146)
        consulta_b.Margin = New Padding(0)
        consulta_b.Name = "consulta_b"
        consulta_b.Size = New Size(102, 35)
        consulta_b.TabIndex = 65
        consulta_b.Text = "CONSULTAR"
        consulta_b.UseVisualStyleBackColor = False
        ' 
        ' ModificarMercancia
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(consulta_b)
        Controls.Add(Panel1)
        Controls.Add(b_cancelar)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(b_borrar)
        Controls.Add(Label4)
        Controls.Add(ca)
        Controls.Add(pr)
        Controls.Add(Label2)
        Controls.Add(np)
        Controls.Add(cpr)
        Controls.Add(b_guardar)
        Name = "ModificarMercancia"
        Text = "ModificarMercancia"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents b_cancelar As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents b_borrar As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents ca As TextBox
    Friend WithEvents pr As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents np As TextBox
    Friend WithEvents cpr As TextBox
    Friend WithEvents b_guardar As Button
    Friend WithEvents consulta_b As Button
End Class
