<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DevinerPattern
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DevinerPattern))
        Me.TB5 = New System.Windows.Forms.TextBox()
        Me.TB4 = New System.Windows.Forms.TextBox()
        Me.TB3 = New System.Windows.Forms.TextBox()
        Me.TB2 = New System.Windows.Forms.TextBox()
        Me.TB1 = New System.Windows.Forms.TextBox()
        Me.Label_J2 = New System.Windows.Forms.Label()
        Me.Button_Deviner = New System.Windows.Forms.Button()
        Me.Label_CC = New System.Windows.Forms.Label()
        Me.Label_Abs = New System.Windows.Forms.Label()
        Me.Label_P = New System.Windows.Forms.Label()
        Me.Label_PBP = New System.Windows.Forms.Label()
        Me.Label_ACJ = New System.Windows.Forms.Label()
        Me.Label_CJ = New System.Windows.Forms.Label()
        Me.Label_PP = New System.Windows.Forms.Label()
        Me.RichTextBox_Coups = New System.Windows.Forms.RichTextBox()
        Me.Label_Gagné = New System.Windows.Forms.Label()
        Me.Button_FinPartie = New System.Windows.Forms.Button()
        Me.Label_Perdu = New System.Windows.Forms.Label()
        Me.Label_CoupsRestants = New System.Windows.Forms.Label()
        Me.Timer_TpsRestant = New System.Windows.Forms.Timer(Me.components)
        Me.Label_FinDuTemps = New System.Windows.Forms.Label()
        Me.Label_AfficheTemps = New System.Windows.Forms.Label()
        Me.Label_Tps = New System.Windows.Forms.Label()
        Me.PictureBox_MasterMind = New System.Windows.Forms.PictureBox()
        Me.Label_BandeMasterMind = New System.Windows.Forms.Label()
        CType(Me.PictureBox_MasterMind, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TB5
        '
        Me.TB5.BackColor = System.Drawing.Color.AliceBlue
        Me.TB5.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB5.Location = New System.Drawing.Point(704, 252)
        Me.TB5.Name = "TB5"
        Me.TB5.Size = New System.Drawing.Size(95, 31)
        Me.TB5.TabIndex = 13
        '
        'TB4
        '
        Me.TB4.BackColor = System.Drawing.Color.AliceBlue
        Me.TB4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB4.Location = New System.Drawing.Point(536, 252)
        Me.TB4.Name = "TB4"
        Me.TB4.Size = New System.Drawing.Size(95, 31)
        Me.TB4.TabIndex = 12
        '
        'TB3
        '
        Me.TB3.BackColor = System.Drawing.Color.AliceBlue
        Me.TB3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB3.Location = New System.Drawing.Point(370, 252)
        Me.TB3.Name = "TB3"
        Me.TB3.Size = New System.Drawing.Size(95, 31)
        Me.TB3.TabIndex = 11
        '
        'TB2
        '
        Me.TB2.BackColor = System.Drawing.Color.AliceBlue
        Me.TB2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB2.Location = New System.Drawing.Point(208, 252)
        Me.TB2.Name = "TB2"
        Me.TB2.Size = New System.Drawing.Size(95, 31)
        Me.TB2.TabIndex = 10
        '
        'TB1
        '
        Me.TB1.BackColor = System.Drawing.Color.AliceBlue
        Me.TB1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB1.Location = New System.Drawing.Point(49, 252)
        Me.TB1.Name = "TB1"
        Me.TB1.Size = New System.Drawing.Size(95, 31)
        Me.TB1.TabIndex = 9
        '
        'Label_J2
        '
        Me.Label_J2.AutoSize = True
        Me.Label_J2.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_J2.Location = New System.Drawing.Point(10, 9)
        Me.Label_J2.Name = "Label_J2"
        Me.Label_J2.Size = New System.Drawing.Size(36, 25)
        Me.Label_J2.TabIndex = 8
        Me.Label_J2.Text = "J2"
        '
        'Button_Deviner
        '
        Me.Button_Deviner.BackColor = System.Drawing.Color.SteelBlue
        Me.Button_Deviner.Cursor = System.Windows.Forms.Cursors.Default
        Me.Button_Deviner.FlatAppearance.BorderSize = 0
        Me.Button_Deviner.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black
        Me.Button_Deviner.Font = New System.Drawing.Font("Candara", 10.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_Deviner.ForeColor = System.Drawing.Color.White
        Me.Button_Deviner.Location = New System.Drawing.Point(864, 240)
        Me.Button_Deviner.Name = "Button_Deviner"
        Me.Button_Deviner.Size = New System.Drawing.Size(143, 57)
        Me.Button_Deviner.TabIndex = 14
        Me.Button_Deviner.Text = "Deviner"
        Me.Button_Deviner.UseVisualStyleBackColor = False
        '
        'Label_CC
        '
        Me.Label_CC.AutoSize = True
        Me.Label_CC.Font = New System.Drawing.Font("Century", 7.875!, CType((System.Drawing.FontStyle.Italic Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_CC.Location = New System.Drawing.Point(666, 363)
        Me.Label_CC.Name = "Label_CC"
        Me.Label_CC.Size = New System.Drawing.Size(146, 25)
        Me.Label_CC.TabIndex = 16
        Me.Label_CC.Text = "Code Couleur"
        '
        'Label_Abs
        '
        Me.Label_Abs.AutoSize = True
        Me.Label_Abs.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Abs.Location = New System.Drawing.Point(666, 405)
        Me.Label_Abs.Name = "Label_Abs"
        Me.Label_Abs.Size = New System.Drawing.Size(79, 25)
        Me.Label_Abs.TabIndex = 17
        Me.Label_Abs.Text = "Absent"
        '
        'Label_P
        '
        Me.Label_P.AutoSize = True
        Me.Label_P.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_P.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_P.Location = New System.Drawing.Point(666, 430)
        Me.Label_P.Name = "Label_P"
        Me.Label_P.Size = New System.Drawing.Size(86, 25)
        Me.Label_P.TabIndex = 18
        Me.Label_P.Text = "Présent"
        '
        'Label_PBP
        '
        Me.Label_PBP.AutoSize = True
        Me.Label_PBP.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_PBP.ForeColor = System.Drawing.Color.LimeGreen
        Me.Label_PBP.Location = New System.Drawing.Point(666, 455)
        Me.Label_PBP.Name = "Label_PBP"
        Me.Label_PBP.Size = New System.Drawing.Size(219, 25)
        Me.Label_PBP.TabIndex = 19
        Me.Label_PBP.Text = "Présent et Bien Placé"
        '
        'Label_ACJ
        '
        Me.Label_ACJ.AutoSize = True
        Me.Label_ACJ.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label_ACJ.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_ACJ.Location = New System.Drawing.Point(693, 547)
        Me.Label_ACJ.Name = "Label_ACJ"
        Me.Label_ACJ.Size = New System.Drawing.Size(0, 25)
        Me.Label_ACJ.TabIndex = 21
        '
        'Label_CJ
        '
        Me.Label_CJ.AutoSize = True
        Me.Label_CJ.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label_CJ.Font = New System.Drawing.Font("Century", 7.875!, CType((System.Drawing.FontStyle.Italic Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_CJ.Location = New System.Drawing.Point(666, 512)
        Me.Label_CJ.Name = "Label_CJ"
        Me.Label_CJ.Size = New System.Drawing.Size(206, 25)
        Me.Label_CJ.TabIndex = 20
        Me.Label_CJ.Text = "Caractères jouables"
        '
        'Label_PP
        '
        Me.Label_PP.AutoSize = True
        Me.Label_PP.Font = New System.Drawing.Font("Century", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_PP.Location = New System.Drawing.Point(195, 340)
        Me.Label_PP.Name = "Label_PP"
        Me.Label_PP.Size = New System.Drawing.Size(230, 28)
        Me.Label_PP.TabIndex = 22
        Me.Label_PP.Text = "Précédents Essais"
        '
        'RichTextBox_Coups
        '
        Me.RichTextBox_Coups.BackColor = System.Drawing.Color.AliceBlue
        Me.RichTextBox_Coups.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RichTextBox_Coups.Location = New System.Drawing.Point(196, 382)
        Me.RichTextBox_Coups.Name = "RichTextBox_Coups"
        Me.RichTextBox_Coups.Size = New System.Drawing.Size(229, 431)
        Me.RichTextBox_Coups.TabIndex = 23
        Me.RichTextBox_Coups.Text = ""
        '
        'Label_Gagné
        '
        Me.Label_Gagné.AutoSize = True
        Me.Label_Gagné.Font = New System.Drawing.Font("Cooper Black", 16.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Gagné.ForeColor = System.Drawing.Color.LimeGreen
        Me.Label_Gagné.Location = New System.Drawing.Point(685, 647)
        Me.Label_Gagné.Name = "Label_Gagné"
        Me.Label_Gagné.Size = New System.Drawing.Size(204, 49)
        Me.Label_Gagné.TabIndex = 24
        Me.Label_Gagné.Text = "Trouvé !"
        Me.Label_Gagné.Visible = False
        '
        'Button_FinPartie
        '
        Me.Button_FinPartie.BackColor = System.Drawing.Color.SteelBlue
        Me.Button_FinPartie.FlatAppearance.BorderSize = 0
        Me.Button_FinPartie.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SlateGray
        Me.Button_FinPartie.Font = New System.Drawing.Font("Candara", 10.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_FinPartie.ForeColor = System.Drawing.Color.White
        Me.Button_FinPartie.Location = New System.Drawing.Point(880, 787)
        Me.Button_FinPartie.Name = "Button_FinPartie"
        Me.Button_FinPartie.Size = New System.Drawing.Size(152, 71)
        Me.Button_FinPartie.TabIndex = 25
        Me.Button_FinPartie.Text = "Ciao"
        Me.Button_FinPartie.UseVisualStyleBackColor = False
        Me.Button_FinPartie.Visible = False
        '
        'Label_Perdu
        '
        Me.Label_Perdu.AutoSize = True
        Me.Label_Perdu.Font = New System.Drawing.Font("Cooper Black", 16.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Perdu.ForeColor = System.Drawing.Color.Red
        Me.Label_Perdu.Location = New System.Drawing.Point(688, 663)
        Me.Label_Perdu.Name = "Label_Perdu"
        Me.Label_Perdu.Size = New System.Drawing.Size(189, 49)
        Me.Label_Perdu.TabIndex = 26
        Me.Label_Perdu.Text = "Perdu ! "
        Me.Label_Perdu.Visible = False
        '
        'Label_CoupsRestants
        '
        Me.Label_CoupsRestants.AutoSize = True
        Me.Label_CoupsRestants.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_CoupsRestants.Location = New System.Drawing.Point(10, 47)
        Me.Label_CoupsRestants.Name = "Label_CoupsRestants"
        Me.Label_CoupsRestants.Size = New System.Drawing.Size(160, 25)
        Me.Label_CoupsRestants.TabIndex = 27
        Me.Label_CoupsRestants.Text = "CoupsRestants"
        '
        'Timer_TpsRestant
        '
        '
        'Label_FinDuTemps
        '
        Me.Label_FinDuTemps.AutoSize = True
        Me.Label_FinDuTemps.Font = New System.Drawing.Font("Candara", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_FinDuTemps.ForeColor = System.Drawing.Color.Red
        Me.Label_FinDuTemps.Location = New System.Drawing.Point(823, 740)
        Me.Label_FinDuTemps.Name = "Label_FinDuTemps"
        Me.Label_FinDuTemps.Size = New System.Drawing.Size(215, 29)
        Me.Label_FinDuTemps.TabIndex = 28
        Me.Label_FinDuTemps.Text = "Fin du temps imparti"
        Me.Label_FinDuTemps.Visible = False
        '
        'Label_AfficheTemps
        '
        Me.Label_AfficheTemps.AutoSize = True
        Me.Label_AfficheTemps.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_AfficheTemps.Location = New System.Drawing.Point(823, 29)
        Me.Label_AfficheTemps.Name = "Label_AfficheTemps"
        Me.Label_AfficheTemps.Size = New System.Drawing.Size(161, 25)
        Me.Label_AfficheTemps.TabIndex = 29
        Me.Label_AfficheTemps.Text = "Temps restant:"
        '
        'Label_Tps
        '
        Me.Label_Tps.AutoSize = True
        Me.Label_Tps.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Tps.Location = New System.Drawing.Point(978, 29)
        Me.Label_Tps.Name = "Label_Tps"
        Me.Label_Tps.Size = New System.Drawing.Size(48, 25)
        Me.Label_Tps.TabIndex = 30
        Me.Label_Tps.Text = "Tps"
        '
        'PictureBox_MasterMind
        '
        Me.PictureBox_MasterMind.BackColor = System.Drawing.Color.Snow
        Me.PictureBox_MasterMind.Image = CType(resources.GetObject("PictureBox_MasterMind.Image"), System.Drawing.Image)
        Me.PictureBox_MasterMind.Location = New System.Drawing.Point(371, 129)
        Me.PictureBox_MasterMind.Name = "PictureBox_MasterMind"
        Me.PictureBox_MasterMind.Size = New System.Drawing.Size(280, 59)
        Me.PictureBox_MasterMind.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox_MasterMind.TabIndex = 32
        Me.PictureBox_MasterMind.TabStop = False
        '
        'Label_BandeMasterMind
        '
        Me.Label_BandeMasterMind.AutoSize = True
        Me.Label_BandeMasterMind.BackColor = System.Drawing.Color.Snow
        Me.Label_BandeMasterMind.Font = New System.Drawing.Font("Castellar", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_BandeMasterMind.ForeColor = System.Drawing.Color.Black
        Me.Label_BandeMasterMind.Location = New System.Drawing.Point(-8, 111)
        Me.Label_BandeMasterMind.Name = "Label_BandeMasterMind"
        Me.Label_BandeMasterMind.Size = New System.Drawing.Size(1065, 77)
        Me.Label_BandeMasterMind.TabIndex = 31
        Me.Label_BandeMasterMind.Text = "                                           "
        '
        'DevinerPattern
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(1050, 877)
        Me.Controls.Add(Me.PictureBox_MasterMind)
        Me.Controls.Add(Me.Label_BandeMasterMind)
        Me.Controls.Add(Me.Label_Tps)
        Me.Controls.Add(Me.Label_AfficheTemps)
        Me.Controls.Add(Me.Label_FinDuTemps)
        Me.Controls.Add(Me.Label_CoupsRestants)
        Me.Controls.Add(Me.Label_Perdu)
        Me.Controls.Add(Me.Button_FinPartie)
        Me.Controls.Add(Me.Label_Gagné)
        Me.Controls.Add(Me.RichTextBox_Coups)
        Me.Controls.Add(Me.Label_PP)
        Me.Controls.Add(Me.Label_ACJ)
        Me.Controls.Add(Me.Label_CJ)
        Me.Controls.Add(Me.Label_PBP)
        Me.Controls.Add(Me.Label_P)
        Me.Controls.Add(Me.Label_Abs)
        Me.Controls.Add(Me.Label_CC)
        Me.Controls.Add(Me.Button_Deviner)
        Me.Controls.Add(Me.TB5)
        Me.Controls.Add(Me.TB4)
        Me.Controls.Add(Me.TB3)
        Me.Controls.Add(Me.TB2)
        Me.Controls.Add(Me.TB1)
        Me.Controls.Add(Me.Label_J2)
        Me.Name = "DevinerPattern"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "DevinerPattern"
        CType(Me.PictureBox_MasterMind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TB5 As TextBox
    Friend WithEvents TB4 As TextBox
    Friend WithEvents TB3 As TextBox
    Friend WithEvents TB2 As TextBox
    Friend WithEvents TB1 As TextBox
    Friend WithEvents Label_J2 As Label
    Friend WithEvents Button_Deviner As Button
    Friend WithEvents Label_CC As Label
    Friend WithEvents Label_Abs As Label
    Friend WithEvents Label_P As Label
    Friend WithEvents Label_PBP As Label
    Friend WithEvents Label_ACJ As Label
    Friend WithEvents Label_CJ As Label
    Friend WithEvents Label_PP As Label
    Friend WithEvents RichTextBox_Coups As RichTextBox
    Friend WithEvents Label_Gagné As Label
    Friend WithEvents Button_FinPartie As Button
    Friend WithEvents Label_Perdu As Label
    Friend WithEvents Label_CoupsRestants As Label
    Friend WithEvents Timer_TpsRestant As Timer
    Friend WithEvents Label_FinDuTemps As Label
    Friend WithEvents Label_AfficheTemps As Label
    Friend WithEvents Label_Tps As Label
    Friend WithEvents PictureBox_MasterMind As PictureBox
    Friend WithEvents Label_BandeMasterMind As Label
End Class
