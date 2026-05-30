# HiddenFileScanner

Scanner WPF (.NET 8) pour détecter les fichiers cachés (attribut `Hidden` Windows) sur un dossier choisi.

---

## Prérequis

- .NET 8 SDK
- Windows (l'attribut `Hidden` est spécifique à NTFS/Windows)

---

## Lancer le projet

```bash
cd HiddenFileScanner
dotnet run
```

Ou ouvrir `HiddenFileScanner.sln` dans Visual Studio 2022+.

---

## Fonctionnement

### Qu'est-ce qu'un fichier caché sous Windows ?

Un fichier caché sous Windows a l'attribut `FileAttributes.Hidden` positionné. Cela se gère via :
- Clic droit → Propriétés → cocher "Caché"
- Commande : `attrib +h monfichier.txt`
- PowerShell : `(Get-Item monfichier.txt).Attributes += 'Hidden'`

Ce n'est **pas** la même chose qu'un fichier commençant par `.` (convention Unix).

### Scan

Le scan utilise `Directory.EnumerateFiles` avec `RecurseSubdirectories = true` et `IgnoreInaccessible = true` pour ne pas crasher sur les dossiers système protégés. Chaque fichier est testé avec :

```csharp
(info.Attributes & FileAttributes.Hidden) != 0
```

Le scan tourne dans un `Task.Run` pour ne pas bloquer l'UI.

---

## Interface

| Élément | Rôle |
|---|---|
| Bouton **Parcourir** | Ouvre un `FolderBrowserDialog` pour choisir le dossier racine |
| Bouton **Scanner** | Lance le scan récursif |
| Champ **Filtrer par extension** | Filtre en temps réel (ex: `.jpg .mp4 .png`) |
| Liste des résultats | Affiche nom, extension, taille, attributs, chemin complet |
| Barre de statut | Nombre de fichiers trouvés / filtrés |

### Filtrer par extension

Taper les extensions séparées par des espaces dans le champ filtre :

```
.jpg .png .mp4
```

Le point est optionnel — `jpg` et `.jpg` sont équivalents.

---

## Colonnes affichées

| Colonne | Description |
|---|---|
| Nom | Nom du fichier avec extension |
| Extension | Extension en minuscules |
| Taille | Taille formatée (B / KB / MB / GB) |
| Attributs | Caché, LectureSeule, Archive |
| Chemin complet | Chemin absolu sur le disque |

---

## Structure du projet

```
HiddenFileScanner/
├── HiddenFileScanner.sln
└── HiddenFileScanner/
    ├── HiddenFileScanner.csproj
    ├── App.xaml
    ├── App.xaml.cs
    ├── MainWindow.xaml       # UI WPF
    └── MainWindow.xaml.cs    # Logique : scan, filtre, modèle
```
