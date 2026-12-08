<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InsertarMercancia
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
        ca = New TextBox()
        pr = New TextBox()
        Label2 = New Label()
        np = New TextBox()
        cpr = New TextBox()
        b_aceptar = New Button()
        t_incercionP1 = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(89), CByte(71), CByte(17))
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(-80, -1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(961, 87)
        Panel1.TabIndex = 33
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
        Label1.Size = New Size(292, 29)
        Label1.TabIndex = 0
        Label1.Text = "INSERTAR MERCANCIA"
        ' 
        ' b_cancelar
        ' 
        b_cancelar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_cancelar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_cancelar.ForeColor = SystemColors.ButtonHighlight
        b_cancelar.Location = New Point(9, 404)
        b_cancelar.Margin = New Padding(0)
        b_cancelar.Name = "b_cancelar"
        b_cancelar.Size = New Size(98, 37)
        b_cancelar.TabIndex = 47
        b_cancelar.Text = "CANCELAR"
        b_cancelar.UseVisualStyleBackColor = False
        ' 
        ' b_borrar
        ' 
        b_borrar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_borrar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_borrar.ForeColor = SystemColors.ButtonHighlight
        b_borrar.Location = New Point(320, 404)
        b_borrar.Margin = New Padding(0)
        b_borrar.Name = "b_borrar"
        b_borrar.Size = New Size(98, 37)
        b_borrar.TabIndex = 46
        b_borrar.Text = "BORRAR"
        b_borrar.UseVisualStyleBackColor = False
        ' 
        ' ca
        ' 
        ca.BackColor = Color.White
        ca.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ca.ForeColor = SystemColors.InfoText
        ca.Location = New Point(338, 290)
        ca.Margin = New Padding(3, 2, 3, 2)
        ca.Name = "ca"
        ca.Size = New Size(100, 30)
        ca.TabIndex = 44
        ' 
        ' pr
        ' 
        pr.BackColor = Color.White
        pr.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        pr.ForeColor = SystemColors.InfoText
        pr.Location = New Point(338, 239)
        pr.Margin = New Padding(3, 2, 3, 2)
        pr.Name = "pr"
        pr.Size = New Size(100, 30)
        pr.TabIndex = 42
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(519, 203)
        Label2.Margin = New Padding(0)
        Label2.MaximumSize = New Size(500, 500)
        Label2.Name = "Label2"
        Label2.Size = New Size(28, 20)
        Label2.TabIndex = 41
        ' 
        ' np
        ' 
        np.BackColor = Color.White
        np.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        np.ForeColor = SystemColors.InfoText
        np.Location = New Point(338, 189)
        np.Margin = New Padding(3, 2, 3, 2)
        np.Name = "np"
        np.Size = New Size(186, 30)
        np.TabIndex = 40
        ' 
        ' cpr
        ' 
        cpr.BackColor = Color.White
        cpr.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cpr.ForeColor = SystemColors.InfoText
        cpr.Location = New Point(338, 141)
        cpr.Margin = New Padding(3, 2, 3, 2)
        cpr.Name = "cpr"
        cpr.Size = New Size(100, 30)
        cpr.TabIndex = 38
        ' 
        ' b_aceptar
        ' 
        b_aceptar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_aceptar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_aceptar.ForeColor = SystemColors.ButtonHighlight
        b_aceptar.Location = New Point(689, 406)
        b_aceptar.Margin = New Padding(0)
        b_aceptar.Name = "b_aceptar"
        b_aceptar.Size = New Size(102, 35)
        b_aceptar.TabIndex = 35
        b_aceptar.Text = "ACEPTAR"
        b_aceptar.UseVisualStyleBackColor = False
        ' 
        ' t_incercionP1
        ' 
        t_incercionP1.BackColor = Color.Peru
        t_incercionP1.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        t_incercionP1.ForeColor = SystemColors.InfoText
        t_incercionP1.Location = New Point(153, 104)
        t_incercionP1.Margin = New Padding(3, 2, 3, 2)
        t_incercionP1.Name = "t_incercionP1"
        t_incercionP1.PlaceholderText = "Escribe la sentencia "
        t_incercionP1.Size = New Size(96, 30)
        t_incercionP1.TabIndex = 34
        t_incercionP1.Text = "CAMPO:"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(153, 148)
        Label4.Margin = New Padding(0)
        Label4.MaximumSize = New Size(500, 500)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 20)
        Label4.TabIndex = 45
        Label4.Text = "Clave del producto:"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(153, 196)
        Label3.Margin = New Padding(0)
        Label3.MaximumSize = New Size(500, 500)
        Label3.Name = "Label3"
        Label3.Size = New Size(168, 20)
        Label3.TabIndex = 48
        Label3.Text = "Nombre del producto:"
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(153, 239)
        Label5.Margin = New Padding(0)
        Label5.MaximumSize = New Size(500, 500)
        Label5.Name = "Label5"
        Label5.Size = New Size(69, 20)
        Label5.TabIndex = 49
        Label5.Text = "Precio:"
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(153, 290)
        Label6.Margin = New Padding(0)
        Label6.MaximumSize = New Size(500, 500)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 20)
        Label6.TabIndex = 50
        Label6.Text = "Cantidad:"
        ' 
        ' InsertarMercancia
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        Controls.Add(b_cancelar)
        Controls.Add(b_borrar)
        Controls.Add(Label4)
        Controls.Add(ca)
        Controls.Add(pr)
        Controls.Add(Label2)
        Controls.Add(np)
        Controls.Add(cpr)
        Controls.Add(b_aceptar)
        Controls.Add(t_incercionP1)
        Name = "InsertarMercancia"
        Text = "InsertarMercancia"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents b_cancelar As Button
    Friend WithEvents b_borrar As Button
    Friend WithEvents ca As TextBox
    Friend WithEvents pr As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents np As TextBox
    Friend WithEvents cpr As TextBox
    Friend WithEvents b_aceptar As Button
    Friend WithEvents t_incercionP1 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
End Class
