Imports System.Reflection
Imports System.Runtime.InteropServices.ComTypes
Imports Microsoft.VisualBasic.Devices


Public Class DevinerPattern
    Private Sub TB_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TB1.KeyPress, TB2.KeyPress, TB3.KeyPress, TB4.KeyPress, TB5.KeyPress

        If e.KeyChar = vbBack Then
            Exit Sub

        ElseIf sender.Text.Length = 1 Then
            e.Handled = True

        ElseIf CaractereJouable(e.KeyChar) = False Then
            e.Handled = True
        End If

    End Sub

    Private Sub DevinerPattern_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label_CoupsRestants.Text = "Nombre de coups restants : " & getCpsRestants()
        Timer_TpsRestant.Interval = 1000
        Label_Tps.Text = TimerToString(getTpsRestant)
    End Sub

    Private Sub Button_Deviner_Click(sender As Object, e As EventArgs) Handles Button_Deviner.Click
        If Trim(TB1.Text) <> "" AndAlso
            Trim(TB2.Text) <> "" AndAlso
            Trim(TB3.Text) <> "" AndAlso
            Trim(TB4.Text) <> "" AndAlso
            Trim(TB5.Text) <> "" Then

            Dim CombinaisonRecherchee() As String = {ChoixPattern.TB1.Text, ChoixPattern.TB2.Text,
                                            ChoixPattern.TB3.Text, ChoixPattern.TB4.Text, ChoixPattern.TB5.Text}
            Dim TextBoxEntrees() As TextBox = {TB1, TB2, TB3, TB4, TB5}
            Dim TextBoxTraitees() As Boolean = {False, False, False, False, False}

            Dim IndexPBP() As Integer = TraitementCaractPresentEtBienPlace(CombinaisonRecherchee, TextBoxEntrees, TextBoxTraitees)
            Dim IndexP() As Integer = TraitementCaractPresent(CombinaisonRecherchee, TextBoxEntrees, TextBoxTraitees)

            For Each tb As TextBox In TextBoxEntrees
                If tb.BackColor <> SystemColors.Window Then
                    tb.BackColor = SystemColors.Window
                End If
            Next

            For i As Integer = 0 To 4

                If IndexPBP.Contains(i) = True Then
                    AffichagePresentEtBienPlace(TextBoxEntrees(i))

                ElseIf IndexP.Contains(i) = True Then
                    AffichagePresent(TextBoxEntrees(i))

                Else
                    RichTextBox_Coups.AppendText(" " & TextBoxEntrees(i).Text)
                    RichTextBox_Coups.Select(RichTextBox_Coups.Text.LastIndexOf(TextBoxEntrees(i).Text), TextBoxEntrees(i).Text.Length)
                    RichTextBox_Coups.SelectionColor = Color.Black
                End If
            Next

            setCpsRestants(getCpsRestants() - 1)
            Label_CoupsRestants.Text = "Nombre de coups restants : " & getCpsRestants()

            If Trouve(TextBoxEntrees) = True Then

                Label_Gagné.Visible = True
                Button_FinPartie.Visible = True
                Button_Deviner.Enabled = False
                Timer_TpsRestant.Stop()

                majStatsJ1(Accueil.ComboBox1.Text, False)
                majStatsJ2(Accueil.ComboBox2.Text, True, getTpsMax() - getTpsRestant())

                jouerMusique(getBruitageWin, False)


            ElseIf getCpsRestants() = 0 Then
                Label_Perdu.Visible = True
                Button_FinPartie.Visible = True
                Button_Deviner.Enabled = False
                Timer_TpsRestant.Stop()

                majStatsJ1(Accueil.ComboBox1.Text, True)
                majStatsJ2(Accueil.ComboBox2.Text, False, getTpsMax() - getTpsRestant())
                jouerMusique(getBruitageLose, False)

            End If

            RichTextBox_Coups.AppendText(vbCrLf)

        Else
            MsgBox("Veuillez remplir toutes les cases",, "Erreur dans les caractères saisis")
        End If

    End Sub

    Private Const TRAITE As String = "Traité"
    Private Function TraitementCaractPresentEtBienPlace(CombinaisonRecherchee() As String, TextBoxEntrees() As TextBox, TextBoxTraitees() As Boolean)
        Dim IndexPBP() As Integer = {-1, -1, -1, -1, -1}

        For i As Integer = 0 To 4
            If (CombinaisonRecherchee(i) = TextBoxEntrees(i).Text) Then
                IndexPBP(i) = i
                CombinaisonRecherchee(i) = TRAITE
                TextBoxTraitees(i) = True
            End If
        Next

        Return IndexPBP
    End Function

    Private Function TraitementCaractPresent(CombinaisonRecherchee() As String, TextBoxEntrees() As TextBox, TextBoxTraitees() As Boolean)
        Dim IndexP() As Integer = {-1, -1, -1, -1, -1}

        For i As Integer = 0 To 4
            If CombinaisonRecherchee.Contains(TextBoxEntrees(i).Text) = True AndAlso
                TextBoxTraitees(i) = False Then

                IndexP(i) = i
                TextBoxTraitees(i) = True

                For j As Integer = 0 To 4
                    If CombinaisonRecherchee(j) = TextBoxEntrees(i).Text Then
                        CombinaisonRecherchee(j) = TRAITE
                        Exit For
                    End If
                Next

            End If
        Next

        Return IndexP
    End Function

    Private Sub AffichagePresentEtBienPlace(tb As TextBox)
        tb.BackColor = getCouleurPBP()
        RichTextBox_Coups.AppendText(" " & tb.Text)
        RichTextBox_Coups.Select(RichTextBox_Coups.Text.LastIndexOf(tb.Text), tb.Text.Length)
        RichTextBox_Coups.SelectionColor = getCouleurPBP()
    End Sub

    Private Sub AffichagePresent(tb As TextBox)
        tb.BackColor = getCouleurP()
        RichTextBox_Coups.AppendText(" " & tb.Text)
        RichTextBox_Coups.Select(RichTextBox_Coups.Text.LastIndexOf(tb.Text), tb.Text.Length)
        RichTextBox_Coups.SelectionColor = getCouleurP()
    End Sub
    Private Function Trouve(TextBoxEntrees() As TextBox)
        For Each tb As TextBox In TextBoxEntrees
            If tb.BackColor <> getCouleurPBP() Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub Timer_TpsRestant_Tick(sender As Object, e As EventArgs) Handles Timer_TpsRestant.Tick
        setTpsRestant(getTpsRestant() - 1000)

        If getTpsRestant() <= 15000 Then
            Label_Tps.ForeColor = Color.Red
        End If

        Label_Tps.Text = TimerToString(getTpsRestant)

        If (getTpsRestant() <= 0) Then
            Label_Perdu.Visible = True
            Label_FinDuTemps.Visible = True
            Button_FinPartie.Visible = True
            Button_Deviner.Enabled = False
            Timer_TpsRestant.Stop()

            majStatsJ1(Accueil.ComboBox1.Text, True)
            majStatsJ2(Accueil.ComboBox2.Text, False, getTpsMax() - getTpsRestant())
            jouerMusique(getBruitageLose, False)

        End If
    End Sub

    Private Sub ResetForm()
        setCpsRestants(getCpsMax)
        setTpsRestant(getTpsMax())
        Label_Tps.ForeColor = Color.Black

        Label_Gagné.Visible = False
        Label_Perdu.Visible = False
        Label_FinDuTemps.Visible = False
        Button_FinPartie.Visible = False
        Button_Deviner.Enabled = True

        RichTextBox_Coups.Clear()
        TB1.Clear()
        TB2.Clear()
        TB3.Clear()
        TB4.Clear()
        TB5.Clear()
        If TB1.BackColor <> SystemColors.Window Then TB1.BackColor = SystemColors.Window
        If TB2.BackColor <> SystemColors.Window Then TB2.BackColor = SystemColors.Window
        If TB3.BackColor <> SystemColors.Window Then TB3.BackColor = SystemColors.Window
        If TB4.BackColor <> SystemColors.Window Then TB4.BackColor = SystemColors.Window
        If TB5.BackColor <> SystemColors.Window Then TB5.BackColor = SystemColors.Window
        ChoixPattern.TB1.Clear()
        ChoixPattern.TB2.Clear()
        ChoixPattern.TB3.Clear()
        ChoixPattern.TB4.Clear()
        ChoixPattern.TB5.Clear()
    End Sub

    Private Sub Button_FinPartie_Click(sender As Object, e As EventArgs) Handles Button_FinPartie.Click
        Dim tmp As String = Accueil.ComboBox1.Text
        Accueil.ComboBox1.Text = Accueil.ComboBox2.Text
        Accueil.ComboBox2.Text = tmp
        If getSiMusique() = True Then
            jouerMusique(getMusiquePrincipale, True)
        Else
            arreterMusique()
        End If

        Me.Hide()
        ResetForm()
        Accueil.Show()
    End Sub
    Private Sub RichTextBox_Coups_KeyPress(sender As Object, e As KeyPressEventArgs) Handles RichTextBox_Coups.KeyPress
        e.Handled = True
    End Sub

    Private Sub DevinerPattern_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Accueil.Show()
    End Sub
End Class