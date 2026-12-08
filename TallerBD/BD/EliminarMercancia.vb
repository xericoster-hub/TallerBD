Imports Npgsql
Imports System.Data
Public Class EliminarMercancia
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
                            np.Enabled = False
                            pr.Enabled = False
                            ca.Enabled = False
                        Else
                            MessageBox.Show("No se encontró ninguna mercancía con esa clave")
                            np.Clear()
                            pr.Clear()
                            ca.Clear()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al consultar: " & ex.Message)
        End Try
    End Sub

    Private Sub b_eliminar_Click(sender As Object, e As EventArgs) Handles b_eliminar.Click
        If cpr.Text = "" Then
            MessageBox.Show("Ingresa o consulta la clave del producto a eliminar")
            Exit Sub
        End If

        Dim clave As Integer
        If Not Integer.TryParse(cpr.Text, clave) Then
            MessageBox.Show("La clave debe ser un número entero")
            Exit Sub
        End If

        Dim confirmar As DialogResult = MessageBox.Show("¿Estás seguro de eliminar este producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirmar = DialogResult.No Then
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()


                Dim consulta As String = "DELETE FROM mercancia WHERE clave_art = @clave"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@clave", clave)
                    Dim filas As Integer = comando.ExecuteNonQuery()

                    If filas > 0 Then
                        MessageBox.Show("Mercancía eliminada correctamente")
                        mercancias.Show()
                        Me.Close()
                    Else
                        MessageBox.Show("No se encontró ninguna mercancía con esa clave")
                    End If
                End Using
            End Using

        Catch ex As NpgsqlException When ex.ErrorCode = 23503

            Dim respuesta As DialogResult = MessageBox.Show(
                "No se puede eliminar esta mercancía porque tiene tickets relacionados." & vbCrLf & vbCrLf &
                "¿Deseas eliminar también los tickets asociados y borrar el producto?",
                "Llave foránea detectada",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

            If respuesta = DialogResult.Yes Then
                EliminarConRelaciones(clave)
            End If

        Catch ex As Exception
            MessageBox.Show("Error al eliminar: " & ex.Message)
        End Try
    End Sub

    Private Sub EliminarConRelaciones(clave As Integer)
        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()


                Using transaccion As NpgsqlTransaction = cn.BeginTransaction()
                    Try

                        Dim sqlTickets As String = "DELETE FROM ticket WHERE clave_art = @clave"
                        Using cmdTickets As New NpgsqlCommand(sqlTickets, cn, transaccion)
                            cmdTickets.Parameters.AddWithValue("@clave", clave)
                            cmdTickets.ExecuteNonQuery()
                        End Using


                        Dim sqlMercancia As String = "DELETE FROM mercancia WHERE clave_art = @clave"
                        Using cmdMercancia As New NpgsqlCommand(sqlMercancia, cn, transaccion)
                            cmdMercancia.Parameters.AddWithValue("@clave", clave)
                            cmdMercancia.ExecuteNonQuery()
                        End Using


                        transaccion.Commit()

                        MessageBox.Show("Se eliminaron los tickets relacionados y la mercancía correctamente")
                        mercancias.Show()
                        Me.Close()

                    Catch exTrans As Exception

                        transaccion.Rollback()
                        MessageBox.Show("Error durante la eliminación en cascada: " & exTrans.Message)
                    End Try
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error de conexión: " & ex.Message)
        End Try
    End Sub

    Private Sub b_cancelar_Click(sender As Object, e As EventArgs) Handles b_cancelar.Click
        mercancias.Show()
        Me.Close()
    End Sub
End Class