<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Statistiques
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Statistiques))
        Me.ListBox_Nom = New System.Windows.Forms.ListBox()
        Me.ListBox_Score = New System.Windows.Forms.ListBox()
        Me.ListBox_MTps = New System.Windows.Forms.ListBox()
        Me.ListBox_NbPJ1 = New System.Windows.Forms.ListBox()
        Me.ListBox_NbPJ2 = New System.Windows.Forms.ListBox()
        Me.ListBox_CumulTps = New System.Windows.Forms.ListBox()
        Me.GroupBox_LB = New System.Windows.Forms.GroupBox()
        Me.Label_Nom = New System.Windows.Forms.Label()
        Me.Label_Score = New System.Windows.Forms.Label()
        Me.Label_MT = New System.Windows.Forms.Label()
        Me.Label_NPJ1 = New System.Windows.Forms.Label()
        Me.Label_NPJ2 = New System.Windows.Forms.Label()
        Me.Label_CT = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button_TNoms = New System.Windows.Forms.Button()
        Me.Button_Retour = New System.Windows.Forms.Button()
        Me.Button_MT = New System.Windows.Forms.Button()
        Me.Button_TScore = New System.Windows.Forms.Button()
        Me.ComboBox_JStats = New System.Windows.Forms.ComboBox()
        Me.Button_AffStats = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox_MasterMind = New System.Windows.Forms.PictureBox()
        Me.Label_BandeMasterMind = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox_LB.SuspendLayout()
        CType(Me.PictureBox_MasterMind, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ListBox_Nom
        '
        Me.ListBox_Nom.BackColor = System.Drawing.Color.AliceBlue
        Me.ListBox_Nom.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox_Nom.FormattingEnabled = True
        Me.ListBox_Nom.ItemHeight = 25
        Me.ListBox_Nom.Location = New System.Drawing.Point(33, 30)
        Me.ListBox_Nom.Name = "ListBox_Nom"
        Me.ListBox_Nom.Size = New System.Drawing.Size(237, 129)
        Me.ListBox_Nom.TabIndex = 0
        '
        'ListBox_Score
        '
        Me.ListBox_Score.BackColor = System.Drawing.Color.AliceBlue
        Me.ListBox_Score.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox_Score.FormattingEnabled = True
        Me.ListBox_Score.ItemHeight = 25
        Me.ListBox_Score.Location = New System.Drawing.Point(364, 30)
        Me.ListBox_Score.Name = "ListBox_Score"
        Me.ListBox_Score.Size = New System.Drawing.Size(99, 129)
        Me.ListBox_Score.TabIndex = 1
        '
        'ListBox_MTps
        '
        Me.ListBox_MTps.BackColor = System.Drawing.Color.AliceBlue
        Me.ListBox_MTps.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox_MTps.FormattingEnabled = True
        Me.ListBox_MTps.ItemHeight = 25
        Me.ListBox_MTps.Location = New System.Drawing.Point(551, 30)
        Me.ListBox_MTps.Name = "ListBox_MTps"
        Me.ListBox_MTps.Size = New System.Drawing.Size(121, 129)
        Me.ListBox_MTps.TabIndex = 2
        '
        'ListBox_NbPJ1
        '
        Me.ListBox_NbPJ1.BackColor = System.Drawing.Color.AliceBlue
        Me.ListBox_NbPJ1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox_NbPJ1.FormattingEnabled = True
        Me.ListBox_NbPJ1.ItemHeight = 25
        Me.ListBox_NbPJ1.Location = New System.Drawing.Point(763, 30)
        Me.ListBox_NbPJ1.Name = "ListBox_NbPJ1"
        Me.ListBox_NbPJ1.Size = New System.Drawing.Size(93, 129)
        Me.ListBox_NbPJ1.TabIndex = 3
        '
        'ListBox_NbPJ2
        '
        Me.ListBox_NbPJ2.BackColor = System.Drawing.Color.AliceBlue
        Me.ListBox_NbPJ2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox_NbPJ2.FormattingEnabled = True
        Me.ListBox_NbPJ2.ItemHeight = 25
        Me.ListBox_NbPJ2.Location = New System.Drawing.Point(948, 30)
        Me.ListBox_NbPJ2.Name = "ListBox_NbPJ2"
        Me.ListBox_NbPJ2.Size = New System.Drawing.Size(86, 129)
        Me.ListBox_NbPJ2.TabIndex = 4
        '
        'ListBox_CumulTps
        '
        Me.ListBox_CumulTps.BackColor = System.Drawing.Color.AliceBlue
        Me.ListBox_CumulTps.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox_CumulTps.FormattingEnabled = True
        Me.ListBox_CumulTps.ItemHeight = 25
        Me.ListBox_CumulTps.Location = New System.Drawing.Point(1121, 30)
        Me.ListBox_CumulTps.Name = "ListBox_CumulTps"
        Me.ListBox_CumulTps.Size = New System.Drawing.Size(86, 129)
        Me.ListBox_CumulTps.TabIndex = 5
        '
        'GroupBox_LB
        '
        Me.GroupBox_LB.Controls.Add(Me.ListBox_Nom)
        Me.GroupBox_LB.Controls.Add(Me.ListBox_CumulTps)
        Me.GroupBox_LB.Controls.Add(Me.ListBox_Score)
        Me.GroupBox_LB.Controls.Add(Me.ListBox_NbPJ2)
        Me.GroupBox_LB.Controls.Add(Me.ListBox_MTps)
        Me.GroupBox_LB.Controls.Add(Me.ListBox_NbPJ1)
        Me.GroupBox_LB.Font = New System.Drawing.Font("Bell MT", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox_LB.Location = New System.Drawing.Point(72, 378)
        Me.GroupBox_LB.Name = "GroupBox_LB"
        Me.GroupBox_LB.Size = New System.Drawing.Size(1244, 233)
        Me.GroupBox_LB.TabIndex = 6
        Me.GroupBox_LB.TabStop = False
        '
        'Label_Nom
        '
        Me.Label_Nom.AutoSize = True
        Me.Label_Nom.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Nom.Location = New System.Drawing.Point(195, 336)
        Me.Label_Nom.Name = "Label_Nom"
        Me.Label_Nom.Size = New System.Drawing.Size(69, 25)
        Me.Label_Nom.TabIndex = 7
        Me.Label_Nom.Text = "Noms"
        '
        'Label_Score
        '
        Me.Label_Score.AutoSize = True
        Me.Label_Score.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Score.Location = New System.Drawing.Point(448, 336)
        Me.Label_Score.Name = "Label_Score"
        Me.Label_Score.Size = New System.Drawing.Size(75, 25)
        Me.Label_Score.TabIndex = 8
        Me.Label_Score.Text = "Points"
        '
        'Label_MT
        '
        Me.Label_MT.AutoSize = True
        Me.Label_MT.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_MT.Location = New System.Drawing.Point(606, 336)
        Me.Label_MT.Name = "Label_MT"
        Me.Label_MT.Size = New System.Drawing.Size(169, 25)
        Me.Label_MT.TabIndex = 9
        Me.Label_MT.Text = "Meilleur Temps"
        '
        'Label_NPJ1
        '
        Me.Label_NPJ1.AutoSize = True
        Me.Label_NPJ1.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_NPJ1.Location = New System.Drawing.Point(830, 320)
        Me.Label_NPJ1.Name = "Label_NPJ1"
        Me.Label_NPJ1.Size = New System.Drawing.Size(126, 50)
        Me.Label_NPJ1.TabIndex = 10
        Me.Label_NPJ1.Text = "Nombre de " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "parties J1" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label_NPJ2
        '
        Me.Label_NPJ2.AutoSize = True
        Me.Label_NPJ2.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_NPJ2.Location = New System.Drawing.Point(1006, 320)
        Me.Label_NPJ2.Name = "Label_NPJ2"
        Me.Label_NPJ2.Size = New System.Drawing.Size(126, 50)
        Me.Label_NPJ2.TabIndex = 11
        Me.Label_NPJ2.Text = "Nombre de " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "parties J2" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label_CT
        '
        Me.Label_CT.AutoSize = True
        Me.Label_CT.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_CT.Location = New System.Drawing.Point(1172, 336)
        Me.Label_CT.Name = "Label_CT"
        Me.Label_CT.Size = New System.Drawing.Size(151, 25)
        Me.Label_CT.TabIndex = 12
        Me.Label_CT.Text = "Cumul Temps"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(893, 672)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(113, 25)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Trier par :"
        '
        'Button_TNoms
        '
        Me.Button_TNoms.BackColor = System.Drawing.Color.Lavender
        Me.Button_TNoms.Font = New System.Drawing.Font("Candara", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_TNoms.ForeColor = System.Drawing.Color.Black
        Me.Button_TNoms.Location = New System.Drawing.Point(1009, 661)
        Me.Button_TNoms.Name = "Button_TNoms"
        Me.Button_TNoms.Size = New System.Drawing.Size(96, 47)
        Me.Button_TNoms.TabIndex = 14
        Me.Button_TNoms.Text = "Nom"
        Me.Button_TNoms.UseVisualStyleBackColor = False
        '
        'Button_Retour
        '
        Me.Button_Retour.BackColor = System.Drawing.Color.Tomato
        Me.Button_Retour.FlatAppearance.BorderSize = 0
        Me.Button_Retour.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red
        Me.Button_Retour.Font = New System.Drawing.Font("Candara", 10.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_Retour.ForeColor = System.Drawing.Color.White
        Me.Button_Retour.Location = New System.Drawing.Point(26, 649)
        Me.Button_Retour.Name = "Button_Retour"
        Me.Button_Retour.Size = New System.Drawing.Size(316, 60)
        Me.Button_Retour.TabIndex = 15
        Me.Button_Retour.Text = "Retour à l'accueil"
        Me.Button_Retour.UseVisualStyleBackColor = False
        '
        'Button_MT
        '
        Me.Button_MT.BackColor = System.Drawing.Color.Lavender
        Me.Button_MT.Font = New System.Drawing.Font("Candara", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_MT.ForeColor = System.Drawing.Color.Black
        Me.Button_MT.Location = New System.Drawing.Point(1213, 661)
        Me.Button_MT.Name = "Button_MT"
        Me.Button_MT.Size = New System.Drawing.Size(183, 47)
        Me.Button_MT.TabIndex = 16
        Me.Button_MT.Text = "Meilleur temps"
        Me.Button_MT.UseVisualStyleBackColor = False
        '
        'Button_TScore
        '
        Me.Button_TScore.BackColor = System.Drawing.Color.Lavender
        Me.Button_TScore.Font = New System.Drawing.Font("Candara", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_TScore.ForeColor = System.Drawing.Color.Black
        Me.Button_TScore.Location = New System.Drawing.Point(1111, 661)
        Me.Button_TScore.Name = "Button_TScore"
        Me.Button_TScore.Size = New System.Drawing.Size(96, 47)
        Me.Button_TScore.TabIndex = 17
        Me.Button_TScore.Text = "Score"
        Me.Button_TScore.UseVisualStyleBackColor = False
        '
        'ComboBox_JStats
        '
        Me.ComboBox_JStats.BackColor = System.Drawing.Color.AliceBlue
        Me.ComboBox_JStats.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox_JStats.FormattingEnabled = True
        Me.ComboBox_JStats.Location = New System.Drawing.Point(561, 220)
        Me.ComboBox_JStats.Name = "ComboBox_JStats"
        Me.ComboBox_JStats.Size = New System.Drawing.Size(266, 33)
        Me.ComboBox_JStats.TabIndex = 18
        '
        'Button_AffStats
        '
        Me.Button_AffStats.BackColor = System.Drawing.Color.SteelBlue
        Me.Button_AffStats.FlatAppearance.BorderSize = 0
        Me.Button_AffStats.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateBlue
        Me.Button_AffStats.Font = New System.Drawing.Font("Candara", 10.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_AffStats.ForeColor = System.Drawing.Color.White
        Me.Button_AffStats.Location = New System.Drawing.Point(887, 208)
        Me.Button_AffStats.Name = "Button_AffStats"
        Me.Button_AffStats.Size = New System.Drawing.Size(228, 55)
        Me.Button_AffStats.TabIndex = 19
        Me.Button_AffStats.Text = "Afficher Stats"
        Me.Button_AffStats.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(329, 223)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(209, 25)
        Me.Label2.TabIndex = 21
        Me.Label2.Text = "Rechercher un nom:"
        '
        'PictureBox_MasterMind
        '
        Me.PictureBox_MasterMind.BackColor = System.Drawing.Color.Snow
        Me.PictureBox_MasterMind.Image = CType(resources.GetObject("PictureBox_MasterMind.Image"), System.Drawing.Image)
        Me.PictureBox_MasterMind.Location = New System.Drawing.Point(546, 35)
        Me.PictureBox_MasterMind.Name = "PictureBox_MasterMind"
        Me.PictureBox_MasterMind.Size = New System.Drawing.Size(280, 59)
        Me.PictureBox_MasterMind.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox_MasterMind.TabIndex = 23
        Me.PictureBox_MasterMind.TabStop = False
        '
        'Label_BandeMasterMind
        '
        Me.Label_BandeMasterMind.AutoSize = True
        Me.Label_BandeMasterMind.BackColor = System.Drawing.Color.Snow
        Me.Label_BandeMasterMind.Font = New System.Drawing.Font("Castellar", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_BandeMasterMind.ForeColor = System.Drawing.Color.Black
        Me.Label_BandeMasterMind.Location = New System.Drawing.Point(-8, 20)
        Me.Label_BandeMasterMind.Name = "Label_BandeMasterMind"
        Me.Label_BandeMasterMind.Size = New System.Drawing.Size(1473, 77)
        Me.Label_BandeMasterMind.TabIndex = 22
        Me.Label_BandeMasterMind.Text = "                                                            "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Cooper Black", 12.0!)
        Me.Label3.Location = New System.Drawing.Point(554, 134)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(269, 36)
        Me.Label3.TabIndex = 24
        Me.Label3.Text = "STATISTIQUES"
        '
        'Statistiques
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(1408, 739)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.PictureBox_MasterMind)
        Me.Controls.Add(Me.Label_BandeMasterMind)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Button_AffStats)
        Me.Controls.Add(Me.ComboBox_JStats)
        Me.Controls.Add(Me.Button_TScore)
        Me.Controls.Add(Me.Button_MT)
        Me.Controls.Add(Me.Button_Retour)
        Me.Controls.Add(Me.Button_TNoms)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label_CT)
        Me.Controls.Add(Me.Label_NPJ2)
        Me.Controls.Add(Me.Label_NPJ1)
        Me.Controls.Add(Me.Label_MT)
        Me.Controls.Add(Me.Label_Score)
        Me.Controls.Add(Me.Label_Nom)
        Me.Controls.Add(Me.GroupBox_LB)
        Me.Name = "Statistiques"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Statistiques"
        Me.GroupBox_LB.ResumeLayout(False)
        CType(Me.PictureBox_MasterMind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ListBox_Nom As ListBox
    Friend WithEvents ListBox_Score As ListBox
    Friend WithEvents ListBox_MTps As ListBox
    Friend WithEvents ListBox_NbPJ1 As ListBox
    Friend WithEvents ListBox_NbPJ2 As ListBox
    Friend WithEvents ListBox_CumulTps As ListBox
    Friend WithEvents GroupBox_LB As GroupBox
    Friend WithEvents Label_Nom As Label
    Friend WithEvents Label_Score As Label
    Friend WithEvents Label_MT As Label
    Friend WithEvents Label_NPJ1 As Label
    Friend WithEvents Label_NPJ2 As Label
    Friend WithEvents Label_CT As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Button_TNoms As Button
    Friend WithEvents Button_Retour As Button
    Friend WithEvents Button_MT As Button
    Friend WithEvents Button_TScore As Button
    Friend WithEvents ComboBox_JStats As ComboBox
    Friend WithEvents Button_AffStats As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox_MasterMind As PictureBox
    Friend WithEvents Label_BandeMasterMind As Label
    Friend WithEvents Label3 As Label
End Class
