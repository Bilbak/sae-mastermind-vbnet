Imports System.ComponentModel
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class ChoixPattern
    Private Sub TB_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TB1.KeyPress, TB2.KeyPress, TB3.KeyPress, TB4.KeyPress, TB5.KeyPress
        If e.KeyChar = vbBack Then
            Exit Sub

        ElseIf sender.Text.Length = 1 Then
            e.Handled = True

        ElseIf CaractereJouable(e.KeyChar) = False Then
            e.Handled = True
        End If
    End Sub

    Private Sub Button_Soumettre_Click(sender As Object, e As EventArgs) Handles Button_Soumettre.Click
        If Trim(TB1.Text) <> "" AndAlso
            Trim(TB2.Text) <> "" AndAlso
            Trim(TB3.Text) <> "" AndAlso
            Trim(TB4.Text) <> "" AndAlso
            Trim(TB5.Text) <> "" Then

            DevinerPattern.Label_PBP.ForeColor = getCouleurPBP()
            DevinerPattern.Label_P.ForeColor = getCouleurP()
            DevinerPattern.Label_J2.Text = "J2" & " : " & Accueil.ComboBox2.Text
            DevinerPattern.Label_ACJ.Text = ""
            DevinerPattern.Label_CoupsRestants.Text = "Nombre de coups restants : " & getCpsRestants()
            DevinerPattern.Label_Tps.Text = TimerToString(getTpsRestant)
            For Each s As String In getCaractJouables()
                DevinerPattern.Label_ACJ.Text += " " & s
            Next
            DevinerPattern.Show()
            Me.Hide()
            DevinerPattern.Timer_TpsRestant.Start()

        Else
            MsgBox("Veuillez remplir toutes les cases",, "Erreur dans les caractères saisis")
        End If
    End Sub

    Private Sub VoirMdp_MouseDown(ByVal sender As System.Object, ByVal e As MouseEventArgs) Handles VoirMdp.MouseDown
        TB1.PasswordChar = ""
        TB2.PasswordChar = ""
        TB3.PasswordChar = ""
        TB4.PasswordChar = ""
        TB5.PasswordChar = ""
    End Sub

    Private Sub VoirMdp_MouseUp(ByVal sender As System.Object, ByVal e As MouseEventArgs) Handles VoirMdp.MouseUp
        TB1.PasswordChar = "*"
        TB2.PasswordChar = "*"
        TB3.PasswordChar = "*"
        TB4.PasswordChar = "*"
        TB5.PasswordChar = "*"
    End Sub


    Private Sub ChoixPattern_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Accueil.Show()
    End Sub
End Class