Imports Npgsql
Imports System.Data
Public Class ModificarCliente
    Private Sub consulta_b_Click(sender As Object, e As EventArgs) Handles consulta_b.Click
        If fc.Text = "" Then
            MessageBox.Show("Ingresa el folio del cliente que deseas buscar")
            Exit Sub
        End If

        Dim folio As Integer
        If Not Integer.TryParse(fc.Text, folio) Then
            MessageBox.Show("El folio debe ser un número entero")
            Exit Sub
        End If

        If folio <= 0 Then
            MessageBox.Show("El folio del cliente debe ser mayor a 0 (no se aceptan negativos).")
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Dim consulta As String = "SELECT nombre, correo, telefono FROM cliente WHERE folio = @folio"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@folio", folio)

                    Using lector As NpgsqlDataReader = comando.ExecuteReader()
                        If lector.Read() Then
                            nc.Text = lector("nombre").ToString()
                            co.Text = lector("correo").ToString()
                            te.Text = lector("telefono").ToString()
                            fc.Enabled = False ' Bloquea el folio mientras editas
                        Else
                            MessageBox.Show("No se encontró ningún cliente con ese folio")
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al consultar cliente: " & ex.Message)
        End Try
    End Sub

    Private Sub b_guardar_Click(sender As Object, e As EventArgs) Handles b_guardar.Click
        If fc.Text = "" Or nc.Text = "" Or co.Text = "" Or te.Text = "" Then
            MessageBox.Show("Completa todos los campos")
            Exit Sub
        End If

        Dim folio As Integer
        If Not Integer.TryParse(fc.Text, folio) Then
            MessageBox.Show("El folio debe ser un número entero")
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Dim consulta As String = "UPDATE cliente SET nombre = @nombre, correo = @correo, telefono = @telefono WHERE folio = @folio"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@folio", folio)
                    comando.Parameters.AddWithValue("@nombre", nc.Text)
                    comando.Parameters.AddWithValue("@correo", co.Text)
                    comando.Parameters.AddWithValue("@telefono", te.Text)

                    Dim filasAfectadas As Integer = comando.ExecuteNonQuery()

                    If filasAfectadas > 0 Then
                        MessageBox.Show("Cliente actualizado correctamente")
                        Clientes.Show()
                        Me.Close()
                    Else
                        MessageBox.Show("No se encontró el folio para actualizar")
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al modificar cliente: " & ex.Message)
        End Try
    End Sub

    Private Sub b_borrar_Click(sender As Object, e As EventArgs) Handles b_borrar.Click
        fc.Clear()
        nc.Clear()
        co.Clear()
        te.Clear()
        fc.Enabled = True
        fc.Focus()
    End Sub

    Private Sub b_cancelar_Click(sender As Object, e As EventArgs) Handles b_cancelar.Click
        Clientes.Show()
        Me.Close()
    End Sub

    Private Sub te_KeyPress(sender As Object, e As KeyPressEventArgs) Handles te.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then e.Handled = True
    End Sub
End Class