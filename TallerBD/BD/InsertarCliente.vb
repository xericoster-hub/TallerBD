Imports System.Data
Imports System.Runtime.ConstrainedExecution
Imports Npgsql
Public Class InsertarCliente
    Private Sub b_aceptar_Click(sender As Object, e As EventArgs) Handles b_aceptar.Click
        If fc.Text = "" Or co.Text = "" Or
            nc.Text = "" Or te.Text = "" Then

            MessageBox.Show("Completa todos los campos")
            Exit Sub

        End If
        Dim folio As Integer

        If Not Integer.TryParse(fc.Text, folio) Then
            MessageBox.Show("El folio del cliente debe ser un número entero")
            Exit Sub
        End If

        If folio <= 0 Then
            MessageBox.Show("El folio del cliente debe ser mayor a 0 (no se aceptan negativos).")
            Exit Sub
        End If

        Dim conexion As New Conexion

        Try
            Using cn = conexion.obtenerConexion
                cn.Open

                Dim consulta = "INSERT INTO cliente (folio, nombre, correo, telefono) VALUES (@folio, @nombre, @correo, @telefono)"

                Using comando As New NpgsqlCommand(consulta, cn)
                    comando.Parameters.AddWithValue("@folio", folio)
                    comando.Parameters.AddWithValue("@nombre", nc.Text)
                    comando.Parameters.AddWithValue("@correo", co.Text)
                    comando.Parameters.AddWithValue("@telefono", te.Text)

                    comando.ExecuteNonQuery
                End Using
            End Using

            MessageBox.Show("Cliente registrado correctamente")

            Clientes.Show
            Close

        Catch ex As PostgresException When ex.SqlState = "23505"
            ' Error 23505 en PostgreSQL: Llave primaria duplicada (ese folio ya existe)
            MessageBox.Show("Ya existe un cliente registrado con ese folio.")

        Catch ex As Exception
            MessageBox.Show("Error al insertar cliente: " & ex.Message)
        End Try
    End Sub

    Private Sub b_borrar_Click(sender As Object, e As EventArgs) Handles b_borrar.Click
        fc.Clear
        nc.Clear
        co.Clear
        te.Clear
        fc.Focus
    End Sub

    Private Sub b_cancelar_Click(sender As Object, e As EventArgs) Handles b_cancelar.Click
        Clientes.Show
        Hide
    End Sub

    Private Sub te_KeyPress(sender As Object, e As KeyPressEventArgs) Handles te.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then e.Handled = True
    End Sub
End Class