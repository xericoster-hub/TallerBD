<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Inicio
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        EtiBienvenida = New Label()
        b_mercancias = New Button()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        Panel1 = New Panel()
        Label2 = New Label()
        b_clientes = New Button()
        b_tickets = New Button()
        Label1 = New Label()
        b_salida = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' EtiBienvenida
        ' 
        EtiBienvenida.BackColor = Color.Transparent
        EtiBienvenida.Font = New Font("Bauhaus 93", 21F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        EtiBienvenida.ForeColor = Color.White
        EtiBienvenida.Location = New Point(204, 8)
        EtiBienvenida.Margin = New Padding(0)
        EtiBienvenida.MaximumSize = New Size(500, 500)
        EtiBienvenida.Name = "EtiBienvenida"
        EtiBienvenida.Size = New Size(326, 40)
        EtiBienvenida.TabIndex = 0
        EtiBienvenida.Text = "BIENVENIDO A SUPERMEX"
        ' 
        ' b_mercancias
        ' 
        b_mercancias.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_mercancias.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_mercancias.ForeColor = SystemColors.ButtonHighlight
        b_mercancias.Location = New Point(312, 144)
        b_mercancias.Margin = New Padding(0)
        b_mercancias.Name = "b_mercancias"
        b_mercancias.Size = New Size(98, 37)
        b_mercancias.TabIndex = 1
        b_mercancias.Text = "MERCANCIA"
        b_mercancias.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(89), CByte(71), CByte(17))
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(EtiBienvenida)
        Panel1.Location = New Point(0, 1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(736, 80)
        Panel1.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BorderStyle = BorderStyle.FixedSingle
        Label2.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(231, 48)
        Label2.Name = "Label2"
        Label2.Size = New Size(267, 20)
        Label2.TabIndex = 1
        Label2.Text = "Sistema de gestión de supermercado"
        ' 
        ' b_clientes
        ' 
        b_clientes.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_clientes.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_clientes.ForeColor = SystemColors.ButtonHighlight
        b_clientes.Location = New Point(312, 227)
        b_clientes.Margin = New Padding(0)
        b_clientes.Name = "b_clientes"
        b_clientes.Size = New Size(98, 37)
        b_clientes.TabIndex = 6
        b_clientes.Text = "CLIENTES"
        b_clientes.UseVisualStyleBackColor = False
        ' 
        ' b_tickets
        ' 
        b_tickets.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_tickets.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_tickets.ForeColor = SystemColors.ButtonHighlight
        b_tickets.Location = New Point(312, 306)
        b_tickets.Margin = New Padding(0)
        b_tickets.Name = "b_tickets"
        b_tickets.Size = New Size(98, 37)
        b_tickets.TabIndex = 8
        b_tickets.Text = "TICKETS"
        b_tickets.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Bauhaus 93", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(255, 100)
        Label1.Name = "Label1"
        Label1.Size = New Size(211, 21)
        Label1.TabIndex = 9
        Label1.Text = "SELECCIONA UNA TABLA:"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' b_salida
        ' 
        b_salida.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_salida.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_salida.ForeColor = SystemColors.ButtonHighlight
        b_salida.Location = New Point(627, 343)
        b_salida.Margin = New Padding(0)
        b_salida.Name = "b_salida"
        b_salida.Size = New Size(98, 37)
        b_salida.TabIndex = 21
        b_salida.Text = "SALIR"
        b_salida.UseVisualStyleBackColor = False
        ' 
        ' Inicio
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(242), CByte(241), CByte(220))
        ClientSize = New Size(734, 389)
        Controls.Add(b_salida)
        Controls.Add(Label1)
        Controls.Add(b_tickets)
        Controls.Add(b_clientes)
        Controls.Add(Panel1)
        Controls.Add(b_mercancias)
        ForeColor = SystemColors.ActiveCaptionText
        Name = "Inicio"
        Text = "Inicio"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents EtiBienvenida As Label
    Friend WithEvents b_mercancias As Button
    Friend WithEvents b_clientes As Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel1 As Panel
    Friend WithEvents b_insertar As Button
    Friend WithEvents b_tickets As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents b_salida As Button
    Friend WithEvents Label2 As Label

End Class
