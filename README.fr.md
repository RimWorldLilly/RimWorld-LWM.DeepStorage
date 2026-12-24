# LWM's Deep Storage

**Un mod de stockage multi-piles pour RimWorld 1.7.** Les bâtiments de stockage compatibles peuvent contenir plusieurs piles d'objets par case, avec des règles configurables pour chaque unité de stockage.

## Prérequis

- RimWorld 1.7
- Harmony 3.0 (Steam Workshop ID : 2009463077)
- Identifiant du mod : `LWM.DeepStorage`

HugsLib n'est pas une dépendance nécessaire à l'exécution du jeu. Il est utilisé uniquement pour compiler le code source en configuration Debug.

## Fonctionnalités

- Ajoute des bâtiments de stockage multi-piles : étagères, armoires à médicaments, supports à plateaux-repas, paniers, porte-vêtements, armoires à armes et palettes.
- Permet de traiter les bâtiments de stockage compatibles du jeu et d'autres mods comme du Deep Storage.
- Les paramètres propres à chaque unité peuvent définir son nom, le nombre maximal de piles, la masse totale maximale, la masse maximale par objet, l'affichage du contenu, le type de superposition, la priorité par défaut et le filtre des objets autorisés.
- Les paramètres globaux couvrent le délai de rangement, son multiplicateur, la prise en compte de la taille des piles, les limites de masse, l'intelligence minimale requise pour les animaux ou les robots, ainsi que l'affichage du contenu et l'interface associée.
- Les paramètres par unité sont enregistrés dans les données du mod. Si un filtre enregistré référence un ThingDef absent de la liste des mods actifs, seule cette référence manquante est ignorée ; les autres entrées valides du filtre sont conservées.

## Installation

1. Installez le mod depuis le Steam Workshop ou téléchargez ce dépôt.
2. Placez le dossier du mod dans le dossier `Mods` de RimWorld.
3. Activez Harmony et chargez Deep Storage après celui-ci.

## Compilation

Sous Windows, exécutez `Build.bat` depuis la racine du mod.

- Le SDK .NET 10 ou une version plus récente est requis.
- Le projet référence `Assembly-CSharp.dll` et `UnityStubs.dll` dans le répertoire principal de RimWorld 1.7.
- Harmony 3.0 est recherché dans le chemin Workshop `2009463077/1.7/Assemblies/0Harmony.dll`.
- Le résultat est `Assemblies/LWM.DeepStorage.dll`.
- Les chemins sont calculés à partir de l'emplacement du projet ; aucune lettre de lecteur propre à une machine n'est codée en dur.

GitHub Actions compile le même projet et ajoute l'assembly générée au dépôt après une compilation réussie.

## Traductions en jeu

Les traductions incluses sont l'anglais, le chinois traditionnel, le français, l'allemand et le russe.

## Crédits et licence

- Mod original et code principal : Little White Mouse
- Certaines illustrations de stockage sont utilisées avec l'autorisation de Skullywag
- Illustrations des armoires et casiers à armes : sumghai
- Harmony : Pardeike et le projet Harmony
- Consultez [LICENSE](LICENSE) et les fichiers de licence des ressources pour les informations de droits d'auteur.

## Limites connues

Cette migration adapte la structure du code source et la cible de compilation à RimWorld 1.7 et corrige le chargement des filtres propres aux unités de stockage. Des tests en jeu restent nécessaires.
