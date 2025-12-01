# Nombre Caché 🎯

Un jeu simple de devinette de nombre développé en C# Windows Forms. Le but est de deviner un nombre aléatoire entre 1 et 100 en un maximum de 5 essais.

## 📋 Description

**Nombre Caché** est une application Windows Forms qui génère un nombre aléatoire entre 1 et 100. Le joueur doit deviner ce nombre en utilisant les indices fournis :
- "X est trop grand" si le nombre saisi est supérieur au nombre caché
- "X est trop petit" si le nombre saisi est inférieur au nombre caché

Le joueur dispose de **5 essais maximum** pour trouver le bon nombre.

## 🎮 Fonctionnalités

- Génération aléatoire d'un nombre entre 1 et 100
- Validation des entrées (vérification que le nombre est entre 1 et 100)
- Système d'indices (trop grand / trop petit)
- Compteur d'essais
- Limite de 5 essais
- Bouton pour rejouer
- Interface graphique simple et intuitive

## 🛠️ Technologies utilisées

- **C#** (.NET Framework 4.7.2)
- **Windows Forms**
- **Visual Studio**

## 📦 Prérequis

- Windows (7 ou supérieur)
- .NET Framework 4.7.2 ou supérieur
- Visual Studio 2017 ou supérieur (pour compiler le projet)

## 🚀 Installation

1. Clonez ce dépôt :
```bash
git clone https://github.com/votre-username/nombre_cache.git
```

2. Ouvrez le fichier `nombre_cache.sln` dans Visual Studio

3. Compilez le projet (F6 ou Build > Build Solution)

4. Exécutez l'application depuis Visual Studio (F5) ou lancez `nombre_cache.exe` depuis le dossier `bin/Debug/`

## 🎯 Comment jouer

1. Lancez l'application
2. Un nombre aléatoire entre 1 et 100 a été généré
3. Saisissez votre proposition dans le champ de texte
4. Cliquez sur "Valider"
5. Utilisez les indices ("trop grand" ou "trop petit") pour affiner votre prochaine proposition
6. Vous avez 5 essais pour trouver le bon nombre !

## 📁 Structure du projet

```
nombre_cache/
├── nombre_cache/
│   ├── frmNombreCache.cs          # Logique principale du formulaire
│   ├── frmNombreCache.Designer.cs # Design du formulaire
│   ├── Program.cs                  # Point d'entrée de l'application
│   ├── Properties/                 # Propriétés et ressources
│   └── nombre_cache.csproj         # Fichier projet
├── nombre_cache.sln                # Solution Visual Studio
└── README.md                       # Ce fichier
```

## 🔧 Développement

### Compiler le projet

```bash
# Depuis Visual Studio
Build > Build Solution (ou F6)

# Ou depuis la ligne de commande
msbuild nombre_cache.sln /p:Configuration=Release
```

### Exécutable

L'exécutable se trouve dans :
- Debug : `nombre_cache/bin/Debug/nombre_cache.exe`
- Release : `nombre_cache/bin/Release/nombre_cache.exe`

## 📝 Notes

- Le nombre est généré aléatoirement à chaque lancement de l'application
- Le nombre d'essais maximum est fixé à 5 (peut être modifié dans le code)
- La plage de nombres est fixée entre 1 et 100

## 🤝 Contribution

Les contributions sont les bienvenues ! N'hésitez pas à :
- Ouvrir une issue pour signaler un bug
- Proposer des améliorations
- Soumettre une pull request

## 📄 Licence

Ce projet est libre d'utilisation à des fins éducatives.

## 👤 Auteur

Développé dans le cadre d'un projet d'apprentissage du C# et Windows Forms.

---

**Amusez-vous bien ! 🎉**

