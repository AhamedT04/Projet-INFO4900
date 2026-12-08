# Journal d'utilisation de l'IA — Ghita

**Rôle :** Environnements et systèmes (rôle 4).



## Outil utilisé

| Outil | Version | Utilisation |
| --- | --- | --- |
| ChatGPT (OpenAI) | Plusieurs versions utilisées pendant le projet, versions exactes non relevées | Explications techniques, aide avec Unity et Git |

Pendant le projet, j'ai utilisé ChatGPT pour mieux comprendre certaines fonctionnalités de Unity et pour trouver des solutions lorsque je rencontrais des difficultés. J'ai réalisé les manipulations dans Unity et dans le terminal moi-même. Je vérifiais les résultats avant de passer à l'étape suivante, en suivant les consignes de l'équipe.

## 1. Configuration du projet et de GitHub

- **Objectif :** récupérer le projet, le configurer sur mon ordinateur et pouvoir partager mon travail avec l'équipe.
- **Travail réalisé :** j'ai cloné le dépôt GitHub, ouvert le projet dans Unity Hub et configuré mon compte GitHub.
- **IA :** aide à la compréhension des commandes Git et des erreurs d'authentification.
- **Modifié / rejeté :** après un refus de push sur la branche principale, j'ai utilisé une branche personnelle pour respecter les règles de l'équipe.

## 2. Premiers essais pour l'environnement

- **Objectif :** découvrir les outils de création d'environnement dans Unity et essayer différents décors pour le champ de tir.
- **Travail réalisé :** j'ai importé un arrière-plan de forêt, configuré le Skybox et effectué des essais d'affichage dans Unity. J'ai aussi testé l'importation et le positionnement d'un personnage 3D.
- **IA :** explications sur les HDRI, les matériaux, le Skybox et le positionnement des objets. ChatGPT m'a également proposé un script pour tester la rotation de la caméra.
- **Modifié / rejeté :** j'ai finalement retiré ces éléments pour me concentrer sur les consignes de la fiche 007. Ces essais ne font pas partie de ma contribution finale au jeu.

## 3. Création du champ de tir (fiche 007, issue #12, PR #35)

- **Objectif :** construire un champ de tir en version grise, à l'échelle réelle, pour permettre les tests de locomotion et de tir.
- **Travail réalisé :**
  - Création de la scène `Sandbox_Ghita` à partir de `Sandbox_Template`.
  - Création d'un terrain de 40 × 80 mètres.
  - Création et positionnement des trois cibles à 10, 20 et 30 mètres.
  - Mise en place des postes de tir.
  - Création des matériaux du terrain et des cibles.
  - Création du prefab de la cible pour pouvoir le réutiliser dans le projet.
- **IA :** aide à la compréhension des prefabs et des paramètres Transform.
- **Vérification :** j'ai vérifié les dimensions, les positions, les matériaux et les composants des objets directement dans l'Inspector de Unity.
- **Modifié / rejeté :** j'ai conservé un environnement simple avec des formes de base, comme demandé dans la fiche,

## 4. Correction du prefab de la cible (PR #35)

- **Objectif :** corriger les problèmes signalés par le responsable de l'intégration.
- **Travail réalisé :** j'ai modifié le collider du disque de la cible et ajouté un support. J'ai organisé le prefab avec deux objets enfants : `Target_Disc` et `Target_Support`.
- **IA :** explications sur la différence entre Capsule Collider, Mesh Collider et Box Collider, ainsi que sur les paramètres Convex et Is Trigger.
- **Modifié / rejeté :** le Capsule Collider a été remplacé par un Mesh Collider sur le disque. Un Box Collider a été utilisé pour le support.

Les corrections ont été validées par le responsable de l'intégration et la PR #35 a été fusionnée dans `main`.

## 5. Préparation de la tâche de score des cibles (fiche 012, issue #19)

- **Objectif :** comprendre le fonctionnement du système de score des cibles avant de commencer son développement.
- **Travail réalisé :** j'ai consulté les consignes de la tâche, récupéré la dernière version du projet et préparé une branche de travail.
- **IA :** aide à la compréhension du système de score, des zones de la cible et des étapes prévues dans la fiche.
- **Modifié / rejeté :** pour respecter la date du gel des fonctionnalités, le responsable de l'intégration a repris cette tâche. Je n'ai donc pas réalisé l'implémentation finale du système de score.

## 6. Crédits et licences (issue #42)

- **Objectif :** documenter les ressources externes utilisées dans le projet avec leurs auteurs, leurs sources, leurs licences et leur utilisation.
- **Travail réalisé :**
  - Consultation des dossiers du projet pour identifier les ressources externes.
  - Consultation des packages Unity et de leurs versions.
  - Lecture des fichiers `LICENSE.md` et `Third Party Notices.md`.
  - Identification des modèles 3D, des polices, des sons et des textures.
  - Création du fichier `docs/credits.md`.
  - Ajout du lien vers les crédits dans les parties française et anglaise du README.
- **IA :** ChatGPT m'a proposé des commandes PowerShell pour rechercher les ressources et les fichiers de licences`credits.md`.
- **Vérification :** j'ai exécuté les commandes sur mon ordinateur et consulté les fichiers du projet.


## 7. Gestion des branches et partage du travail

- **Objectif :** partager mes modifications sans modifier directement la branche principale.
- **Travail réalisé :** j'ai créé mes branches de travail, préparé mes fichiers, effectué mes commits et poussé mes modifications sur GitHub.
\
- **Modifié / rejeté :** les modifications locales des fichiers de configuration Unity qui ne concernaient pas mes tâches ont été mises de côté avec `git stash`.

## 8. Rédaction du journal IA (issue #46)

- **Objectif :** documenter mon travail et expliquer comment j'ai utilisé l'IA pendant le projet.
- **Travail réalisé :** j'ai consulté les consignes de l'issue et les journaux des autres membres de l'équipe pour comprendre la structure demandée.
- **IA :** ChatGPT m'a aidée à reformuler mes phrases


## Bilan

Ce projet m'a permis de mieux comprendre Unity, notamment la création des environnements, les prefabs, les colliders et les matériaux. J'ai aussi appris à travailler sur un projet Unity en équipe avec GitHub.

L'IA m'a surtout aidée à comprendre les outils, à résoudre les problèmes techniques  J'ai effectué les manipulations dans Unity et Git moi-même et j'ai apporté les corrections demandées par le responsable de l'intégration.
