Imports System.Configuration
Imports System.Data.OleDb

Public Class ConnexionBD

    Public Shared Function GetConnection() As OleDbConnection

        Dim chaine As String = " Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Gloris\Documents\TPVBNET\donneur_de_sang.accdb"

        Return New OleDbConnection(chaine)

    End Function

End Class