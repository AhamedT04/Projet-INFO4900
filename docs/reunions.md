# Réunions

Ce fichier consigne les réunions de l'équipe : date, présents, décisions et prochaines actions.

Jusqu'à la mi-novembre, les tâches étaient suivies dans un tableau Google Sheets et les échanges se faisaient sur Teams. Après le départ de Riley, Ahamed a repris la gestion de projet (13 nov.) et le suivi est passé sur GitHub (jalons, issues, tableau) le 17 nov. Les réunions jusqu'au 21 nov. ont été reconstituées le 24 nov. à partir des messages Teams, des souvenirs de l'équipe et des notes du chef de projet. Les suivantes sont consignées le jour même.

Équipe : Ahamed, Ghita, Rayann, Rokiatou, et Riley jusqu'au 12 novembre.

## 2026-10-03 — Première rencontre
Le groupe Teams avait été créé par Ahamed le 29 septembre pour organiser une première rencontre.
Présents : toute l'équipe (Ahamed, Ghita, Rayann, Riley, Rokiatou).
Décisions :
- Riley est nommé chef de projet.
- Projet : simulateur de tir à l'arc pour le Meta Quest 3, avec Unity 6, URP et le XR Interaction Toolkit.
- Répartition des 5 rôles de l'énoncé : Riley, gestion de projet et intégration ; Ahamed, interactions VR ; Rokiatou, locomotion, ergonomie et interface ; Ghita, environnement et systèmes ; Rayann, tests, build et performance.
Suite :
- 5 oct. : Riley demande les noms GitHub de chacun et crée le dépôt.

## 2026-10-09 — Mise en place de Unity et du dépôt
Présents : toute l'équipe.
Fait pendant la rencontre :
- Vérification que tout le monde a la même version de Unity (6000.6.0f1).
- Vérification que le projet s'ouvre correctement chez chacun, avec les réglages de git.

## 2026-10-16 — Rencontre reportée
Pas de rencontre : examens intra.
Entre-temps, Riley a envoyé la première tâche de chacun (fiches 005 à 009) et construit le squelette du projet (structure des dossiers `_Project/`, configuration XR, scènes `Sandbox_Template` et `Main`).

## 2026-10-30 — Premier aperçu
La rencontre prévue le 23 oct. a été reportée au 30 oct., plusieurs membres étant pris par les examens.
Présents : toute l'équipe.
Fait pendant la rencontre :
- Riley présente un premier aperçu de ce qui a été fait. Il est incomplet : tout le monde n'a pas terminé sa tâche.

## 2026-11-13 — Départ de Riley, changement de chef de projet
Riley a annoncé son départ du cours le 12 nov.
Présents : Ahamed, Ghita, Rayann, Rokiatou.
Constat : le projet a pris du retard. Il n'y a pas encore de prototype jouable ni de scène `Main` assemblée, et Riley avait eu peu de temps pour la coordination.
Décisions :
- Ahamed devient chef de projet et intégrateur, en plus des interactions VR, pour reprendre le projet en main. La professeure est d'accord. Les autres rôles ne changent pas.
- Le champ de tir est d'abord fait en version grise (fiche 007), le décor vient ensuite, avec la source et la licence de chaque asset.
- Vérification des tâches : 005 (Rokiatou) et 006 (Ahamed) conformes ; 008 (Rayann) à compléter ; 007 (Ghita) à reprendre sur une nouvelle branche partie de `main` à jour.
Prochaines actions :
- Rayann, avant le 16 nov. : section « Compiler pour le Quest 3 » du README, correction du `.gitignore`, résultat du test de l'APK v0.1 sur le casque.
- Ghita, avant le 18 nov. : fermer la PR #6 sans la fusionner, refaire la tâche 007 sur `feature/range-ghita`.
- Ahamed : relire et fusionner les PR de Rayann et Ghita, assembler `Main.unity`, créer les issues GitHub.

## 2026-11-17 — Rencontre avec la professeure et réorganisation
Présents : Ahamed et la professeure. Ahamed a présenté les questions de toute l'équipe, puis a fait un récapitulatif à l'équipe sur Teams.
Décisions :
- Fonctionnalité avancée : l'arc à deux mains, validé par la professeure. Il faut montrer le lien entre la tension de la corde et la distance de la flèche (demande de la professeure).
- Pas de personnage dans le décor.
- Le dépôt est transféré sur le compte d'Ahamed ; plus de push direct sur `main`, tout passe par une PR.
- Le suivi passe sur GitHub : jalons J1 à J5 datés, une issue par tâche, tableau du projet. La fiche dit comment faire une tâche, l'issue dit qui la fait, pour quand, et où on en est.
- Contrat du score : la classe `ScoreEvents` (la cible annonce les points, le tableau et le GameManager écoutent).
Blocages : pas encore de test sur le casque.
Prochaines actions :
- Ahamed : `ScoreEvents` et fiches 010 à 014, portée de la flèche, `Main.unity` v1.
- Ghita : collider de la cible, PR du champ de tir.
- Rayann : conflit de la PR #5, test de l'APK v0.1 sur le casque.
- Rokiatou : retouches des plateformes de téléportation, PR.

