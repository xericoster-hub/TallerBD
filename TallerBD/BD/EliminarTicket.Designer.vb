<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EliminarTicket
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
        b_eliminar = New Button()
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        total = New TextBox()
        num = New TextBox()
        clave = New TextBox()
        folio = New TextBox()
        Label2 = New Label()
        nticket = New TextBox()
        consulta_b = New Button()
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
        Panel1.TabIndex = 101
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Bauhaus 93", 21F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(331, 27)
        Label1.Margin = New Padding(0)
        Label1.MaximumSize = New Size(500, 500)
        Label1.Name = "Label1"
        Label1.Size = New Size(240, 29)
        Label1.TabIndex = 0
        Label1.Text = "ELIMINAR TICKET"
        ' 
        ' b_cancelar
        ' 
        b_cancelar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_cancelar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_cancelar.ForeColor = SystemColors.ButtonHighlight
        b_cancelar.Location = New Point(20, 407)
        b_cancelar.Margin = New Padding(0)
        b_cancelar.Name = "b_cancelar"
        b_cancelar.Size = New Size(98, 37)
        b_cancelar.TabIndex = 104
        b_cancelar.Text = "CANCELAR"
        b_cancelar.UseVisualStyleBackColor = False
        ' 
        ' b_eliminar
        ' 
        b_eliminar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_eliminar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_eliminar.ForeColor = SystemColors.ButtonHighlight
        b_eliminar.Location = New Point(681, 403)
        b_eliminar.Margin = New Padding(0)
        b_eliminar.Name = "b_eliminar"
        b_eliminar.Size = New Size(110, 41)
        b_eliminar.TabIndex = 102
        b_eliminar.Text = "ELIMINAR"
        b_eliminar.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(321, 318)
        Label6.Margin = New Padding(0)
        Label6.MaximumSize = New Size(500, 500)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 20)
        Label6.TabIndex = 112
        Label6.Text = "Total:"
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(262, 259)
        Label5.Margin = New Padding(0)
        Label5.MaximumSize = New Size(500, 500)
        Label5.Name = "Label5"
        Label5.Size = New Size(155, 20)
        Label5.TabIndex = 111
        Label5.Text = "Cantidad vendida:"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(262, 216)
        Label3.Margin = New Padding(0)
        Label3.MaximumSize = New Size(500, 500)
        Label3.Name = "Label3"
        Label3.Size = New Size(155, 20)
        Label3.TabIndex = 110
        Label3.Text = "Clave del producto:"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(262, 168)
        Label4.Margin = New Padding(0)
        Label4.MaximumSize = New Size(500, 500)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 20)
        Label4.TabIndex = 109
        Label4.Text = "Folio del cliente:"
        ' 
        ' total
        ' 
        total.BackColor = Color.White
        total.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        total.ForeColor = SystemColors.InfoText
        total.Location = New Point(429, 312)
        total.Margin = New Padding(3, 2, 3, 2)
        total.Name = "total"
        total.ReadOnly = True
        total.Size = New Size(100, 30)
        total.TabIndex = 108
        ' 
        ' num
        ' 
        num.BackColor = Color.White
        num.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        num.ForeColor = SystemColors.InfoText
        num.Location = New Point(429, 259)
        num.Margin = New Padding(3, 2, 3, 2)
        num.Name = "num"
        num.Size = New Size(100, 30)
        num.TabIndex = 107
        ' 
        ' clave
        ' 
        clave.BackColor = Color.White
        clave.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        clave.ForeColor = SystemColors.InfoText
        clave.Location = New Point(429, 209)
        clave.Margin = New Padding(3, 2, 3, 2)
        clave.Name = "clave"
        clave.Size = New Size(100, 30)
        clave.TabIndex = 106
        ' 
        ' folio
        ' 
        folio.BackColor = Color.White
        folio.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        folio.ForeColor = SystemColors.InfoText
        folio.Location = New Point(429, 161)
        folio.Margin = New Padding(3, 2, 3, 2)
        folio.Name = "folio"
        folio.Size = New Size(100, 30)
        folio.TabIndex = 105
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(262, 121)
        Label2.Margin = New Padding(0)
        Label2.MaximumSize = New Size(500, 500)
        Label2.Name = "Label2"
        Label2.Size = New Size(155, 20)
        Label2.TabIndex = 114
        Label2.Text = "Numero de ticket:"
        ' 
        ' nticket
        ' 
        nticket.BackColor = Color.White
        nticket.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        nticket.ForeColor = SystemColors.InfoText
        nticket.Location = New Point(429, 111)
        nticket.Margin = New Padding(3, 2, 3, 2)
        nticket.Name = "nticket"
        nticket.Size = New Size(100, 30)
        nticket.TabIndex = 115
        ' 
        ' consulta_b
        ' 
        consulta_b.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        consulta_b.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        consulta_b.ForeColor = SystemColors.ButtonHighlight
        consulta_b.Location = New Point(563, 106)
        consulta_b.Margin = New Padding(0)
        consulta_b.Name = "consulta_b"
        consulta_b.Size = New Size(102, 35)
        consulta_b.TabIndex = 116
        consulta_b.Text = "CONSULTAR"
        consulta_b.UseVisualStyleBackColor = False
        ' 
        ' EliminarTicket
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(consulta_b)
        Controls.Add(nticket)
        Controls.Add(Label2)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Label4)
        Controls.Add(total)
        Controls.Add(num)
        Controls.Add(clave)
        Controls.Add(folio)
        Controls.Add(Panel1)
        Controls.Add(b_cancelar)
        Controls.Add(b_eliminar)
        Name = "EliminarTicket"
        Text = "EliminarTicket"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents b_cancelar As Button
    Friend WithEvents b_eliminar As Button
    Friend WithEvents b_calcular As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents total As TextBox
    Friend WithEvents num As TextBox
    Friend WithEvents clave As TextBox
    Friend WithEvents folio As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents nticket As TextBox
    Friend WithEvents consulta_b As Button
End Class
