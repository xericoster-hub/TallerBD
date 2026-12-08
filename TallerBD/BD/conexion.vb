Imports Npgsql
Public Class Conexion
    Public Function obtenerConexion() As NpgsqlConnection
        Dim cadena As String = "Host=localhost;Port=5432;Database=supermex;Username=postgres;Password=jumbo340;"

        Return New NpgsqlConnection(cadena)
    End Function
End Class

