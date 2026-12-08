Imports System.Runtime.Remoting.Lifetime
Imports System.Security.Cryptography

Public Class Paramètres
    Private Sub TB_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TB1.KeyPress, TB2.KeyPress, TB3.KeyPress, TB4.KeyPress, TB5.KeyPress
        If e.KeyChar = vbBack Then
            Exit Sub

        ElseIf sender.Text.Length = 1 Then
            e.Handled = True
        End If

    End Sub

    Private Sub Button_ModifCJ_Click(sender As Object, e As EventArgs) Handles Button_ModifCJ.Click
        Dim tabCJ() As String = {TB1.Text, TB2.Text, TB3.Text, TB4.Text, TB5.Text}

        For Each tb As TextBox In GroupBox_CJ.Controls
            If tb.Text = "" Then
                MsgBox("Veuillez entrer un caractère dans chaque case",, "Erreur dans la saisie des nouveaux caractères")
                Exit Sub
            ElseIf (Unique(tb.Text) = False) Then
                MsgBox("Veuillez entrer des caractères différents",, "Erreur dans la saisie des nouveaux caractères")
                Exit Sub
            End If
        Next

        If TabEgaux(getCaractJouables(), tabCJ) = True Then
            MsgBox("Ce sont les mêmes caractères déjà définis",, "Erreur dans la saisie des nouveaux caractères")
            Exit Sub
        End If

        setCaractJouables(tabCJ)
        MsgBox("Caractères jouables modifiés",, "Modification des caractères jouables")

    End Sub

    Private nbCheckedPBP As Integer = 0
    Private nbCheckedP As Integer = 0
    Private Sub Button_Retour_Click(sender As Object, e As EventArgs) Handles Button_Retour.Click
        For Each cb As CheckBox In GroupBox_ChoixCouleurPBP.Controls
            cb.Checked = False
        Next
        For Each cb As CheckBox In GroupBox_ChoixCouleurP.Controls
            cb.Checked = False
        Next
        nbCheckedPBP = 0
        nbCheckedP = 0
        Me.Hide()
        Accueil.Show()
    End Sub

    Private Function Unique(s As String)
        Dim nb As Integer = 0
        For Each tb As TextBox In GroupBox_CJ.Controls
            If tb.Text = s Then
                nb += 1
            End If
            If nb > 1 Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub CBPBP_CheckedChanged(sender As Object, e As EventArgs) Handles CB_VERT.CheckedChanged, CB_JAUNE.CheckedChanged, CB_ROSE.CheckedChanged
        If sender.Checked Then
            nbCheckedPBP += 1
            If nbCheckedPBP > 1 Then
                MsgBox("Impossible de sélectionner plus de une couleur",, "Erreur dans le choix de la couleur")
                sender.Checked = False
            End If
        Else
            nbCheckedPBP -= 1
        End If
    End Sub

    Private Sub Button_ModifierCPBP_Click(sender As Object, e As EventArgs) Handles Button_ModifierCPBP.Click
        For Each cb As CheckBox In GroupBox_ChoixCouleurPBP.Controls
            If (cb.Checked = True) Then
                For i As Integer = 0 To getNomsCouleursPBP.Length - 1
                    If (cb.Text = getnomsCouleursPBP(i)) Then
                        setCouleurPBP(getCouleursPBP(i))
                        MsgBox("Couleur modifiée",, "Modification de la couleur des caractères présents et bien placés")
                        Exit Sub
                    End If
                Next
            End If
        Next
        MsgBox("Veuillez cocher une couleur",, "Erreur dans le choix de la couleur")
    End Sub

    Private Sub CBP_CheckedChanged(sender As Object, e As EventArgs) Handles CB_BLEU.CheckedChanged, CB_VIOLET.CheckedChanged, CB_ORANGE.CheckedChanged
        If sender.Checked Then
            nbCheckedP += 1
            If nbCheckedP > 1 Then
                MsgBox("Impossible de sélectionner plus de une couleur",, "Erreur dans le choix de la couleur")
                sender.Checked = False
            End If
        Else
            nbCheckedP -= 1
        End If
    End Sub

    Private Sub Button_ModifierCP_Click(sender As Object, e As EventArgs) Handles Button_ModifierCP.Click
        For Each cb As CheckBox In GroupBox_ChoixCouleurP.Controls
            If (cb.Checked = True) Then
                For i As Integer = 0 To getNomsCouleursP.Length - 1
                    If (cb.Text = getNomsCouleursP(i)) Then
                        setCouleurP(getCouleursP(i))
                        MsgBox("Couleur modifiée",, "Modification de la couleur des caractères présents")
                        Exit Sub
                    End If
                Next
            End If
        Next
        MsgBox("Veuillez cocher une couleur",, "Erreur dans le choix de la couleur")
    End Sub

    Private Sub Paramètres_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        HScrollBar_TpsMax.SmallChange = 10000
        HScrollBar_TpsMax.LargeChange = 30000
        NumericUpDown1.Increment = 1
        OpenFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        OpenFileDialog1.Title = "Choississez votre nouveau fichier texte"
        OpenFileDialog1.Multiselect = False
        OpenFileDialog1.InitialDirectory = "C:"
    End Sub

    Private Sub HScrollBar_TpsMax_Scroll(sender As Object, e As ScrollEventArgs) Handles HScrollBar_TpsMax.Scroll
        If HScrollBar_TpsMax.Value < HScrollBar_TpsMax.Minimum Then HScrollBar_TpsMax.Value = HScrollBar_TpsMax.Minimum
        If HScrollBar_TpsMax.Value > HScrollBar_TpsMax.Maximum Then HScrollBar_TpsMax.Value = HScrollBar_TpsMax.Maximum
        Label_TpsChoisi.Text = TimerToString(HScrollBar_TpsMax.Value)
    End Sub

    Private Sub Button_ModifierTpsMax_Click(sender As Object, e As EventArgs) Handles Button_ModifierTpsMax.Click
        If HScrollBar_TpsMax.Value = getTpsMax() Then
            MsgBox("Le temps maximum est déja défini comme égal à : " & TimerToString(getTpsMax),, "Erreur dans le choix de la limite de temps")
        Else
            For i As Integer = 0 To getNbJoueurs() - 1
                If getJoueur(i).meilleurTemps = getTpsMax() Then
                    modifMT(i, HScrollBar_TpsMax.Value)
                End If
            Next
            setTpsMax(HScrollBar_TpsMax.Value)
            setTpsRestant(HScrollBar_TpsMax.Value)
            MsgBox("Temps maximum modifié",, "Choix de la limite de temps")
        End If
    End Sub

    Private Sub NumericUpDown1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles NumericUpDown1.KeyPress
        If e.KeyChar = vbBack Then
            Exit Sub

        ElseIf Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True

        ElseIf sender.Text & e.KeyChar > 30 Then
            e.Handled = True
        End If
    End Sub

    Private Sub Button_ModifierNbCptsMax_Click(sender As Object, e As EventArgs) Handles Button_ModifierNbCptsMax.Click
        If NumericUpDown1.Value = getCpsMax() Then
            MsgBox("Le nombre de coups maximum est déja défini comme égal à : " & getCpsMax(),, "Erreur dans le choix du nombre de coup maximum")
        Else
            setCpsMax(NumericUpDown1.Value)
            setCpsRestants(NumericUpDown1.Value)
            MsgBox("Nombre de coups max modifié",, "Choix du nombre de coups maximum possible")
        End If
    End Sub

    Private Sub Button_ChoixNvFichierJ_Click(sender As Object, e As EventArgs) Handles Button_ChoixNvFichierJ.Click
        Dim result = OpenFileDialog1.ShowDialog()
        If result = DialogResult.OK Then
            If OpenFileDialog1.FileName <> "" Then
                setFichierJoueurs(OpenFileDialog1.FileName)
            End If
        End If
    End Sub

    Private Sub Button_DésactiverMusique_Click(sender As Object, e As EventArgs) Handles Button_DésactiverMusique.Click
        My.Computer.Audio.Stop()
        Button_DésactiverMusique.Visible = False
        Button_RéactiverMusique.Visible = True
        inverserSiMusique()
    End Sub

    Private Sub Button_RéactiverMusique_Click(sender As Object, e As EventArgs) Handles Button_RéactiverMusique.Click
        jouerMusique(getMusiquePrincipale, True)
        Button_RéactiverMusique.Visible = False
        Button_DésactiverMusique.Visible = True
        inverserSiMusique()
    End Sub

End Class