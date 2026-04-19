<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAdmin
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
        MenuStrip1 = New MenuStrip()
        FichierToolStripMenuItem = New ToolStripMenuItem()
        GestionToolStripMenuItem = New ToolStripMenuItem()
        StatistiquesToolStripMenuItem = New ToolStripMenuItem()
        QuitterToolStripMenuItem = New ToolStripMenuItem()
        DonneursToolStripMenuItem = New ToolStripMenuItem()
        CentreCollecteToolStripMenuItem = New ToolStripMenuItem()
        HopitalToolStripMenuItem = New ToolStripMenuItem()
        GroupeSanguinToolStripMenuItem = New ToolStripMenuItem()
        DonneursToolStripMenuItem1 = New ToolStripMenuItem()
        DonToolStripMenuItem = New ToolStripMenuItem()
        TestToolStripMenuItem = New ToolStripMenuItem()
        PocheToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {FichierToolStripMenuItem, GestionToolStripMenuItem, StatistiquesToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(800, 24)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FichierToolStripMenuItem
        ' 
        FichierToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {QuitterToolStripMenuItem})
        FichierToolStripMenuItem.Name = "FichierToolStripMenuItem"
        FichierToolStripMenuItem.Size = New Size(54, 20)
        FichierToolStripMenuItem.Text = "Fichier"
        ' 
        ' GestionToolStripMenuItem
        ' 
        GestionToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DonneursToolStripMenuItem, DonneursToolStripMenuItem1, CentreCollecteToolStripMenuItem, HopitalToolStripMenuItem, GroupeSanguinToolStripMenuItem})
        GestionToolStripMenuItem.Name = "GestionToolStripMenuItem"
        GestionToolStripMenuItem.Size = New Size(59, 20)
        GestionToolStripMenuItem.Text = "Gestion"
        ' 
        ' StatistiquesToolStripMenuItem
        ' 
        StatistiquesToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DonToolStripMenuItem, TestToolStripMenuItem, PocheToolStripMenuItem})
        StatistiquesToolStripMenuItem.Name = "StatistiquesToolStripMenuItem"
        StatistiquesToolStripMenuItem.Size = New Size(79, 20)
        StatistiquesToolStripMenuItem.Text = "Statistiques"
        ' 
        ' QuitterToolStripMenuItem
        ' 
        QuitterToolStripMenuItem.Name = "QuitterToolStripMenuItem"
        QuitterToolStripMenuItem.Size = New Size(180, 22)
        QuitterToolStripMenuItem.Text = "Quitter"
        ' 
        ' DonneursToolStripMenuItem
        ' 
        DonneursToolStripMenuItem.Name = "DonneursToolStripMenuItem"
        DonneursToolStripMenuItem.Size = New Size(180, 22)
        DonneursToolStripMenuItem.Text = "Utilisateurs"
        ' 
        ' CentreCollecteToolStripMenuItem
        ' 
        CentreCollecteToolStripMenuItem.Name = "CentreCollecteToolStripMenuItem"
        CentreCollecteToolStripMenuItem.Size = New Size(180, 22)
        CentreCollecteToolStripMenuItem.Text = "Centre_Collecte"
        ' 
        ' HopitalToolStripMenuItem
        ' 
        HopitalToolStripMenuItem.Name = "HopitalToolStripMenuItem"
        HopitalToolStripMenuItem.Size = New Size(180, 22)
        HopitalToolStripMenuItem.Text = "Hopital"
        ' 
        ' GroupeSanguinToolStripMenuItem
        ' 
        GroupeSanguinToolStripMenuItem.Name = "GroupeSanguinToolStripMenuItem"
        GroupeSanguinToolStripMenuItem.Size = New Size(180, 22)
        GroupeSanguinToolStripMenuItem.Text = "Groupe_Sanguin"
        ' 
        ' DonneursToolStripMenuItem1
        ' 
        DonneursToolStripMenuItem1.Name = "DonneursToolStripMenuItem1"
        DonneursToolStripMenuItem1.Size = New Size(180, 22)
        DonneursToolStripMenuItem1.Text = "Donneurs"
        ' 
        ' DonToolStripMenuItem
        ' 
        DonToolStripMenuItem.Name = "DonToolStripMenuItem"
        DonToolStripMenuItem.Size = New Size(180, 22)
        DonToolStripMenuItem.Text = "Don"
        ' 
        ' TestToolStripMenuItem
        ' 
        TestToolStripMenuItem.Name = "TestToolStripMenuItem"
        TestToolStripMenuItem.Size = New Size(180, 22)
        TestToolStripMenuItem.Text = "Test_Medical"
        ' 
        ' PocheToolStripMenuItem
        ' 
        PocheToolStripMenuItem.Name = "PocheToolStripMenuItem"
        PocheToolStripMenuItem.Size = New Size(141, 22)
        PocheToolStripMenuItem.Text = "Poche Sang"
        ' 
        ' FrmAdmin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "FrmAdmin"
        Text = "Tableau de bord"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FichierToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuitterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GestionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DonneursToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StatistiquesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DonneursToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents CentreCollecteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HopitalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupeSanguinToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DonToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TestToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PocheToolStripMenuItem As ToolStripMenuItem
End Class
