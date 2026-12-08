Imports System.IO
Imports System.Media
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Module Module1
    Public Structure Joueur
        Dim nom As String
        Dim score As Integer
        Dim meilleurTemps As Double
        Dim nbPartiesJ1 As Integer
        Dim nbPartiesJ2 As Integer
        Dim cumulTemps As Double
        Sub New(n As String)
            nom = n
            score = 0
            meilleurTemps = tpsMax
            nbPartiesJ1 = 0
            nbPartiesJ2 = 0
            cumulTemps = 0
        End Sub

        Sub New(n As String, s As Integer, mt As Double, nbPJ1 As Integer, nbPJ2 As Integer, ct As Double)
            nom = n
            score = s
            meilleurTemps = mt
            nbPartiesJ1 = nbPJ1
            nbPartiesJ2 = nbPJ2
            cumulTemps = ct
        End Sub

    End Structure

    Public Class Joueurs
        Private tJoueurs() As Joueur
        Private nbJ As Integer
        Private taille As Integer
        Private pas As Integer

        Sub New(t As Integer)
            ReDim tJoueurs(t - 1)
            nbJ = 0
            taille = t
            pas = 3
        End Sub

        Public Sub Redimensionner()
            If nbJ = taille Then
                ReDim Preserve tJoueurs(taille + pas)
                taille += pas
            End If
        End Sub
        Public Sub ajtJoueur(nom As String)
            tJoueurs(nbJ) = New Joueur(nom)
            nbJ += 1
            Redimensionner()
        End Sub

        Public Sub ajtJoueur(j As Joueur)
            tJoueurs(nbJ) = j
            nbJ += 1
            Redimensionner()
        End Sub

        Public Function getJoueur(i As Integer)
            Return tJoueurs(i)
        End Function
        Public Function getNbJoueurs()
            Return nbJ
        End Function

        Public Sub setMT(i As Integer, mt As Double)
            tJoueurs(i).meilleurTemps = mt
        End Sub

        Public Function present(nom As String)
            For i As Integer = 0 To nbJ - 1
                If (nom = tJoueurs(i).nom) Then Return True
            Next
            Return False
        End Function

        Public Function retrvJoueur(nom As String)
            For i As Integer = 0 To nbJ - 1
                If (nom = tJoueurs(i).nom) Then Return tJoueurs(i)
            Next
        End Function

        Public Function retrvJoueur(MT As Double, JoueursTraites() As String)
            For i As Integer = 0 To nbJ - 1
                If (MT = tJoueurs(i).meilleurTemps AndAlso JoueursTraites.Contains(tJoueurs(i).nom) = False) Then
                    Return tJoueurs(i)
                End If
            Next
        End Function

        Public Function retrvJoueur(Score As Integer, JoueursTraites() As String)
            For i As Integer = 0 To nbJ - 1
                If (Score = tJoueurs(i).score AndAlso JoueursTraites.Contains(tJoueurs(i).nom) = False) Then
                    Return tJoueurs(i)
                End If
            Next
        End Function

        Public Sub majStatsJ1(n As String, gagne As Boolean)

            For i As Integer = 0 To nbJ - 1
                If tJoueurs(i).nom = n Then

                    If gagne = True Then
                        tJoueurs(i).score += 1
                    End If

                    tJoueurs(i).nbPartiesJ1 += 1
                    Exit For
                End If
            Next
        End Sub

        Public Sub majStatsJ2(n As String, gagne As Boolean, tps As Double)

            For i As Integer = 0 To nbJ - 1

                If tJoueurs(i).nom = n Then

                    If gagne = True Then
                        tJoueurs(i).score += 1
                        If tps < tJoueurs(i).meilleurTemps Then
                            tJoueurs(i).meilleurTemps = tps
                        End If
                    End If

                    tJoueurs(i).cumulTemps += tps
                    tJoueurs(i).nbPartiesJ2 += 1

                    Exit For
                End If
            Next
        End Sub

        Public Function TriNom(lbTriee As ListBox)
            Dim tabJTriee = New Joueurs(nbJ - 1)
            For i As Integer = 0 To nbJ - 1
                tabJTriee.ajtJoueur(retrvJoueur(lbTriee.Items(i)))
            Next
            Return tabJTriee
        End Function

        Public Function TriMTemps(lbTriee As ListBox)
            Dim tabJTriee = New Joueurs(nbJ - 1)
            Dim JoueursTraites(nbJ) As String
            For i As Integer = 0 To nbJ - 1
                tabJTriee.ajtJoueur(retrvJoueur(lbTriee.Items(i), JoueursTraites))
                JoueursTraites(i) = tabJTriee.getJoueur(i).nom
            Next
            Return tabJTriee
        End Function

        Public Function TriMScore(lbTriee As ListBox)
            Dim tabJTriee = New Joueurs(taille - 1)
            Dim JoueursTraites(nbJ) As String
            For i As Integer = 0 To nbJ - 1
                tabJTriee.ajtJoueur(retrvJoueur(lbTriee.Items(i), JoueursTraites))
                JoueursTraites(i) = tabJTriee.getJoueur(i).nom
            Next
            Return tabJTriee
        End Function

    End Class


    Private tabJoueurs As Joueurs = New Joueurs(1)
    Private caractJouables() As String = {"#", "$", "£", "%", "@"}
    Private nbCoupsMax As Integer = 15
    Private nbCoupsRestants As Integer = 15
    Private tpsMax As Double = 90000
    Private tpsRestant As Double = 90000

    Private couleurPBP As Color = Color.LimeGreen
    Private nomsCouleursPBP() As String = {"Vert", "Jaune", "Rose"}
    Private couleursPBP() As Color = {Color.LimeGreen, Color.Gold, Color.FromArgb(255, 192, 255)}

    Private couleurP As Color = Color.CornflowerBlue
    Private nomsCouleursP() As String = {"Bleu", "Violet", "Orange"}
    Private couleursP() As Color = {Color.CornflowerBlue, Color.MediumPurple, Color.DarkOrange}

    Public Function getCaractJouables()
        Return caractJouables
    End Function

    Public Sub setCaractJouables(tab() As String)
        caractJouables = tab
    End Sub

    Public Function getCpsMax()
        Return nbCoupsMax
    End Function

    Public Sub setCpsMax(nb As Integer)
        nbCoupsMax = nb
    End Sub

    Public Function getCpsRestants()
        Return nbCoupsRestants
    End Function

    Public Sub setCpsRestants(nb As Integer)
        nbCoupsRestants = nb
    End Sub

    Public Function getTpsMax()
        Return tpsMax
    End Function

    Public Sub setTpsMax(tps As Double)
        tpsMax = tps
    End Sub

    Public Function getTpsRestant()
        Return tpsRestant
    End Function

    Public Sub setTpsRestant(tps As Double)
        tpsRestant = tps
    End Sub

    Public Function getCouleurPBP()
        Return couleurPBP
    End Function

    Public Function getNomsCouleursPBP()
        Return nomsCouleursPBP
    End Function

    Public Function getCouleursPBP()
        Return couleursPBP
    End Function

    Public Function getCouleurP()
        Return couleurP
    End Function

    Public Function getNomsCouleursP()
        Return nomsCouleursP
    End Function

    Public Function getCouleursP()
        Return couleursP
    End Function

    Public Sub setCouleurPBP(c As Color)
        couleurPBP = c
    End Sub

    Public Sub setCouleurP(c As Color)
        couleurP = c
    End Sub



    Public Sub AjtJ(nom As String)
        tabJoueurs.ajtJoueur(nom)
    End Sub

    Public Sub AjtJ(j As Joueur)
        tabJoueurs.ajtJoueur(j)
    End Sub

    Public Function EstPresent(nom As String)
        Return tabJoueurs.present(nom)
    End Function

    Public Function CaractereJouable(c As String)
        Return caractJouables.Contains(c)
    End Function

    Public Function getNbJoueurs()
        Return tabJoueurs.getNbJoueurs()
    End Function

    Public Function getJoueur(i As Integer)
        Return tabJoueurs.getJoueur(i)
    End Function

    Public Sub modifMT(i As Integer, mt As Double)
        tabJoueurs.setMT(i, mt)
    End Sub

    Public Function retrvJoueur(nom As String)
        Return tabJoueurs.retrvJoueur(nom)
    End Function

    Public Sub majStatsJ1(n As String, gagne As Boolean)
        tabJoueurs.majStatsJ1(n, gagne)
    End Sub

    Public Sub majStatsJ2(n As String, gagne As Boolean, tps As Double)
        tabJoueurs.majStatsJ2(n, gagne, tps)
    End Sub

    Public Function TimerToString(tps As Double)
        Dim min As Double = 0

        While tps >= 60000
            min += 1
            tps -= 60000
        End While

        Dim sec As Double = System.Math.Round(tps / 1000)
        If sec < 0 Then
            sec = 0
        End If

        Dim t As String
        If sec < 10 Then
            t = min & ":" & 0 & sec
        Else
            t = min & ":" & sec
        End If

        Return t

    End Function

    Public Function toTimer(tps As String)
        Dim S() As String = tps.Split(":")
        Dim t As Double = S(0) * 60000 + S(1) * 1000
        Return t
    End Function

    Public Sub toTimer(lb As ListBox)
        For i As Integer = 0 To getNbJoueurs() - 1
            If lb.Items(i) = "N/A" Then
                lb.Items(i) = TimerToString(tpsMax)
            End If
            lb.Items(i) = toTimer(lb.Items(i))
        Next
    End Sub

    Public Function TriNom(lb As ListBox)
        Return tabJoueurs.TriNom(lb)
    End Function

    Public Function TriMTemps(lb As ListBox)
        Return tabJoueurs.TriMTemps(lb)
    End Function

    Public Function TriMScore(lb As ListBox)
        Return tabJoueurs.TriMScore(lb)
    End Function

    Public Sub InverserLB(lb As ListBox)
        Dim i As Integer = 0
        Dim j As Integer = getNbJoueurs() - 1
        While i < j
            Dim tmp = lb.Items(j)
            lb.Items(j) = lb.Items(i)
            lb.Items(i) = tmp
            i += 1
            j -= 1
        End While
    End Sub

    Public Function TabEgaux(tab1() As String, tab2() As String)
        For i As Integer = 0 To tab1.Length - 1
            If (tab1(i) <> tab2(i)) Then
                Return False
            End If
        Next
        Return True
    End Function

    Public Function JoueurToString(j As Joueur)
        Dim s As String = j.nom & " " &
                          j.score & " " &
                          j.meilleurTemps & " " &
                          j.nbPartiesJ1 & " " &
                          j.nbPartiesJ2 & " " &
                          j.cumulTemps
        Return s
    End Function

    Private nomFichierJoueurs As String = "Joueurs.txt"

    Public Sub setFichierJoueurs(nvFichier As String)
        nomFichierJoueurs = nvFichier
    End Sub
    Public Sub ChargementDonnées()
        Dim fichierR As New StreamReader(nomFichierJoueurs)
        Do While fichierR.Peek() >= 0
            Dim ligne = fichierR.ReadLine()
            Dim S = ligne.Split
            If EstPresent(S(0)) = False Then
                AjtJ(New Joueur(S(0), S(1), S(2), S(3), S(4), S(5)))
            End If
        Loop
        fichierR.Close()
    End Sub

    Public Sub EnregistrementDonnées()
        Dim fichierW As New StreamWriter(nomFichierJoueurs)
        For i As Integer = 0 To getNbJoueurs() - 1
            fichierW.WriteLine(JoueurToString(getJoueur(i)))
        Next
        fichierW.Close()
    End Sub

    Private musiquePrincipale As String = "BJ_Lofi.wav"
    Private bruitageWin As String = "Stage win.wav"
    Private bruitageLose As String = "Game over.wav"
    Private Musique As Boolean = True

    Public Function getSiMusique()
        Return Musique
    End Function

    Public Function getMusiquePrincipale()
        Return musiquePrincipale
    End Function

    Public Function getBruitageWin()
        Return bruitageWin
    End Function

    Public Function getBruitageLose()
        Return bruitageLose
    End Function

    Public Sub inverserSiMusique()
        Musique = Not Musique
    End Sub
    Public Sub jouerMusique(musique As String, enBoucle As Boolean)
        If Not IO.File.Exists(musique) Then Exit Sub ' Fichier audio optionnel
        If enBoucle = True Then
            My.Computer.Audio.Play(musique, AudioPlayMode.BackgroundLoop)
        Else
            My.Computer.Audio.Play(musique)
        End If
    End Sub

    Public Sub arreterMusique()
        My.Computer.Audio.Stop()
    End Sub
    Sub main()
        jouerMusique(musiquePrincipale, True)
        ChargementDonnées()
        Application.EnableVisualStyles()
        Application.Run(Accueil)
        arreterMusique()
        EnregistrementDonnées()
    End Sub

End Module
