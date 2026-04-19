<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmInscription
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        TBEmail1 = New TextBox()
        TBMdp1 = New TextBox()
        CBrole = New ComboBox()
        BtnInscription = New Button()
        Linkconnexion = New LinkLabel()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(349, 83)
        Label1.Name = "Label1"
        Label1.Size = New Size(63, 15)
        Label1.TabIndex = 0
        Label1.Text = "Inscription"
        ' 
        ' TBEmail1
        ' 
        TBEmail1.ForeColor = SystemColors.WindowText
        TBEmail1.Location = New Point(291, 127)
        TBEmail1.Name = "TBEmail1"
        TBEmail1.Size = New Size(204, 23)
        TBEmail1.TabIndex = 1
        TBEmail1.Text = "Email"
        ' 
        ' TBMdp1
        ' 
        TBMdp1.ForeColor = SystemColors.InactiveCaption
        TBMdp1.Location = New Point(291, 165)
        TBMdp1.Name = "TBMdp1"
        TBMdp1.Size = New Size(204, 23)
        TBMdp1.TabIndex = 2
        TBMdp1.Text = "Mot de passe"
        ' 
        ' CBrole
        ' 
        CBrole.FormattingEnabled = True
        CBrole.Items.AddRange(New Object() {"Administrateur", "Agent", "Medecin"})
        CBrole.Location = New Point(292, 201)
        CBrole.Name = "CBrole"
        CBrole.Size = New Size(203, 23)
        CBrole.TabIndex = 3
        CBrole.Text = "Rôle"
        ' 
        ' BtnInscription
        ' 
        BtnInscription.Location = New Point(365, 272)
        BtnInscription.Name = "BtnInscription"
        BtnInscription.Size = New Size(75, 23)
        BtnInscription.TabIndex = 4
        BtnInscription.Text = "S'inscrire"
        BtnInscription.UseVisualStyleBackColor = True
        ' 
        ' Linkconnexion
        ' 
        Linkconnexion.AutoSize = True
        Linkconnexion.Location = New Point(367, 308)
        Linkconnexion.Name = "Linkconnexion"
        Linkconnexion.Size = New Size(75, 15)
        Linkconnexion.TabIndex = 5
        Linkconnexion.TabStop = True
        Linkconnexion.Text = "Se connecter"
        ' 
        ' FrmInscription
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Linkconnexion)
        Controls.Add(BtnInscription)
        Controls.Add(CBrole)
        Controls.Add(TBMdp1)
        Controls.Add(TBEmail1)
        Controls.Add(Label1)
        Name = "FrmInscription"
        Text = "Inscription"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TBEmail1 As TextBox
    Friend WithEvents TBMdp1 As TextBox
    Friend WithEvents CBrole As ComboBox
    Friend WithEvents BtnInscription As Button
    Friend WithEvents Linkconnexion As LinkLabel
End Class
