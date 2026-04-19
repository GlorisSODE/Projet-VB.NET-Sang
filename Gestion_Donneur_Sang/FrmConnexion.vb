Imports System.Data.OleDb

Public Class FrmConnexion
    Private Sub FrmConnexion_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub LinkQuitter_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkQuitter.LinkClicked
        Application.Exit()
    End Sub

    Private Sub BtnConnexion_Click(sender As Object, e As EventArgs) Handles BtnConnexion.Click

        If TBEmail.Text = "" Or TBmdp.Text = "" Then
            MessageBox.Show("Veuillez remplir tous les champs.")
            Exit Sub
        End If

        Try
            Using cn As OleDbConnection = ConnexionBD.GetConnection()

                cn.Open()

                Dim query As String = "SELECT * FROM Utilisateur WHERE NomUtilisateur=? AND MotDePasse=? AND Actif=True"

                Using cmd As New OleDbCommand(query, cn)

                    cmd.Parameters.AddWithValue("?", TBEmail.Text)
                    cmd.Parameters.AddWithValue("?", TBmdp.Text)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()

                        If reader.Read() Then

                            Dim role As String = reader("Role").ToString()

                            'MessageBox.Show("Connexion réussie")

                            ' Redirection selon rôle
                            If role = "Administrateur" Then
                                FrmAdmin.Show()
                            ElseIf role = "Agent" Then
                                FrmAgent.Show()
                            ElseIf role = "Medecin" Then
                                FrmMedecin.Show()
                            End If

                            Me.Hide()

                        Else
                            MessageBox.Show("Email ou mot de passe incorrect.")
                        End If

                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try


    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        FrmInscription.Show()
        Me.Hide()
    End Sub
End Class
