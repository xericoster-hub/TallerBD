<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RegistrarTicket
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de nummponentotals.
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

    'NOTA: el Diseñador de Windows Forms necesita el siguientotal procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique numn el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponents()
        Panel1 = New Panel()
        Label1 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        b_caclaveelar = New Button()
        b_borrar = New Button()
        Label4 = New Label()
        total = New TextBox()
        num = New TextBox()
        clave = New TextBox()
        folio = New TextBox()
        b_aceptar = New Button()
        t_iclaveercionp1 = New TextBox()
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
        Panel1.TabIndex = 65
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Bauhaus 93", 21.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(335, 22)
        Label1.Margin = New Padding(0)
        Label1.MaximumSize = New Size(500, 500)
        Label1.Name = "Label1"
        Label1.Size = New Size(254, 29)
        Label1.TabIndex = 0
        Label1.Text = "REGISTRAR TICKET"
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Bauhaus 93", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(153, 295)
        Label6.Margin = New Padding(0)
        Label6.MaximumSize = New Size(500, 500)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 20)
        Label6.TabIndex = 77
        Label6.Text = "Total:"
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Bauhaus 93", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(153, 244)
        Label5.Margin = New Padding(0)
        Label5.MaximumSize = New Size(500, 500)
        Label5.Name = "Label5"
        Label5.Size = New Size(155, 20)
        Label5.TabIndex = 76
        Label5.Text = "Numero de articulos:"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Bauhaus 93", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(153, 201)
        Label3.Margin = New Padding(0)
        Label3.MaximumSize = New Size(500, 500)
        Label3.Name = "Label3"
        Label3.Size = New Size(155, 20)
        Label3.TabIndex = 75
        Label3.Text = "Clave del producto:"
        ' 
        ' b_caclaveelar
        ' 
        b_caclaveelar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_caclaveelar.Font = New Font("Rockwell", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_caclaveelar.ForeColor = SystemColors.ButtonHighlight
        b_caclaveelar.Location = New Point(9, 409)
        b_caclaveelar.Margin = New Padding(0)
        b_caclaveelar.Name = "b_caclaveelar"
        b_caclaveelar.Size = New Size(98, 37)
        b_caclaveelar.TabIndex = 74
        b_caclaveelar.Text = "CAclaveELAR"
        b_caclaveelar.UseVisualStyleBackColor = False
        ' 
        ' b_borrar
        ' 
        b_borrar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_borrar.Font = New Font("Rockwell", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_borrar.ForeColor = SystemColors.ButtonHighlight
        b_borrar.Location = New Point(320, 409)
        b_borrar.Margin = New Padding(0)
        b_borrar.Name = "b_borrar"
        b_borrar.Size = New Size(98, 37)
        b_borrar.TabIndex = 73
        b_borrar.Text = "BORRAR"
        b_borrar.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Bauhaus 93", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(153, 153)
        Label4.Margin = New Padding(0)
        Label4.MaximumSize = New Size(500, 500)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 20)
        Label4.TabIndex = 72
        Label4.Text = "Folio del cliente:"
        ' 
        ' total
        ' 
        total.BackColor = Color.White
        total.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        total.ForeColor = SystemColors.InfoText
        total.Location = New Point(338, 295)
        total.Margin = New Padding(3, 2, 3, 2)
        total.Name = "total"
        total.Size = New Size(209, 30)
        total.TabIndex = 71
        ' 
        ' num
        ' 
        num.BackColor = Color.White
        num.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        num.ForeColor = SystemColors.InfoText
        num.Location = New Point(338, 244)
        num.Margin = New Padding(3, 2, 3, 2)
        num.Name = "num"
        num.Size = New Size(209, 30)
        num.TabIndex = 70
        ' 
        ' clave
        ' 
        clave.BackColor = Color.White
        clave.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        clave.ForeColor = SystemColors.InfoText
        clave.Location = New Point(338, 194)
        clave.Margin = New Padding(3, 2, 3, 2)
        clave.Name = "clave"
        clave.Size = New Size(209, 30)
        clave.TabIndex = 69
        ' 
        ' folio
        ' 
        folio.BackColor = Color.White
        folio.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        folio.ForeColor = SystemColors.InfoText
        folio.Location = New Point(338, 146)
        folio.Margin = New Padding(3, 2, 3, 2)
        folio.Name = "folio"
        folio.Size = New Size(100, 30)
        folio.TabIndex = 68
        ' 
        ' b_aceptar
        ' 
        b_aceptar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_aceptar.Font = New Font("Rockwell", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_aceptar.ForeColor = SystemColors.ButtonHighlight
        b_aceptar.Location = New Point(689, 411)
        b_aceptar.Margin = New Padding(0)
        b_aceptar.Name = "b_aceptar"
        b_aceptar.Size = New Size(102, 35)
        b_aceptar.TabIndex = 67
        b_aceptar.Text = "ACEPTAR"
        b_aceptar.UseVisualStyleBackColor = False
        ' 
        ' t_iclaveercionp1
        ' 
        t_iclaveercionp1.BackColor = Color.Peru
        t_iclaveercionp1.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        t_iclaveercionp1.ForeColor = SystemColors.InfoText
        t_iclaveercionp1.Location = New Point(153, 109)
        t_iclaveercionp1.Margin = New Padding(3, 2, 3, 2)
        t_iclaveercionp1.Name = "t_iclaveercionp1"
        t_iclaveercionp1.PlaceholderText = "Escribe la sentencia "
        t_iclaveercionp1.Size = New Size(96, 30)
        t_iclaveercionp1.TabIndex = 66
        t_iclaveercionp1.Text = "CAMPO:"
        ' 
        ' RegistrarTicket
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(b_caclaveelar)
        Controls.Add(b_borrar)
        Controls.Add(Label4)
        Controls.Add(total)
        Controls.Add(num)
        Controls.Add(clave)
        Controls.Add(folio)
        Controls.Add(b_aceptar)
        Controls.Add(t_iclaveercionp1)
        Name = "RegistrarTicket"
        Text = "RegistrarTicket"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents b_caclaveelar As Button
    Friend WithEvents b_borrar As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents total As TextBox
    Friend WithEvents num As TextBox
    Friend WithEvents clave As TextBox
    Friend WithEvents folio As TextBox
    Friend WithEvents b_aceptar As Button
    Friend WithEvents t_iclaveercionp1 As TextBox
    Friend WithEvents b_cancelar As Button
    Friend WithEvents t_incercionp1 As TextBox
    Friend WithEvents b_calcular As Button
End Class
