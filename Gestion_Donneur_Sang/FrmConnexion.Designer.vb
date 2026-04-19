' System.Reflection.Emit

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmConnexion

    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        TBEmail = New TextBox()
        TBmdp = New TextBox()
        BtnConnexion = New Button()
        LBconnexion = New Label()
        LinkQuitter = New LinkLabel()
        Linkmdpoublie = New LinkLabel()
        LinkLabel1 = New LinkLabel()
        SuspendLayout()
        ' 
        ' TBEmail
        ' 
        TBEmail.ForeColor = SystemColors.WindowText
        TBEmail.Location = New Point(274, 161)
        TBEmail.Name = "TBEmail"
        TBEmail.Size = New Size(240, 23)
        TBEmail.TabIndex = 0
        TBEmail.Text = "Email"
        ' 
        ' TBmdp
        ' 
        TBmdp.ForeColor = SystemColors.WindowText
        TBmdp.Location = New Point(274, 207)
        TBmdp.Name = "TBmdp"
        TBmdp.Size = New Size(240, 23)
        TBmdp.TabIndex = 1
        TBmdp.Text = "Mot de passe"
        ' 
        ' BtnConnexion
        ' 
        BtnConnexion.ForeColor = SystemColors.WindowText
        BtnConnexion.Location = New Point(355, 287)
        BtnConnexion.Name = "BtnConnexion"
        BtnConnexion.Size = New Size(88, 23)
        BtnConnexion.TabIndex = 3
        BtnConnexion.Text = "Se connecter"
        BtnConnexion.UseVisualStyleBackColor = True
        ' 
        ' LBconnexion
        ' 
        LBconnexion.AutoSize = True
        LBconnexion.Location = New Point(368, 94)
        LBconnexion.Name = "LBconnexion"
        LBconnexion.Size = New Size(65, 15)
        LBconnexion.TabIndex = 4
        LBconnexion.Text = "Connexion"
        ' 
        ' LinkQuitter
        ' 
        LinkQuitter.AutoSize = True
        LinkQuitter.LinkColor = Color.Red
        LinkQuitter.Location = New Point(377, 347)
        LinkQuitter.Name = "LinkQuitter"
        LinkQuitter.Size = New Size(44, 15)
        LinkQuitter.TabIndex = 5
        LinkQuitter.TabStop = True
        LinkQuitter.Text = "Quitter"
        ' 
        ' Linkmdpoublie
        ' 
        Linkmdpoublie.AutoSize = True
        Linkmdpoublie.Location = New Point(398, 233)
        Linkmdpoublie.Name = "Linkmdpoublie"
        Linkmdpoublie.Size = New Size(116, 15)
        Linkmdpoublie.TabIndex = 6
        Linkmdpoublie.TabStop = True
        Linkmdpoublie.Text = "mot de pase oublié ?"
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.LinkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        LinkLabel1.Location = New Point(274, 234)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(54, 15)
        LinkLabel1.TabIndex = 7
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "S'inscrire"
        ' 
        ' FrmConnexion
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(LinkLabel1)
        Controls.Add(Linkmdpoublie)
        Controls.Add(LinkQuitter)
        Controls.Add(LBconnexion)
        Controls.Add(BtnConnexion)
        Controls.Add(TBmdp)
        Controls.Add(TBEmail)
        Name = "FrmConnexion"
        Text = "CONNEXION"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TBEmail As TextBox
    Friend WithEvents TBmdp As TextBox
    Friend WithEvents BtnConnexion As Button
    Friend WithEvents LBconnexion As System.Windows.Forms.Label
    Friend WithEvents LinkQuitter As LinkLabel
    Friend WithEvents Linkmdpoublie As LinkLabel
    Friend WithEvents LinkLabel1 As LinkLabel

End Class