## 2026-11-21 — Séance de travail à distance (2 h)
La réunion prévue a été transformée en séance de travail : chacun avait une tâche importante et obligatoire à faire pendant 2 h, et l'équipe communiquait sur Teams.
Présents : toute l'équipe (Ahamed, Ghita, Rayann, Rokiatou), à distance.
Tâches de la séance :
- Rayann : premier APK de `Main` et test sur le casque (#15, #14).
- Rokiatou : PR #33 sans conflit, prefabs `ScoreBoard` et `HandednessPanel`.
- Ghita : score des cibles (#19).
- Ahamed : relire les PR, poser le tableau de score et le panneau de main dans `Main`, commencer le carquois (#16).
Résultats connus :
- PR #33 (Rokiatou) et PR #37 (tableau et panneau dans `Main`) fusionnées.
- APK de `Main` généré par Ahamed sous Linux ; test sur le casque fait ensuite par Rayann (PR #38, 24 nov.), ce qui ferme le jalon 2.
- Carquois commencé (fusionné le 24 nov., PR #39).
- Score des cibles (#19) : pas encore commencé.

## 2026-11-29 — Décision du chef de projet : fermeture du jalon 3
Ce n'est pas une réunion : décision prise par Ahamed le jour du gel, notée ici pour la traçabilité.
Situation : le jalon 3 se termine le 29 nov. Le score des cibles (#19, Ghita) avait une échéance au jeudi 26 au soir, rappelée le 24 et le 25 ; rien n'a été poussé ni commenté. Le décor (#20, Ghita) n'est pas fait non plus.
Décisions :
- On ne change pas les dates des jalons.
- Ahamed reprend #19 et #20 en PR séparées, chacune déclarée dans la PR et en commentaire de l'issue (date, raison). La professeure a autorisé le chef à reprendre un travail en retard, à condition de le noter.
- #19 : repris le 29 nov., à partir du code de score écrit par Ahamed (cible à 10 zones, blason, son et effet d'impact).
- #20 : repris le 29 nov. : mur pare-flèches, sol d'herbe, arbres hors de la zone de tir, marquages et panneaux du terrain, drapeaux de vent, ciel. Pas de tribunes ni de public tant que les FPS n'ont pas été mesurés au casque.
- #23 (déplacement continu, saut, calibration, Rokiatou) : passe au jalon 4 (3 déc.), avec une ligne d'explication sur l'issue. Rokiatou la garde.
- Journaux IA de Ghita (#46) et de Rayann (#47) : jalon 5, puisqu'ils se tiennent jusqu'à la remise. Build hebdomadaire de Rayann (#24) : jalon 4.
- Ghita garde ses crédits (#42) et son journal IA (#46) ; Rokiatou garde son journal IA (#45, PR #56) ; Rayann garde le build (#24) et son journal IA (#47). Personne n'écrit le journal IA d'un autre.

## 2026-12-03 au 2026-12-05 — Tests au casque et corrections
Pas de réunion en présentiel : suivi sur Teams et séances de test au casque, notés ici.
Fait :
- 3 déc. : test au casque de la version intégrée : tout fonctionne bien.
- 4 déc. : réglages de confort de Rokiatou (#23) appliqués dans `Main` ; rotation fluide au joystick à la place du quart de tour.
- 5 déc. : test complet au casque par Rayann.
Décisions (5 déc.) :
- La marche au joystick revient (#69, #71) : on recule souvent pour reprendre ses flèches. Une vignette de confort assombrit les bords pendant le mouvement.
- Bogue de la main gauche corrigé (#70, PR #72) ; panneau de debug masqué au lancement.
- Nouveau bogue trouvé par Rayann : on pouvait avancer vers la cible et tirer de plus près (#74). Correction « ligne de tir » (PR #75).
- Performance validée au casque : 72 Hz stable (#25).

## 2026-12-06 au 2026-12-07 — Version finale et préparation de la démo
Fait :
- PR #76 (panneau de debug coupé dans le build release) et #77 (lien de la vidéo de démo dans le README) fusionnées.
- Diaporama préparé. Ordre de passage : gestion de projet et interactions (Ahamed), locomotion et interfaces (Rokiatou), environnement (rôle de Ghita, présenté par Ahamed car Ghita ne pouvait pas être présente), tests et build (Rayann).
- Finitions sur la branche `ahamed/spectacle` : public dans les tribunes et ses réactions, fête de fin de manche, panneau « Comment jouer », recommencer en maintenant A ou X, oiseaux, points affichés à l'impact.

## 2026-12-08 — Présentation
Fait :
- Présentation et démonstration devant la classe : elles se sont bien passées.
Prochaines actions :
- Fusionner `ahamed/spectacle` dans `main`, publier l'APK final en release v1.0 (#26), finir le README (#27) et ce journal (#48).

