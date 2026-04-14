#  Simulation Interactive & Collecte de Données (Unity 6.4)

##  À propos du projet
[cite_start]Ce projet est le premier TP réalisé dans le cadre de ma formation en **Ingénierie des Systèmes d'Information et Big Data (ISIBD)**[cite: 3]. [cite_start]L'objectif est de transformer une simple simulation 3D sur Unity en une véritable source de données exploitable.

[cite_start]Plutôt que de simplement créer un jeu, nous avons mis en place un système capable d'observer, d'enregistrer et d'exporter le comportement d'un utilisateur dans un environnement virtuel.

## Fonctionnalités
Le projet se découpe en quatre grandes mécaniques :

1.  [cite_start]**Exploration 3D** : Un environnement avec un sol, des obstacles et un joueur capable de se déplacer librement[cite: 21, 22, 24].
2.  **Interaction visuelle** : L'utilisateur peut cliquer sur des objets. [cite_start]À chaque clic, l'objet change de couleur pour confirmer l'interaction[cite: 30, 31, 32].
3.  [cite_start]**Collecte de données (Le cœur du projet)** : Pendant que l'utilisateur joue, un script "DataLogger" travaille en arrière-plan pour enregistrer[cite: 35]:
    * [cite_start]Le nombre total de clics effectués[cite: 36].
    * [cite_start]Le temps exact passé dans la simulation[cite: 37].
    * [cite_start]La position précise (X, Y, Z) du joueur toutes les quelques secondes[cite: 38].
    * [cite_start]Le nom des objets avec lesquels l'utilisateur a interagi[cite: 39].
4.  [cite_start]**Exportation Big Data** : Toutes ces informations sont automatiquement sauvegardées dans un fichier **CSV** ou **JSON** à la fermeture de l'application, permettant une analyse statistique ultérieure[cite: 40].

## Installation et Utilisation
1.  [cite_start]Ouvrir le projet avec **Unity 6.4**[cite: 12].
2.  Lancer la scène principale.
3.  [cite_start]Déplacer le personnage avec le clavier et interagir avec les objets via le clic gauche de la souris[cite: 26, 30].
4.  Quitter le mode "Play" pour générer le fichier de données.

##  Où trouver les données générées ?
Le fichier de log est sauvegardé par défaut dans le dossier `persistentDataPath` de Unity. 
Sur Windows, vous pouvez le retrouver rapidement en tapant `%userprofile%\AppData\LocalLow` dans votre barre de recherche de fichiers.

