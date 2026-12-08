Imports Npgsql
Imports System.Data
Public Class EliminarCliente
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

                            nc.Enabled = False
                            co.Enabled = False
                            te.Enabled = False
                        Else
                            MessageBox.Show("No se encontró ningún cliente con ese folio")
                            nc.Clear()
                            co.Clear()
                            te.Clear()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al consultar cliente: " & ex.Message)
        End Try
    End Sub

    Private Sub b_eliminar_Click(sender As Object, e As EventArgs) Handles b_eliminar.Click
        If fc.Text = "" Then
            MessageBox.Show("Ingresa o consulta el folio del cliente a eliminar")
            Exit Sub
        End If

        Dim folio As Integer
        If Not Integer.TryParse(fc.Text, folio) Then
            MessageBox.Show("El folio debe ser un número entero")
            Exit Sub
        End If

        Dim confirmar As DialogResult = MessageBox.Show("¿Estás seguro de eliminar este cliente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirmar = DialogResult.No Then
            Exit Sub
        End If

        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Dim consulta As String = "DELETE FROM cliente WHERE folio = @folio"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@folio", folio)
                    Dim filas As Integer = comando.ExecuteNonQuery()

                    If filas > 0 Then
                        MessageBox.Show("Cliente eliminado correctamente")
                        Clientes.Show()
                        Me.Close()
                    Else
                        MessageBox.Show("No se encontró ningún cliente con ese folio")
                    End If
                End Using
            End Using

        Catch ex As PostgresException When ex.SqlState = "23503"

            Dim respuesta As DialogResult = MessageBox.Show(
                "No se puede eliminar este cliente porque tiene tickets relacionados." & vbCrLf & vbCrLf &
                "¿Deseas eliminar también los tickets asociados y borrar al cliente?",
                "Llave foránea detectada",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

            If respuesta = DialogResult.Yes Then
                EliminarConRelaciones(folio)
            End If

        Catch ex As Exception
            MessageBox.Show("Error al eliminar cliente: " & ex.Message)
        End Try
    End Sub
    Private Sub EliminarConRelaciones(folio As Integer)
        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Using transaccion As NpgsqlTransaction = cn.BeginTransaction()
                    Try

                        Dim sqlTickets As String = "DELETE FROM ticket WHERE folio = @folio"
                        Using cmdTickets As New NpgsqlCommand(sqlTickets, cn, transaccion)
                            cmdTickets.Parameters.AddWithValue("@folio", folio)
                            cmdTickets.ExecuteNonQuery()
                        End Using


                        Dim sqlCliente As String = "DELETE FROM cliente WHERE folio = @folio"
                        Using cmdCliente As New NpgsqlCommand(sqlCliente, cn, transaccion)
                            cmdCliente.Parameters.AddWithValue("@folio", folio)
                            cmdCliente.ExecuteNonQuery()
                        End Using

                        transaccion.Commit()

                        MessageBox.Show("Se eliminaron los tickets relacionados y el cliente correctamente")
                        Clientes.Show()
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
        Clientes.Show()
        Me.Close()
    End Sub

End Class