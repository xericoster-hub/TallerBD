Public Class Inicio
    Private Sub consultar_Click(sender As Object, e As EventArgs) Handles b_mercancias.Click
        mercancias.Show()
        Me.Hide()
    End Sub

    Private Sub ins_Click(sender As Object, e As EventArgs) Handles b_clientes.Click
        Clientes.Show()
        Me.Hide()
    End Sub

    Private Sub eli_Click(sender As Object, e As EventArgs) Handles b_tickets.Click
        Tickets.Show()
        Me.Hide()
    End Sub

    Private Sub b_salida_Click(sender As Object, e As EventArgs) Handles b_salida.Click
        Application.Exit()
    End Sub


End Class
