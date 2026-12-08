Imports System.ComponentModel
Imports System.IO

Public Class Accueil
    Private Sub Accueil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDown
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDown

        Paramètres.HScrollBar_TpsMax.Minimum = 30000
        Paramètres.Label_TpsMin.Text = TimerToString(30000)
        Paramètres.HScrollBar_TpsMax.Maximum = 5 * 60000 + Paramètres.HScrollBar_TpsMax.Minimum
        Paramètres.Label_TpsMax.Text = TimerToString(5 * 60000)
        Paramètres.NumericUpDown1.Minimum = 5
        Paramètres.NumericUpDown1.Maximum = 25

        For i As Integer = 0 To getNbJoueurs() - 1
            ComboBox1.Items.Add(getJoueur(i).nom)
            ComboBox2.Items.Add(getJoueur(i).nom)
        Next
    End Sub

    Private Sub ComboBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ComboBox1.KeyPress, ComboBox2.KeyPress

        If e.KeyChar = ChrW(Keys.Enter) Then
            sender.DroppedDown = False
        Else
            sender.DroppedDown = True
        End If

    End Sub

    Private Sub MajJoueur()
        If EstPresent(ComboBox1.Text) = False Then
            AjtJ(ComboBox1.Text)
            ComboBox1.Items.Add(ComboBox1.Text)
            ComboBox2.Items.Add(ComboBox1.Text)
        End If

        If EstPresent(ComboBox2.Text) = False Then
            AjtJ(ComboBox2.Text)
            ComboBox1.Items.Add(ComboBox2.Text)
            ComboBox2.Items.Add(ComboBox2.Text)
        End If

    End Sub
    Private Sub Button_LancerPartie_Click(sender As Object, e As EventArgs) Handles Button_LancerPartie.Click

        If Trim(ComboBox1.Text) <> "" AndAlso
           Trim(ComboBox2.Text <> "") AndAlso
           ComboBox1.Text <> ComboBox2.Text Then

            MajJoueur()
            ChoixPattern.Label_J1.Text = "J1" & " : " & ComboBox1.Text
            ChoixPattern.Label_ACJ.Text = ""
            For Each s As String In getCaractJouables()
                ChoixPattern.Label_ACJ.Text += " " & s
            Next
            ChoixPattern.Show()
            Me.Hide()

        Else
            If Trim(ComboBox1.Text) = "" Then
                MsgBox("Veuillez saisir un nom pour le joueur 1",, "Erreur dans la saisie des joueurs")
            End If

            If Trim(ComboBox2.Text) = "" Then
                MsgBox("Veuillez saisir un nom pour le joueur 2",, "Erreur dans la saisie des joueurs")
            End If

            If ComboBox1.Text = ComboBox2.Text AndAlso Trim(ComboBox1.Text) <> "" Then
                MsgBox("Les deux joueurs ne peuvent pas avoir le même nom")
            End If

        End If

    End Sub

    Private Sub ComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged, ComboBox2.SelectedIndexChanged
        If sender.DroppedDown = True Then sender.DroppedDown = False
    End Sub

    Private Sub Button_Arret_Click(sender As Object, e As EventArgs) Handles Button_Arret.Click
        Me.Close()
    End Sub

    Private Sub Button_Score_Click(sender As Object, e As EventArgs) Handles Button_Score.Click
        For i As Integer = 0 To getNbJoueurs() - 1
            Statistiques.ListBox_Nom.Items.Add(getJoueur(i).nom)
            Statistiques.ListBox_Score.Items.Add(getJoueur(i).score)
            If getJoueur(i).meilleurTemps = getTpsMax() Then
                Statistiques.ListBox_MTps.Items.Add("N/A")
            Else
                Statistiques.ListBox_MTps.Items.Add(TimerToString(getJoueur(i).meilleurTemps))
            End If
            Statistiques.ListBox_NbPJ1.Items.Add(getJoueur(i).nbPartiesJ1)
            Statistiques.ListBox_NbPJ2.Items.Add(getJoueur(i).nbPartiesJ2)
            Statistiques.ListBox_CumulTps.Items.Add(TimerToString(getJoueur(i).cumulTemps))
            Statistiques.ComboBox_JStats.Items.Add(getJoueur(i).nom)
        Next

        Me.Hide()
        Statistiques.Show()
    End Sub

    Private Sub Button_Paramètres_Click(sender As Object, e As EventArgs) Handles Button_Paramètres.Click
        initParamètres()
        Me.Hide()
        Paramètres.Show()
    End Sub

    Private Sub initParamètres()
        Paramètres.TB1.Text = getCaractJouables(0)
        Paramètres.TB2.Text = getCaractJouables(1)
        Paramètres.TB3.Text = getCaractJouables(2)
        Paramètres.TB4.Text = getCaractJouables(3)
        Paramètres.TB5.Text = getCaractJouables(4)

        Paramètres.HScrollBar_TpsMax.Value = getTpsMax()
        Paramètres.Label_TpsChoisi.Text = TimerToString(getTpsMax)
        Paramètres.NumericUpDown1.Value = getCpsMax()

        For i As Integer = 0 To getCouleursPBP.Length - 1
            If getCouleursPBP(i) = getCouleurPBP() Then
                For Each cb As CheckBox In Paramètres.GroupBox_ChoixCouleurPBP.Controls
                    If cb.Text = getNomsCouleursPBP(i) Then
                        cb.Enabled = False
                    Else
                        cb.Enabled = True
                    End If
                Next
            End If
        Next

        For i As Integer = 0 To getCouleursP.Length - 1
            If getCouleursP(i) = getCouleurP() Then
                For Each cb As CheckBox In Paramètres.GroupBox_ChoixCouleurP.Controls
                    If cb.Text = getNomsCouleursP(i) Then
                        cb.Enabled = False
                    Else
                        cb.Enabled = True
                    End If
                Next
            End If
        Next
    End Sub

End Class