Imports Npgsql
Imports System.Data

Public Class EliminarTicket

    Private Sub consulta_b_Click(sender As Object, e As EventArgs) Handles consulta_b.Click
        If nticket.Text = "" Then
            MessageBox.Show("Ingresa el número de ticket que deseas buscar")
            Exit Sub
        End If

        Dim numTicket As Integer
        If Not Integer.TryParse(nticket.Text, numTicket) Then
            MessageBox.Show("El número de ticket debe ser un número entero")
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Dim consulta As String = "SELECT folio, clave_art, num_art, total FROM ticket WHERE num_ticket = @ticket"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@ticket", numTicket)

                    Using lector As NpgsqlDataReader = comando.ExecuteReader()
                        If lector.Read() Then
                            folio.Text = lector("folio").ToString()
                            clave.Text = lector("clave_art").ToString()
                            num.Text = lector("num_art").ToString()
                            total.Text = lector("total").ToString()

                            ' Bloqueamos los campos informativos
                            folio.Enabled = False
                            clave.Enabled = False
                            num.Enabled = False
                            total.Enabled = False
                        Else
                            MessageBox.Show("No se encontró ningún ticket con ese número")
                            folio.Clear()
                            clave.Clear()
                            num.Clear()
                            total.Clear()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al consultar ticket: " & ex.Message)
        End Try
    End Sub

    Private Sub b_eliminar_Click(sender As Object, e As EventArgs) Handles b_eliminar.Click
        If nticket.Text = "" Then
            MessageBox.Show("Ingresa o consulta el número de ticket a eliminar")
            Exit Sub
        End If

        Dim numTicket As Integer
        If Not Integer.TryParse(nticket.Text, numTicket) Then
            MessageBox.Show("El número de ticket debe ser un número entero")
            Exit Sub
        End If

        Dim confirmar As DialogResult = MessageBox.Show(
            "¿Estás seguro de cancelar este ticket? Se devolverán los artículos al inventario.",
            "Confirmar cancelación de venta",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If confirmar = DialogResult.No Then
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Using transaccion As NpgsqlTransaction = cn.BeginTransaction()
                    Try

                        Dim consulta As String = "DELETE FROM ticket WHERE num_ticket = @ticket"

                        Using comando As New NpgsqlCommand(consulta, cn, transaccion)
                            comando.Parameters.AddWithValue("@ticket", numTicket)
                            Dim filas As Integer = comando.ExecuteNonQuery()

                            If filas > 0 Then
                                transaccion.Commit()
                                MessageBox.Show("Ticket eliminado y stock devuelto al inventario correctamente")
                                Tickets.Show()
                                Me.Close()
                            Else
                                transaccion.Rollback()
                                MessageBox.Show("No se encontró ningún ticket con ese número")
                            End If
                        End Using

                    Catch exTrans As Exception
                        transaccion.Rollback()
                        MessageBox.Show("Error al cancelar ticket (Rollback): " & exTrans.Message)
                    End Try
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error de conexión: " & ex.Message)
        End Try
    End Sub

    Private Sub b_cancelar_Click(sender As Object, e As EventArgs) Handles b_cancelar.Click
        Tickets.Show()
        Me.Close()
    End Sub

End Class