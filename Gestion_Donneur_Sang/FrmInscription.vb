Imports System.Data.OleDb

Public Class FrmInscription
    Private Sub BtnInscription_Click(sender As Object, e As EventArgs) Handles BtnInscription.Click
        ' Vérification champs vides
        If TBEmail1.Text = "" Or TBMdp1.Text = "" Or CBrole.Text = "" Then
            MessageBox.Show("Veuillez remplir tous les champs.")
            Exit Sub
        End If

        Try
            Using cn As OleDbConnection = ConnexionBD.GetConnection()

                cn.Open()

                ' Vérifier si utilisateur existe déjà
                Dim checkQuery As String = "SELECT COUNT(*) FROM Utilisateur WHERE NomUtilisateur=?"

                Using checkCmd As New OleDbCommand(checkQuery, cn)
                    checkCmd.Parameters.AddWithValue("?", TBEmail1.Text)

                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                    If count > 0 Then
                        MessageBox.Show("Cet utilisateur existe déjà.")
                        Exit Sub
                    End If
                End Using

                ' Insertion
                Dim insertQuery As String = "INSERT INTO Utilisateur (IdUser, NomUtilisateur, MotDePasse, Role, Actif) VALUES (?, ?, ?, ?, True)"

                Using cmd As New OleDbCommand(insertQuery, cn)

                    Dim idUser As String = "U" & DateTime.Now.Ticks.ToString().Substring(10)

                    cmd.Parameters.AddWithValue("?", idUser)
                    cmd.Parameters.AddWithValue("?", TBEmail1.Text)
                    cmd.Parameters.AddWithValue("?", TBMdp1.Text)
                    cmd.Parameters.AddWithValue("?", CBrole.Text)

                    cmd.ExecuteNonQuery()

                    ' MessageBox.Show("Inscription réussie !")

                    Me.Close()
                    FrmConnexion.Show()

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    Private Sub Linkconnexion_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles Linkconnexion.LinkClicked
        Me.Close()
        FrmConnexion.Show()
    End Sub
End Class