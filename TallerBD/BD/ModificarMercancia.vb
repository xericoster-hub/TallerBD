Imports Npgsql
Imports System.Data
Public Class ModificarMercancia
    Private Sub consulta_b_Click(sender As Object, e As EventArgs) Handles consulta_b.Click
        If cpr.Text = "" Then
            MessageBox.Show("Ingresa la clave del producto que deseas buscar")
            Exit Sub
        End If

        Dim clave As Integer
        If Not Integer.TryParse(cpr.Text, clave) Then
            MessageBox.Show("La clave debe ser un número entero")
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Dim consulta As String = "SELECT producto, precio, cantidad FROM mercancia WHERE clave_art = @clave"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@clave", clave)

                    Using lector As NpgsqlDataReader = comando.ExecuteReader()
                        If lector.Read() Then
                            np.Text = lector("producto").ToString()
                            pr.Text = lector("precio").ToString()
                            ca.Text = lector("cantidad").ToString()
                            cpr.Enabled = False
                        Else
                            MessageBox.Show("No se encontró ninguna mercancía con esa clave")
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al consultar: " & ex.Message)
        End Try
    End Sub

    Private Sub b_guardar_Click(sender As Object, e As EventArgs) Handles b_guardar.Click
        If cpr.Text = "" Or np.Text = "" Or pr.Text = "" Or ca.Text = "" Then
            MessageBox.Show("Completa todos los campos")
            Exit Sub
        End If

        Dim clave As Integer
        Dim precio As Decimal
        Dim cantidad As Integer

        If Not Integer.TryParse(cpr.Text, clave) OrElse
           Not Integer.TryParse(ca.Text, cantidad) Then
            MessageBox.Show("La clave y la cantidad deben ser números enteros.")
            Exit Sub
        End If

        If Not Decimal.TryParse(pr.Text, precio) Then
            MessageBox.Show("El precio debe ser un número válido (puede llevar decimales).")
            Exit Sub
        End If

        If clave <= 0 OrElse precio <= 0 OrElse cantidad < 0 Then
            MessageBox.Show("No se aceptan números negativos ni cero en clave o precio.")
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Dim consulta As String = "UPDATE mercancia SET producto = @producto, precio = @precio, cantidad = @cantidad WHERE clave_art = @clave"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@clave", clave)
                    comando.Parameters.AddWithValue("@producto", np.Text)
                    comando.Parameters.AddWithValue("@precio", precio)
                    comando.Parameters.AddWithValue("@cantidad", cantidad)

                    Dim filasAfectadas As Integer = comando.ExecuteNonQuery()

                    If filasAfectadas > 0 Then
                        MessageBox.Show("Mercancía actualizada correctamente")
                        mercancias.Show()
                        Me.Close()
                    Else
                        MessageBox.Show("No se encontró la clave para actualizar")
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al modificar: " & ex.Message)
        End Try
    End Sub

    Private Sub b_borrar_Click(sender As Object, e As EventArgs) Handles b_borrar.Click
        cpr.Clear()
        np.Clear()
        pr.Clear()
        ca.Clear()
        cpr.Enabled = True
        cpr.Focus()
    End Sub

    Private Sub b_cancelar_Click(sender As Object, e As EventArgs) Handles b_cancelar.Click
        mercancias.Show()
        Me.Close()
    End Sub
End Class