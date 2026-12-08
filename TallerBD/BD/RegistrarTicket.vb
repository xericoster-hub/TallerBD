Imports Npgsql
Imports System.Data

Public Class RegistrarTicket
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Label1 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        b_cancelar = New Button()
        b_borrar = New Button()
        Label4 = New Label()
        total = New TextBox()
        num = New TextBox()
        clave = New TextBox()
        folio = New TextBox()
        b_aceptar = New Button()
        t_incercionp1 = New TextBox()
        b_calcular = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(89), CByte(71), CByte(17))
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(-78, 1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(961, 87)
        Panel1.TabIndex = 65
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
        Label1.Size = New Size(260, 29)
        Label1.TabIndex = 0
        Label1.Text = "REGISTRAR TICKET"
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(214, 302)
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
        Label5.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(155, 243)
        Label5.Margin = New Padding(0)
        Label5.MaximumSize = New Size(500, 500)
        Label5.Name = "Label5"
        Label5.Size = New Size(155, 20)
        Label5.TabIndex = 76
        Label5.Text = "Cantidad vendida:"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(155, 200)
        Label3.Margin = New Padding(0)
        Label3.MaximumSize = New Size(500, 500)
        Label3.Name = "Label3"
        Label3.Size = New Size(155, 20)
        Label3.TabIndex = 75
        Label3.Text = "Clave del producto:"
        ' 
        ' b_cancelar
        ' 
        b_cancelar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_cancelar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_cancelar.ForeColor = SystemColors.ButtonHighlight
        b_cancelar.Location = New Point(9, 415)
        b_cancelar.Margin = New Padding(0)
        b_cancelar.Name = "b_cancelar"
        b_cancelar.Size = New Size(98, 37)
        b_cancelar.TabIndex = 74
        b_cancelar.Text = "CANCELAR"
        b_cancelar.UseVisualStyleBackColor = False
        ' 
        ' b_borrar
        ' 
        b_borrar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_borrar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_borrar.ForeColor = SystemColors.ButtonHighlight
        b_borrar.Location = New Point(336, 415)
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
        Label4.Font = New Font("Bauhaus 93", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(155, 152)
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
        total.Location = New Point(322, 296)
        total.Margin = New Padding(3, 2, 3, 2)
        total.Name = "total"
        total.ReadOnly = True
        total.Size = New Size(100, 30)
        total.TabIndex = 71
        ' 
        ' num
        ' 
        num.BackColor = Color.White
        num.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        num.ForeColor = SystemColors.InfoText
        num.Location = New Point(322, 243)
        num.Margin = New Padding(3, 2, 3, 2)
        num.Name = "num"
        num.Size = New Size(100, 30)
        num.TabIndex = 70
        ' 
        ' clave
        ' 
        clave.BackColor = Color.White
        clave.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        clave.ForeColor = SystemColors.InfoText
        clave.Location = New Point(322, 193)
        clave.Margin = New Padding(3, 2, 3, 2)
        clave.Name = "clave"
        clave.Size = New Size(100, 30)
        clave.TabIndex = 69
        ' 
        ' folio
        ' 
        folio.BackColor = Color.White
        folio.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        folio.ForeColor = SystemColors.InfoText
        folio.Location = New Point(322, 145)
        folio.Margin = New Padding(3, 2, 3, 2)
        folio.Name = "folio"
        folio.Size = New Size(100, 30)
        folio.TabIndex = 68
        ' 
        ' b_aceptar
        ' 
        b_aceptar.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_aceptar.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_aceptar.ForeColor = SystemColors.ButtonHighlight
        b_aceptar.Location = New Point(693, 417)
        b_aceptar.Margin = New Padding(0)
        b_aceptar.Name = "b_aceptar"
        b_aceptar.Size = New Size(102, 35)
        b_aceptar.TabIndex = 67
        b_aceptar.Text = "ACEPTAR"
        b_aceptar.UseVisualStyleBackColor = False
        ' 
        ' t_incercionp1
        ' 
        t_incercionp1.BackColor = Color.Peru
        t_incercionp1.Font = New Font("Verdana", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        t_incercionp1.ForeColor = SystemColors.InfoText
        t_incercionp1.Location = New Point(155, 108)
        t_incercionp1.Margin = New Padding(3, 2, 3, 2)
        t_incercionp1.Name = "t_incercionp1"
        t_incercionp1.PlaceholderText = "Escribe la sentencia "
        t_incercionp1.Size = New Size(96, 30)
        t_incercionp1.TabIndex = 66
        t_incercionp1.Text = "CAMPO:"
        ' 
        ' b_calcular
        ' 
        b_calcular.BackColor = Color.FromArgb(CByte(115), CByte(62), CByte(32))
        b_calcular.Font = New Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        b_calcular.ForeColor = SystemColors.ButtonHighlight
        b_calcular.Location = New Point(447, 296)
        b_calcular.Margin = New Padding(0)
        b_calcular.Name = "b_calcular"
        b_calcular.Size = New Size(98, 37)
        b_calcular.TabIndex = 78
        b_calcular.Text = "CALCULAR"
        b_calcular.UseVisualStyleBackColor = False
        ' 
        ' RegistrarTicket
        ' 
        ClientSize = New Size(804, 461)
        Controls.Add(b_calcular)
        Controls.Add(Panel1)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(b_cancelar)
        Controls.Add(b_borrar)
        Controls.Add(Label4)
        Controls.Add(total)
        Controls.Add(num)
        Controls.Add(clave)
        Controls.Add(folio)
        Controls.Add(b_aceptar)
        Controls.Add(t_incercionp1)
        Name = "RegistrarTicket"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Private Sub b_calcular_Click(sender As Object, e As EventArgs) Handles b_calcular.Click
        If clave.Text = "" Or num.Text = "" Then
            MessageBox.Show("Ingresa la clave del producto y la cantidad")
            Exit Sub
        End If

        Dim claveArt As Integer
        Dim cantidad As Integer

        If Not Integer.TryParse(clave.Text, claveArt) OrElse Not Integer.TryParse(num.Text, cantidad) Then
            MessageBox.Show("La clave y la cantidad deben ser números enteros")
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                ' Ejecuta la función escalar creada en PostgreSQL
                Dim consulta As String = "SELECT fn_calcular_total(@clave, @cantidad)"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@clave", claveArt)
                    comando.Parameters.AddWithValue("@cantidad", cantidad)

                    Dim resultado As Object = comando.ExecuteScalar()
                    total.Text = resultado.ToString()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al calcular total: " & ex.Message)
        End Try
    End Sub

    Private Sub b_aceptar_Click(sender As Object, e As EventArgs) Handles b_aceptar.Click
        If folio.Text = "" Or clave.Text = "" Or num.Text = "" Then
            MessageBox.Show("Completa el folio del cliente, la clave del producto y la cantidad")
            Exit Sub
        End If

        Dim folioCliente As Integer
        Dim claveArt As Integer
        Dim cantidad As Integer

        If Not Integer.TryParse(folio.Text, folioCliente) OrElse
           Not Integer.TryParse(clave.Text, claveArt) OrElse
           Not Integer.TryParse(num.Text, cantidad) Then
            MessageBox.Show("El folio, la clave y la cantidad deben ser números enteros")
            Exit Sub
        End If

        If folioCliente <= 0 OrElse claveArt <= 0 OrElse cantidad <= 0 Then
            MessageBox.Show("No se permiten números negativos ni ceros en el ticket.")
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()


                Using transaccion As NpgsqlTransaction = cn.BeginTransaction()
                    Try

                        Dim consulta As String = "CALL sp_registrar_venta(@folio, @clave, @cantidad)"

                        Using comando As New NpgsqlCommand(consulta, cn, transaccion)
                            comando.Parameters.AddWithValue("@folio", folioCliente)
                            comando.Parameters.AddWithValue("@clave", claveArt)
                            comando.Parameters.AddWithValue("@cantidad", cantidad)

                            comando.ExecuteNonQuery()
                        End Using

                        transaccion.Commit()
                        MessageBox.Show("Venta registrada y stock descontado correctamente")

                        Tickets.Show()
                        Me.Close()

                    Catch exTrans As Exception
                        transaccion.Rollback()
                        MessageBox.Show("Venta cancelada: " & exTrans.Message)
                    End Try
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error de conexión: " & ex.Message)
        End Try
    End Sub

    Private Sub b_borrar_Click(sender As Object, e As EventArgs) Handles b_borrar.Click
        folio.Clear()
        clave.Clear()
        num.Clear()
        total.Clear()
        folio.Focus()
    End Sub

    Private Sub b_cancelar_Click(sender As Object, e As EventArgs) Handles b_cancelar.Click
        Tickets.Show()
        Me.Close()
    End Sub
End Class