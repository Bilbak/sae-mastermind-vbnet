<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Accueil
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Accueil))
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.Button_LancerPartie = New System.Windows.Forms.Button()
        Me.Button_Arret = New System.Windows.Forms.Button()
        Me.Button_Score = New System.Windows.Forms.Button()
        Me.Label_J1 = New System.Windows.Forms.Label()
        Me.Label_J2 = New System.Windows.Forms.Label()
        Me.Button_Paramètres = New System.Windows.Forms.Button()
        Me.Label_Accueil = New System.Windows.Forms.Label()
        Me.PictureBox_MasterMind = New System.Windows.Forms.PictureBox()
        Me.Label_BandeMasterMind = New System.Windows.Forms.Label()
        CType(Me.PictureBox_MasterMind, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ComboBox1
        '
        Me.ComboBox1.BackColor = System.Drawing.Color.AliceBlue
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(77, 359)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(333, 33)
        Me.ComboBox1.TabIndex = 0
        '
        'ComboBox2
        '
        Me.ComboBox2.BackColor = System.Drawing.Color.AliceBlue
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(583, 359)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(333, 33)
        Me.ComboBox2.TabIndex = 1
        '
        'Button_LancerPartie
        '
        Me.Button_LancerPartie.AllowDrop = True
        Me.Button_LancerPartie.BackColor = System.Drawing.Color.Teal
        Me.Button_LancerPartie.FlatAppearance.BorderColor = System.Drawing.Color.DarkGreen
        Me.Button_LancerPartie.FlatAppearance.BorderSize = 0
        Me.Button_LancerPartie.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Green
        Me.Button_LancerPartie.Font = New System.Drawing.Font("Candara", 10.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_LancerPartie.ForeColor = System.Drawing.Color.White
        Me.Button_LancerPartie.Location = New System.Drawing.Point(689, 591)
        Me.Button_LancerPartie.Name = "Button_LancerPartie"
        Me.Button_LancerPartie.Size = New System.Drawing.Size(276, 88)
        Me.Button_LancerPartie.TabIndex = 2
        Me.Button_LancerPartie.Text = "Lancer la partie"
        Me.Button_LancerPartie.UseVisualStyleBackColor = False
        '
        'Button_Arret
        '
        Me.Button_Arret.BackColor = System.Drawing.Color.Tomato
        Me.Button_Arret.Font = New System.Drawing.Font("Candara", 10.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_Arret.ForeColor = System.Drawing.Color.White
        Me.Button_Arret.Location = New System.Drawing.Point(29, 591)
        Me.Button_Arret.Name = "Button_Arret"
        Me.Button_Arret.Size = New System.Drawing.Size(276, 88)
        Me.Button_Arret.TabIndex = 3
        Me.Button_Arret.Text = "Arrêt"
        Me.Button_Arret.UseVisualStyleBackColor = False
        '
        'Button_Score
        '
        Me.Button_Score.BackColor = System.Drawing.Color.SteelBlue
        Me.Button_Score.Font = New System.Drawing.Font("Candara", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_Score.ForeColor = System.Drawing.Color.White
        Me.Button_Score.Location = New System.Drawing.Point(807, 24)
        Me.Button_Score.Name = "Button_Score"
        Me.Button_Score.Size = New System.Drawing.Size(158, 49)
        Me.Button_Score.TabIndex = 4
        Me.Button_Score.Text = "Scores"
        Me.Button_Score.UseVisualStyleBackColor = False
        '
        'Label_J1
        '
        Me.Label_J1.AutoSize = True
        Me.Label_J1.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_J1.Location = New System.Drawing.Point(206, 305)
        Me.Label_J1.Name = "Label_J1"
        Me.Label_J1.Size = New System.Drawing.Size(99, 25)
        Me.Label_J1.TabIndex = 5
        Me.Label_J1.Text = "Joueur 1"
        '
        'Label_J2
        '
        Me.Label_J2.AutoSize = True
        Me.Label_J2.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_J2.Location = New System.Drawing.Point(718, 305)
        Me.Label_J2.Name = "Label_J2"
        Me.Label_J2.Size = New System.Drawing.Size(99, 25)
        Me.Label_J2.TabIndex = 6
        Me.Label_J2.Text = "Joueur 2"
        '
        'Button_Paramètres
        '
        Me.Button_Paramètres.BackColor = System.Drawing.Color.SteelBlue
        Me.Button_Paramètres.Font = New System.Drawing.Font("Candara", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_Paramètres.ForeColor = System.Drawing.Color.White
        Me.Button_Paramètres.Location = New System.Drawing.Point(29, 24)
        Me.Button_Paramètres.Name = "Button_Paramètres"
        Me.Button_Paramètres.Size = New System.Drawing.Size(158, 49)
        Me.Button_Paramètres.TabIndex = 8
        Me.Button_Paramètres.Text = "Paramètres"
        Me.Button_Paramètres.UseVisualStyleBackColor = False
        '
        'Label_Accueil
        '
        Me.Label_Accueil.AutoSize = True
        Me.Label_Accueil.Font = New System.Drawing.Font("Cooper Black", 12.0!)
        Me.Label_Accueil.Location = New System.Drawing.Point(404, 227)
        Me.Label_Accueil.Name = "Label_Accueil"
        Me.Label_Accueil.Size = New System.Drawing.Size(168, 36)
        Me.Label_Accueil.TabIndex = 10
        Me.Label_Accueil.Text = "ACCUEIL"
        '
        'PictureBox_MasterMind
        '
        Me.PictureBox_MasterMind.BackColor = System.Drawing.Color.Snow
        Me.PictureBox_MasterMind.Image = CType(resources.GetObject("PictureBox_MasterMind.Image"), System.Drawing.Image)
        Me.PictureBox_MasterMind.Location = New System.Drawing.Point(352, 124)
        Me.PictureBox_MasterMind.Name = "PictureBox_MasterMind"
        Me.PictureBox_MasterMind.Size = New System.Drawing.Size(280, 59)
        Me.PictureBox_MasterMind.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox_MasterMind.TabIndex = 14
        Me.PictureBox_MasterMind.TabStop = False
        '
        'Label_BandeMasterMind
        '
        Me.Label_BandeMasterMind.AutoSize = True
        Me.Label_BandeMasterMind.BackColor = System.Drawing.Color.Snow
        Me.Label_BandeMasterMind.Font = New System.Drawing.Font("Castellar", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_BandeMasterMind.ForeColor = System.Drawing.Color.Black
        Me.Label_BandeMasterMind.Location = New System.Drawing.Point(-6, 106)
        Me.Label_BandeMasterMind.Name = "Label_BandeMasterMind"
        Me.Label_BandeMasterMind.Size = New System.Drawing.Size(1065, 77)
        Me.Label_BandeMasterMind.TabIndex = 13
        Me.Label_BandeMasterMind.Text = "                                           "
        '
        'Accueil
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(999, 701)
        Me.Controls.Add(Me.PictureBox_MasterMind)
        Me.Controls.Add(Me.Label_BandeMasterMind)
        Me.Controls.Add(Me.Label_Accueil)
        Me.Controls.Add(Me.Button_Paramètres)
        Me.Controls.Add(Me.Label_J2)
        Me.Controls.Add(Me.Label_J1)
        Me.Controls.Add(Me.Button_Score)
        Me.Controls.Add(Me.Button_Arret)
        Me.Controls.Add(Me.Button_LancerPartie)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.ComboBox1)
        Me.Name = "Accueil"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Accueil MasterMind"
        CType(Me.PictureBox_MasterMind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Button_LancerPartie As Button
    Friend WithEvents Button_Arret As Button
    Friend WithEvents Button_Score As Button
    Friend WithEvents Label_J1 As Label
    Friend WithEvents Label_J2 As Label
    Friend WithEvents Button_Paramètres As Button
    Friend WithEvents Label_Accueil As Label
    Friend WithEvents PictureBox_MasterMind As PictureBox
    Friend WithEvents Label_BandeMasterMind As Label
End Class
