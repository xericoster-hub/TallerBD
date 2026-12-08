<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InsertarCliente
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente coocedimiento
    'Se puede modifiter usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Label1 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        b_cancelar = New Button()
        b_borrar = New Button()
        Label4 = New Label()
        te = New TextBox()
        co = New TextBox()
        nc = New TextBox()
        fc = New TextBox()
        b_aceptar = New Button()
        t_incercionp1 = New TextBox()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(89), CByte(71), CByte(17))
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(-80, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(961, 87)
        Panel1.TabIndex = 51
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Bauhaus 93", 21F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(335, 22)
        Label1.Margin = New Padding(0)
        Label1.MaximumSize = New Size(500, 500)
        Label1.Name = "Label1"
        Label1.Size = New Size(235, 29)
        Label1.TabIndex = 0
        Label1.Text = "INSERTAR CLIENTE"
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
        Label6.Text = "Telefono:"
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
        Label5.Text = "Correo:"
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
        Label3.Size = New Size(155, 20)
        Label3.TabIndex = 62
        Label3.Text = "Nombre del cliente:"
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
        ' b_borrar
        ' 
        b_borrar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_borrar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_borrar.ForeColor = SystemColors.ButtonHighlight
        b_borrar.Location = New Point(320, 409)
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
        Label4.Text = "Folio del cliente:"
        ' 
        ' te
        ' 
        te.BackColor = Color.White
        te.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        te.ForeColor = SystemColors.InfoText
        te.Location = New Point(338, 295)
        te.Margin = New Padding(3, 2, 3, 2)
        te.MaxLength = 10
        te.Name = "te"
        te.Size = New Size(209, 30)
        te.TabIndex = 58
        ' 
        ' co
        ' 
        co.BackColor = Color.White
        co.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        co.ForeColor = SystemColors.InfoText
        co.Location = New Point(338, 244)
        co.Margin = New Padding(3, 2, 3, 2)
        co.Name = "co"
        co.Size = New Size(209, 30)
        co.TabIndex = 57
        ' 
        ' nc
        ' 
        nc.BackColor = Color.White
        nc.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        nc.ForeColor = SystemColors.InfoText
        nc.Location = New Point(338, 194)
        nc.Margin = New Padding(3, 2, 3, 2)
        nc.Name = "nc"
        nc.Size = New Size(209, 30)
        nc.TabIndex = 55
        ' 
        ' fc
        ' 
        fc.BackColor = Color.White
        fc.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        fc.ForeColor = SystemColors.InfoText
        fc.Location = New Point(338, 146)
        fc.Margin = New Padding(3, 2, 3, 2)
        fc.Name = "fc"
        fc.Size = New Size(100, 30)
        fc.TabIndex = 54
        ' 
        ' b_aceptar
        ' 
        b_aceptar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_aceptar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_aceptar.ForeColor = SystemColors.ButtonHighlight
        b_aceptar.Location = New Point(689, 411)
        b_aceptar.Margin = New Padding(0)
        b_aceptar.Name = "b_aceptar"
        b_aceptar.Size = New Size(102, 35)
        b_aceptar.TabIndex = 53
        b_aceptar.Text = "ACEPTAR"
        b_aceptar.UseVisualStyleBackColor = False
        ' 
        ' t_incercionp1
        ' 
        t_incercionp1.BackColor = Color.Peru
        t_incercionp1.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        t_incercionp1.ForeColor = SystemColors.InfoText
        t_incercionp1.Location = New Point(153, 109)
        t_incercionp1.Margin = New Padding(3, 2, 3, 2)
        t_incercionp1.Name = "t_incercionp1"
        t_incercionp1.PlaceholderText = "Escribe la sentencia "
        t_incercionp1.Size = New Size(96, 30)
        t_incercionp1.TabIndex = 52
        t_incercionp1.Text = "CAMPO:"
        ' 
        ' InsertarCliente
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(b_cancelar)
        Controls.Add(b_borrar)
        Controls.Add(Label4)
        Controls.Add(te)
        Controls.Add(co)
        Controls.Add(nc)
        Controls.Add(fc)
        Controls.Add(b_aceptar)
        Controls.Add(t_incercionp1)
        Name = "InsertarCliente"
        Text = "InsertarCliente"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents b_cancelar As Button
    Friend WithEvents b_borrar As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents te As TextBox
    Friend WithEvents co As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents nc As TextBox
    Friend WithEvents fc As TextBox
    Friend WithEvents b_aceptar As Button
    Friend WithEvents t_incercionp1 As TextBox
End Class
