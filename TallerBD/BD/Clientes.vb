Imports Npgsql
Imports System.Data
Public Class Clientes

    Private Sub consultar_b_Click(sender As Object, e As EventArgs) Handles consultar_b.Click
        Dim conexion As New Conexion()

        Try
            Using cn As NpgsqlConnection = conexion.obtenerConexion()
                cn.Open()

                Dim consulta As String = "SELECT * FROM cliente ORDER BY folio ASC"
                Dim adaptador As New NpgsqlDataAdapter(consulta, cn)
                Dim tabla As New DataTable()

                adaptador.Fill(tabla)
                DataGridView1.DataSource = tabla
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al consultar clientes: " & ex.Message)
        End Try
    End Sub

    Private Sub insertar_b_Click(sender As Object, e As EventArgs) Handles insertar_b.Click
        InsertarCliente.Show()
        Me.Hide()
    End Sub

    Private Sub modificar_b_Click(sender As Object, e As EventArgs) Handles modificar_b.Click
        ModificarCliente.Show()
        Me.Hide()
    End Sub

    Private Sub eliminar_b_Click(sender As Object, e As EventArgs) Handles eliminar_b.Click
        EliminarCliente.Show()
        Me.Hide()
    End Sub

    Private Sub b_regresar_Click(sender As Object, e As EventArgs) Handles b_regresar.Click
        Inicio.Show()
        Me.Hide()
    End Sub
    Private Sub Clientes_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible Then
            consultar_b.PerformClick()
        End If
    End Sub

End Class