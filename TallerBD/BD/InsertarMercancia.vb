Imports Npgsql
Imports System.Data
Public Class InsertarMercancia
    Private Sub b_aceptar_Click(sender As Object, e As EventArgs) Handles b_aceptar.Click
        If cpr.Text = "" Or pr.Text = "" Or
            np.Text = "" Or ca.Text = "" Then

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

                Dim consulta As String = "INSERT INTO mercancia (clave_art, producto, precio, cantidad) VALUES (@clave, @producto, @precio, @cantidad)"

                Using comando As New NpgsqlCommand(consulta, cn)

                    comando.Parameters.AddWithValue("@clave", clave)
                    comando.Parameters.AddWithValue("@producto", np.Text)
                    comando.Parameters.AddWithValue("@precio", precio)
                    comando.Parameters.AddWithValue("@cantidad", cantidad)

                    comando.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Mercancía registrada correctamente")

            Me.Close()
            mercancias.Show()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub b_borrar_Click(sender As Object, e As EventArgs) Handles b_borrar.Click
        cpr.Clear()
        np.Clear()
        pr.Clear()
        ca.Clear()
    End Sub

    Private Sub b_cancelar_Click(sender As Object, e As EventArgs) Handles b_cancelar.Click
        mercancias.Show()
        Me.Close()
    End Sub

End Class