Public Class Statistiques
    Private Sub ListBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox_Nom.SelectedIndexChanged, ListBox_Score.SelectedIndexChanged, ListBox_MTps.SelectedIndexChanged, ListBox_NbPJ1.SelectedIndexChanged, ListBox_NbPJ2.SelectedIndexChanged, ListBox_CumulTps.SelectedIndexChanged

        Dim i As Integer = sender.SelectedIndex
        For Each lb As ListBox In GroupBox_LB.Controls
            lb.SelectedIndex = i
            ComboBox_JStats.SelectedIndex = i
        Next

    End Sub

    Private Sub Button_TNoms_Click(sender As Object, e As EventArgs) Handles Button_TNoms.Click
        ListBox_Nom.Sorted = True
        Dim JoueursTries As Joueurs = TriNom(ListBox_Nom)

        For i As Integer = 0 To getNbJoueurs() - 1
            ComboBox_JStats.Items(i) = JoueursTries.getJoueur(i).nom
            ListBox_Score.Items(i) = JoueursTries.getJoueur(i).score
            If JoueursTries.getJoueur(i).meilleurTemps = getTpsMax() Then
                ListBox_MTps.Items(i) = "N/A"
            Else
                ListBox_MTps.Items(i) = TimerToString(JoueursTries.getJoueur(i).meilleurTemps)
            End If
            ListBox_NbPJ1.Items(i) = JoueursTries.getJoueur(i).nbPartiesJ1
            ListBox_NbPJ2.Items(i) = JoueursTries.getJoueur(i).nbPartiesJ2
            ListBox_CumulTps.Items(i) = TimerToString(JoueursTries.getJoueur(i).cumulTemps)
        Next

        Button_TNoms.Enabled = False
        Button_MT.Enabled = True
        Button_TScore.Enabled = True
    End Sub

    Private Sub Button_Retour_Click(sender As Object, e As EventArgs) Handles Button_Retour.Click
        Me.Hide()
        ResetStats()
        Accueil.Show()
    End Sub

    Private Sub ResetStats()
        For Each lb As ListBox In GroupBox_LB.Controls
            lb.Items.Clear()
        Next
        ComboBox_JStats.Items.Clear()
        Button_TNoms.Enabled = True
        Button_TScore.Enabled = True
        Button_MT.Enabled = True
    End Sub

    Private Sub Button_MT_Click(sender As Object, e As EventArgs) Handles Button_MT.Click
        ListBox_Nom.Sorted = False

        toTimer(ListBox_MTps)
        Dim valeursTriees(ListBox_MTps.Items.Count - 1) As Double
        For i As Integer = 0 To ListBox_MTps.Items.Count - 1
            valeursTriees(i) = ListBox_MTps.Items(i)
        Next
        Array.Sort(valeursTriees)
        For i As Integer = 0 To ListBox_MTps.Items.Count - 1
            ListBox_MTps.Items(i) = valeursTriees(i)
        Next

        Dim JoueursTries As Joueurs = TriMTemps(ListBox_MTps)

        For i As Integer = 0 To getNbJoueurs() - 1
            ComboBox_JStats.Items(i) = JoueursTries.getJoueur(i).nom
            ListBox_Nom.Items(i) = JoueursTries.getJoueur(i).nom
            ListBox_Score.Items(i) = JoueursTries.getJoueur(i).score
            If JoueursTries.getJoueur(i).meilleurTemps = getTpsMax() Then
                ListBox_MTps.Items(i) = "N/A"
            Else
                ListBox_MTps.Items(i) = TimerToString(JoueursTries.getJoueur(i).meilleurTemps)
            End If
            ListBox_NbPJ1.Items(i) = JoueursTries.getJoueur(i).nbPartiesJ1
            ListBox_NbPJ2.Items(i) = JoueursTries.getJoueur(i).nbPartiesJ2
            ListBox_CumulTps.Items(i) = TimerToString(JoueursTries.getJoueur(i).cumulTemps)
        Next

        Button_MT.Enabled = False
        Button_TNoms.Enabled = True
        Button_TScore.Enabled = True
    End Sub

    Private Sub Button_TScore_Click(sender As Object, e As EventArgs) Handles Button_TScore.Click
        ListBox_Nom.Sorted = False

        Dim valeursTriees(ListBox_Score.Items.Count - 1) As Integer
        For i As Integer = 0 To ListBox_Score.Items.Count - 1
            valeursTriees(i) = ListBox_Score.Items(i)
        Next
        Array.Sort(valeursTriees)
        For i As Integer = 0 To ListBox_Score.Items.Count - 1
            ListBox_Score.Items(i) = valeursTriees(i)
        Next

        InverserLB(ListBox_Score)
        Dim JoueursTries As Joueurs = TriMScore(ListBox_Score)

        For i As Integer = 0 To getNbJoueurs() - 1
            ComboBox_JStats.Items(i) = JoueursTries.getJoueur(i).nom
            ListBox_Nom.Items(i) = JoueursTries.getJoueur(i).nom
            If JoueursTries.getJoueur(i).meilleurTemps = getTpsMax() Then
                ListBox_MTps.Items(i) = "N/A"
            Else
                ListBox_MTps.Items(i) = TimerToString(JoueursTries.getJoueur(i).meilleurTemps)
            End If
            ListBox_NbPJ1.Items(i) = JoueursTries.getJoueur(i).nbPartiesJ1
            ListBox_NbPJ2.Items(i) = JoueursTries.getJoueur(i).nbPartiesJ2
            ListBox_CumulTps.Items(i) = TimerToString(JoueursTries.getJoueur(i).cumulTemps)
        Next

        Button_TScore.Enabled = False
        Button_TNoms.Enabled = True
        Button_MT.Enabled = True
    End Sub

    Private Sub Button_AffStats_Click(sender As Object, e As EventArgs) Handles Button_AffStats.Click
        If (EstPresent(ComboBox_JStats.Text) = True) Then
            MsgBox(AffStats(retrvJoueur(ComboBox_JStats.Text)),, "Récapitulatif")
        Else
            MsgBox("Veuillez entrer un joueur existant",, "Erreur recherche joueur")
        End If
    End Sub

    Private Function AffStats(j As Joueur)
        Dim s As String = "Joueur sélectionné : " & j.nom & vbCrLf &
                          "Score : " & j.score & vbCrLf

        If j.meilleurTemps = getTpsMax() Then
            s += "Meilleur temps : N/A" & vbCrLf
        Else
            s += "Meilleur temps : " & TimerToString(j.meilleurTemps) & vbCrLf
        End If

        s += "Nombre de parties en tant que joueur 1 : " & j.nbPartiesJ1 & vbCrLf &
             "Nombre de parties en tant que joueur 2 : " & j.nbPartiesJ2 & vbCrLf &
             "Cumul du temps : " & TimerToString(j.cumulTemps)

        Return s
    End Function

    Private Sub ComboBox_JStats_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_JStats.SelectedIndexChanged

        Dim i As Integer = ComboBox_JStats.SelectedIndex
        For Each lb As ListBox In GroupBox_LB.Controls
            lb.SelectedIndex = i
        Next

    End Sub

    Private Sub ComboBox_JStats_KeyPress(sender As Object, e As KeyPressEventArgs) Handles ComboBox_JStats.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            sender.DroppedDown = False
        Else
            sender.DroppedDown = True
        End If
    End Sub

    Private Sub Statistiques_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class