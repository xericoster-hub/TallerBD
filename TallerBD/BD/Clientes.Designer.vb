<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Clientes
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
        eliminar_b = New Button()
        modificar_b = New Button()
        b_regresar = New Button()
        Label2 = New Label()
        DataGridView1 = New DataGridView()
        consultar_b = New Button()
        insertar_b = New Button()
        Panel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(89), CByte(71), CByte(17))
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(-3, 1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(806, 83)
        Panel1.TabIndex = 26
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Bauhaus 93", 21F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(341, 19)
        Label1.Margin = New Padding(0)
        Label1.MaximumSize = New Size(500, 500)
        Label1.Name = "Label1"
        Label1.Size = New Size(129, 40)
        Label1.TabIndex = 0
        Label1.Text = "CLIENTES"
        ' 
        ' eliminar_b
        ' 
        eliminar_b.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        eliminar_b.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        eliminar_b.ForeColor = SystemColors.ButtonHighlight
        eliminar_b.Location = New Point(68, 304)
        eliminar_b.Margin = New Padding(0)
        eliminar_b.Name = "eliminar_b"
        eliminar_b.Size = New Size(98, 37)
        eliminar_b.TabIndex = 33
        eliminar_b.Text = "ELIMINAR"
        eliminar_b.UseVisualStyleBackColor = False
        ' 
        ' modificar_b
        ' 
        modificar_b.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        modificar_b.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        modificar_b.ForeColor = SystemColors.ButtonHighlight
        modificar_b.Location = New Point(68, 246)
        modificar_b.Margin = New Padding(0)
        modificar_b.Name = "modificar_b"
        modificar_b.Size = New Size(98, 37)
        modificar_b.TabIndex = 32
        modificar_b.Text = "MODIFICAR"
        modificar_b.UseVisualStyleBackColor = False
        ' 
        ' b_regresar
        ' 
        b_regresar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_regresar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_regresar.ForeColor = SystemColors.ButtonHighlight
        b_regresar.Location = New Point(9, 377)
        b_regresar.Margin = New Padding(0)
        b_regresar.Name = "b_regresar"
        b_regresar.Size = New Size(98, 37)
        b_regresar.TabIndex = 31
        b_regresar.Text = "REGRESAR"
        b_regresar.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Bauhaus 93", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(9, 87)
        Label2.Name = "Label2"
        Label2.Size = New Size(232, 21)
        Label2.TabIndex = 30
        Label2.Text = "SELECCIONA UNA OPCIÓN:"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = SystemColors.ControlLightLight
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.GridColor = SystemColors.Menu
        DataGridView1.Location = New Point(284, 106)
        DataGridView1.Margin = New Padding(3, 2, 3, 2)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(488, 308)
        DataGridView1.TabIndex = 29
        ' 
        ' consultar_b
        ' 
        consultar_b.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        consultar_b.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        consultar_b.ForeColor = SystemColors.ButtonHighlight
        consultar_b.Location = New Point(68, 131)
        consultar_b.Margin = New Padding(0)
        consultar_b.Name = "consultar_b"
        consultar_b.Size = New Size(98, 37)
        consultar_b.TabIndex = 28
        consultar_b.Text = "CONSULTAR"
        consultar_b.UseVisualStyleBackColor = False
        ' 
        ' insertar_b
        ' 
        insertar_b.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        insertar_b.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        insertar_b.ForeColor = SystemColors.ButtonHighlight
        insertar_b.Location = New Point(68, 187)
        insertar_b.Margin = New Padding(0)
        insertar_b.Name = "insertar_b"
        insertar_b.Size = New Size(98, 37)
        insertar_b.TabIndex = 27
        insertar_b.Text = "INSERTAR"
        insertar_b.UseVisualStyleBackColor = False
        ' 
        ' Clientes
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        Controls.Add(eliminar_b)
        Controls.Add(modificar_b)
        Controls.Add(b_regresar)
        Controls.Add(Label2)
        Controls.Add(DataGridView1)
        Controls.Add(consultar_b)
        Controls.Add(insertar_b)
        Name = "Clientes"
        Text = "Clientes"
        Panel1.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents eliminar_b As Button
    Friend WithEvents modificar_b As Button
    Friend WithEvents b_regresar As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents consultar_b As Button
    Friend WithEvents insertar_b As Button
End Class
