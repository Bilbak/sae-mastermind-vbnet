<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChoixPattern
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChoixPattern))
        Me.Label_J1 = New System.Windows.Forms.Label()
        Me.TB1 = New System.Windows.Forms.TextBox()
        Me.TB2 = New System.Windows.Forms.TextBox()
        Me.TB3 = New System.Windows.Forms.TextBox()
        Me.TB4 = New System.Windows.Forms.TextBox()
        Me.TB5 = New System.Windows.Forms.TextBox()
        Me.Button_Soumettre = New System.Windows.Forms.Button()
        Me.Label_CJ = New System.Windows.Forms.Label()
        Me.Label_ACJ = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox_MasterMind = New System.Windows.Forms.PictureBox()
        Me.Label_BandeMasterMind = New System.Windows.Forms.Label()
        Me.VoirMdp = New System.Windows.Forms.Button()
        CType(Me.PictureBox_MasterMind, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label_J1
        '
        Me.Label_J1.AutoSize = True
        Me.Label_J1.Font = New System.Drawing.Font("Century", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_J1.Location = New System.Drawing.Point(12, 9)
        Me.Label_J1.Name = "Label_J1"
        Me.Label_J1.Size = New System.Drawing.Size(103, 25)
        Me.Label_J1.TabIndex = 1
        Me.Label_J1.Text = "Label_J1"
        '
        'TB1
        '
        Me.TB1.BackColor = System.Drawing.Color.AliceBlue
        Me.TB1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB1.Location = New System.Drawing.Point(62, 241)
        Me.TB1.Name = "TB1"
        Me.TB1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TB1.Size = New System.Drawing.Size(95, 31)
        Me.TB1.TabIndex = 2
        '
        'TB2
        '
        Me.TB2.BackColor = System.Drawing.Color.AliceBlue
        Me.TB2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB2.Location = New System.Drawing.Point(221, 241)
        Me.TB2.Name = "TB2"
        Me.TB2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TB2.Size = New System.Drawing.Size(95, 31)
        Me.TB2.TabIndex = 3
        '
        'TB3
        '
        Me.TB3.BackColor = System.Drawing.Color.AliceBlue
        Me.TB3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB3.Location = New System.Drawing.Point(383, 241)
        Me.TB3.Name = "TB3"
        Me.TB3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TB3.Size = New System.Drawing.Size(95, 31)
        Me.TB3.TabIndex = 4
        '
        'TB4
        '
        Me.TB4.BackColor = System.Drawing.Color.AliceBlue
        Me.TB4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB4.Location = New System.Drawing.Point(549, 241)
        Me.TB4.Name = "TB4"
        Me.TB4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TB4.Size = New System.Drawing.Size(95, 31)
        Me.TB4.TabIndex = 5
        '
        'TB5
        '
        Me.TB5.BackColor = System.Drawing.Color.AliceBlue
        Me.TB5.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB5.Location = New System.Drawing.Point(717, 241)
        Me.TB5.Name = "TB5"
        Me.TB5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TB5.Size = New System.Drawing.Size(95, 31)
        Me.TB5.TabIndex = 6
        '
        'Button_Soumettre
        '
        Me.Button_Soumettre.BackColor = System.Drawing.Color.SteelBlue
        Me.Button_Soumettre.FlatAppearance.BorderSize = 0
        Me.Button_Soumettre.FlatAppearance.MouseOverBackColor = System.Drawing.Color.PaleVioletRed
        Me.Button_Soumettre.Font = New System.Drawing.Font("Candara", 10.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_Soumettre.ForeColor = System.Drawing.Color.White
        Me.Button_Soumettre.Location = New System.Drawing.Point(56, 389)
        Me.Button_Soumettre.Name = "Button_Soumettre"
        Me.Button_Soumettre.Size = New System.Drawing.Size(233, 58)
        Me.Button_Soumettre.TabIndex = 7
        Me.Button_Soumettre.Text = "Soumettre"
        Me.Button_Soumettre.UseVisualStyleBackColor = False
        '
        'Label_CJ
        '
        Me.Label_CJ.AutoSize = True
        Me.Label_CJ.Font = New System.Drawing.Font("Century", 7.875!, CType((System.Drawing.FontStyle.Italic Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_CJ.Location = New System.Drawing.Point(611, 372)
        Me.Label_CJ.Name = "Label_CJ"
        Me.Label_CJ.Size = New System.Drawing.Size(206, 25)
        Me.Label_CJ.TabIndex = 8
        Me.Label_CJ.Text = "Caractères jouables"
        '
        'Label_ACJ
        '
        Me.Label_ACJ.AutoSize = True
        Me.Label_ACJ.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_ACJ.Location = New System.Drawing.Point(648, 408)
        Me.Label_ACJ.Name = "Label_ACJ"
        Me.Label_ACJ.Size = New System.Drawing.Size(0, 25)
        Me.Label_ACJ.TabIndex = 9
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(51, 191)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(293, 28)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Choisissez un pattern :" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'PictureBox_MasterMind
        '
        Me.PictureBox_MasterMind.BackColor = System.Drawing.Color.Snow
        Me.PictureBox_MasterMind.Image = CType(resources.GetObject("PictureBox_MasterMind.Image"), System.Drawing.Image)
        Me.PictureBox_MasterMind.Location = New System.Drawing.Point(292, 69)
        Me.PictureBox_MasterMind.Name = "PictureBox_MasterMind"
        Me.PictureBox_MasterMind.Size = New System.Drawing.Size(280, 59)
        Me.PictureBox_MasterMind.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox_MasterMind.TabIndex = 12
        Me.PictureBox_MasterMind.TabStop = False
        '
        'Label_BandeMasterMind
        '
        Me.Label_BandeMasterMind.AutoSize = True
        Me.Label_BandeMasterMind.BackColor = System.Drawing.Color.Snow
        Me.Label_BandeMasterMind.Font = New System.Drawing.Font("Castellar", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_BandeMasterMind.ForeColor = System.Drawing.Color.Black
        Me.Label_BandeMasterMind.Location = New System.Drawing.Point(4, 54)
        Me.Label_BandeMasterMind.Name = "Label_BandeMasterMind"
        Me.Label_BandeMasterMind.Size = New System.Drawing.Size(873, 77)
        Me.Label_BandeMasterMind.TabIndex = 11
        Me.Label_BandeMasterMind.Text = "                                   " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'VoirMdp
        '
        Me.VoirMdp.BackColor = System.Drawing.Color.Snow
        Me.VoirMdp.ForeColor = System.Drawing.SystemColors.ActiveCaption
        Me.VoirMdp.Image = CType(resources.GetObject("VoirMdp.Image"), System.Drawing.Image)
        Me.VoirMdp.Location = New System.Drawing.Point(402, 309)
        Me.VoirMdp.Margin = New System.Windows.Forms.Padding(6)
        Me.VoirMdp.Name = "VoirMdp"
        Me.VoirMdp.Size = New System.Drawing.Size(54, 37)
        Me.VoirMdp.TabIndex = 14
        Me.VoirMdp.UseVisualStyleBackColor = False
        '
        'ChoixPattern
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(878, 488)
        Me.Controls.Add(Me.VoirMdp)
        Me.Controls.Add(Me.PictureBox_MasterMind)
        Me.Controls.Add(Me.Label_BandeMasterMind)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label_ACJ)
        Me.Controls.Add(Me.Label_CJ)
        Me.Controls.Add(Me.Button_Soumettre)
        Me.Controls.Add(Me.TB5)
        Me.Controls.Add(Me.TB4)
        Me.Controls.Add(Me.TB3)
        Me.Controls.Add(Me.TB2)
        Me.Controls.Add(Me.TB1)
        Me.Controls.Add(Me.Label_J1)
        Me.Name = "ChoixPattern"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Choix du Pattern"
        CType(Me.PictureBox_MasterMind, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label_J1 As Label
    Friend WithEvents TB1 As TextBox
    Friend WithEvents TB2 As TextBox
    Friend WithEvents TB3 As TextBox
    Friend WithEvents TB4 As TextBox
    Friend WithEvents TB5 As TextBox
    Friend WithEvents Button_Soumettre As Button
    Friend WithEvents Label_CJ As Label
    Friend WithEvents Label_ACJ As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox_MasterMind As PictureBox
    Friend WithEvents Label_BandeMasterMind As Label
    Friend WithEvents VoirMdp As Button
End Class
