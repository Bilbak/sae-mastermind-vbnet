# Mastermind à deux joueurs (VB.NET / WinForms)

> Projet universitaire : **SAÉ S2.01**, BUT Informatique, IUT Paris Rives de Seine (Université Paris Cité), mai 2023

Une application de bureau Windows qui reprend le principe du Mastermind pour deux joueurs. Le joueur 1 choisit une combinaison secrète de 5 symboles et le joueur 2 doit la deviner, avec un temps et un nombre de coups limités. Les rôles s'inversent à chaque manche, et les statistiques des joueurs sont enregistrées entre deux sessions.

![VB.NET](https://img.shields.io/badge/VB.NET-.NET%20Framework%204.7.2-512BD4?logo=dotnet)
![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4)

## Fonctionnalités

- **Jeu** : retour en couleur à chaque essai (vert : bien placé ; bleu : présent mais mal placé ; noir : absent), historique coloré des essais, compte à rebours et compteur de coups
- **Saisie masquée** : le code du joueur 1 s'affiche comme un mot de passe, et un bouton « œil » permet de le voir en restant appuyé
- **Statistiques** : score, meilleur temps, nombre de parties en J1 et en J2, temps cumulé, avec tri par nom, score ou meilleur temps et recherche d'un joueur
- **Paramètres** : symboles jouables, couleurs du retour, temps limite (de 30 s à 5 min), nombre de coups maximum, musique et bruitages, choix du fichier de sauvegarde
- **Sauvegarde** : chargement et enregistrement des joueurs dans un fichier texte

## Architecture

```
Accueil ⇄ Paramètres
   ⇅
Statistiques
   ↓
ChoixPattern → DevinerPattern → (retour à l'accueil)
```

| Fichier | Rôle |
|---|---|
| `Module1.vb` | Logique métier : structure `Joueur`, classe `Joueurs`, chargement et sauvegarde, paramètres, tris, conversions de temps, sons |
| `Form1.vb` | Accueil (sélection ou création des joueurs) |
| `ChoixPattern.vb` | Saisie de la combinaison secrète |
| `DevinerPattern.vb` | Partie : vérification des essais, minuteur, fin de manche |
| `Statistiques.vb` | Tableau des scores |
| `Paramètres.vb` | Réglages du jeu |

Le rapport complet, avec des captures d'écran, est dans [`docs/Rapport-IHM.pdf`](docs/Rapport-IHM.pdf).

## Lancer le projet

1. Ouvrir `SAE_IHM.sln` dans **Visual Studio** (sous Windows)
2. Copier `SAE_IHM/Joueurs.exemple.txt` dans le dossier de sortie (`bin/Debug/`) sous le nom `Joueurs.txt`
3. Lancer le projet (F5)

> Les fichiers audio (musique de fond et bruitages) ne sont pas fournis pour des raisons de droits d'auteur. Pour les activer, placez `BJ_Lofi.wav`, `Stage win.wav` et `Game over.wav` à côté de l'exécutable.

## Équipe

- Bilal BAKRIM
- Madavan BALASSOUPRAMANIEN
- Youssouf-Ahmed MOGNE
- Pierre CHEVILY
