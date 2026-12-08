# Journal de conception et d'utilisation de l'IA — Interactions VR (rôle 2, Ahamed)

Ce journal répond à l'exigence de traçabilité du projet (usage de l'IA, décisions, tests, problèmes et solutions).

## 2026-10-13 — Base d'interaction XR

- **Objectif :** scène de test avec rig XR, simulateur et objet saisissable.
- **Réalisé :** scène `Assets/Interactions/Scenes/Test_Interactions.unity` avec XR Origin (Starter Assets XRI 3.6.1), XR Device Simulator, sol et cube avec `XRGrabInteractable` + `Rigidbody`.
- **Problèmes / solutions :**
  - Le prefab `Cube` des Starter Assets utilise `XRSimpleInteractable` (non saisissable) → remplacé par un cube avec `XRGrabInteractable`.
  - Project Validation : Run In Background, Interaction Layer 31 « Teleport » et TMP Essentials corrigés.
- **IA :** Claude (Anthropic, modèle claude-opus-5-5) — guidage pas à pas pour la configuration de l'éditeur.

## 2026-10-13 — Prototype de l'arc (v1)

- **Objectif :** saisir l'arc d'une main, tirer la corde de l'autre, décocher une flèche (gravité + résistance de l'air fixe), retour haptique progressif.
- **Fichiers :** `Assets/Interactions/Scripts/BowString.cs`, `ArrowLauncher.cs`, `Arrow.cs`, `Editor/BowSetupTool.cs`.
- **Décisions de conception :**
  - Tension = projection scalaire de la main sur l'axe repos → tension max, bornée à [0, 1].
  - Vitesse de la flèche = direction × vitesse max × tension.
  - Résistance de l'air fixe = `Rigidbody.linearDamping`; gravité Unity standard.
  - Détection de collision continue pendant le vol pour éviter qu'une flèche rapide traverse une cible.
  - Le collider de la corde est exclu de la liste de colliders de l'arc (sinon l'arc capte la saisie de la corde).
  - v1 : la flèche est créée au relâchement; l'encochage depuis le carquois viendra dans une version suivante.
- **IA :** code initial généré par Claude (claude-opus-5-5) à partir des exigences du README.
- **Tests (éditeur, XR Device Simulator) :**
  - Saisie de l'arc à une main : OK.
  - Tension de la corde à deux mains au simulateur : trop difficile à manipuler au clavier → ajout de `BowKeyboardTester` (maintenir F = tendre, relâcher = tirer), outil de test à retirer de la version finale.
  - Problème : la flèche restait immobile au tir. Cause : elle se plantait dès sa création dans un collider proche (cube de test sur la ligne de tir, CharacterController du joueur). Solution : `ArrowLauncher` ignore les collisions flèche/arc et flèche/joueur; `Arrow` journalise l'objet touché pour faciliter le débogage.
  - Après correction : la flèche part, suit une trajectoire et atteint le cube. OK.
  - À tester sur Meta Quest 3 : geste réel à deux mains, intensité des vibrations.

## 2026-10-16 — Tâche 006 : mise en ordre du prototype de l'arc

- **Objectif :** intégrer le prototype à l'organisation du projet (tâche 009 de Riley) sans changer son fonctionnement.
- **Récupération de `main` :** `git pull -X theirs origin main`. Seuls des fichiers des Samples XRI (importés des deux côtés) différaient; la version de `main` a été conservée. Aucun conflit sur les fichiers de l'arc.
- **Déplacements (faits dans Unity pour conserver les références) :**
  - `Assets/Interactions/{Materials,Prefabs,Scripts}` → `Assets/_Project/Interactions/`;
  - `Test_Interactions.unity` → `Assets/Scenes/Sandbox/Sandbox_Ahamed.unity`;
  - ancien dossier `Assets/Interactions/` et `.gitkeep` supprimés; journal déplacé de `Docs/` vers `docs/`.
  - `BowSetupTool.cs` : chemin racine mis à jour vers `Assets/_Project/Interactions`.
- **Nouveau prefab `Bow`** (`Assets/_Project/Interactions/Prefabs/Bow.prefab`) : poignée, branches, corde (`BowString`, `LineRenderer`), `XRGrabInteractable` (saisie par la poignée seulement), `ArrowLauncher` relié au prefab `Arrow`.
- **Outil de test séparé :** `BowKeyboardTester` retiré de l'arc et placé sur un objet `BowTester` de la sandbox, qui pointe vers `StringHandle`. L'outil n'est donc pas inclus dans le prefab ni dans `Main.unity`.
- **Problème rencontré :** `git rm` du `.gitkeep` a supprimé le dossier `_Project/Interactions` devenu vide, en laissant son `.meta` orphelin. Le dossier a été recréé avant d'ouvrir Unity pour conserver son GUID.
- **Tests (éditeur, simulateur) :** saisie de l'arc OK; tir avec F OK; la flèche suit une trajectoire et se plante dans le cube (Console : `[Arrow] Plantée dans « Cube »`); aucune référence manquante.
- **IA :** Claude (claude-opus-5-5) — guidage pour la fusion git, le déplacement des fichiers et la création du prefab.

## 2026-10-26 — Alignement sur le simulateur choisi par l'équipe

- **Constat :** ma sandbox utilisait l'ancien sample « XR Device Simulator » (ajouté à la main dans la scène), alors que la tâche 009 utilise le « XR Interaction Simulator », ajouté automatiquement en mode Play. Ce sample représentait 103 des 136 fichiers de la PR #2, et les deux simulateurs pouvaient se lancer en même temps dans ma sandbox.
- **Modification :** objet XR Device Simulator retiré de `Sandbox_Ahamed`, dossier du sample supprimé. Il n'était référencé nulle part ailleurs.
- **Vérification :** la touche F de `BowKeyboardTester` n'est pas utilisée par le XR Interaction Simulator (vérifié dans ses fichiers d'actions).
- **Tests (éditeur) :** le XR Interaction Simulator apparaît automatiquement en mode Play; saisie de l'arc OK; tir avec F OK, la flèche part et se plante. Les contrôles du simulateur sont un peu différents de l'ancien.


## 2026-11-11 — Test d'intégration avec l'ArrowPool (Rayann) et la téléportation (Rokiatou)

- **Contexte :** la PR #4 (Rayann) a ajouté l'`ArrowPool` et le `DebugOverlay` dans `_Project/Systems/`. Riley a branché l'arc dessus en modifiant `ArrowLauncher.cs` (nouvelle méthode `SpawnArrow()` : la flèche est prise dans le pool s'il y en a un dans la scène, sinon elle est instanciée comme avant) et `Arrow.cs` (une flèche du pool n'est plus détruite après `lifetime`, c'est le pool qui la récupère).
- **Test dans `Sandbox_Ny`** (rig XR, arc, ArrowPool, DebugOverlay, TeleportPad) avec le XR Interaction Simulator : tir avec F OK, la flèche part du pool et se plante; DebugOverlay affiché avec F1; téléportation sur le pad (joystick avant, touche I) puis tir OK. Aucune erreur dans la Console.
- **Test dans `Sandbox_Ahamed`** (sans ArrowPool) : l'arc instancie toujours ses flèches comme avant, tir OK.
- **Correction :** *Throw On Detach* désactivé sur le `XRGrabInteractable` du prefab `Bow`. Le Rigidbody de l'arc est cinématique, Unity ne pouvait pas le « lancer » au relâchement et affichait l'avertissement « Cannot throw a kinematic Rigidbody… ». Un arc n'a pas besoin d'être lancé.

## 2026-11-17 — Portée de la flèche et relation tension -> distance (issue #10)

- **Problème signalé :** à pleine tension, la flèche retombait avant 20 m alors que la cible la plus loin est à 30 m. La professeure a aussi demandé de rendre visible que plus on tend la corde, plus la flèche va loin.
- **Démarche :** avant de toucher aux valeurs, vérifier si c'est un bug ou un réglage. Calcul de la trajectoire (vitesse = vitesse max × tension, gravité, amortissement 0,1), puis mesures dans `Sandbox_Ahamed` pour comparer.
- **Outils de mesure ajoutés :**
  - `Arrow` affiche à l'impact la distance horizontale depuis le point de tir, la vitesse et la hauteur de départ;
  - `ArrowLauncher` affiche la tension (%) et la vitesse au tir;
  - `BowKeyboardTester` a un réglage `Max Test Pull` pour limiter la tension atteinte avec F.
- **Problème trouvé dans la sandbox :** le sol était un Plane à l'échelle 1 (10 m × 10 m). Au-delà de 5 m, la flèche tombait dans le vide sans rien toucher. Sol agrandi à l'échelle 10 (100 m × 100 m).
- **Mesures avec 40 m/s** (réglage d'origine), tir à l'horizontale :

  | Tension | Vitesse | Distance mesurée | Distance calculée |
  | --- | --- | --- | --- |
  | 23 % | 9,2 m/s | 7,7 m | 7,7 m |
  | 37 % | 14,7 m/s | 12,2 m | 12,4 m |
  | 47 % | 18,8 m/s | 15,6 m | 15,8 m |
  | 54 % | 21,5 m/s | 17,8 m | 18,1 m |
  | 100 % | 40 m/s | 17,9 m (départ à 1,06 m) | 18,0 m |

  Les séries à 23-54 % ont été tirées depuis environ 3,6 m de haut, la dernière depuis 1,06 m.
- **Conclusion :** pas de bug. La physique donne ce que le calcul prévoit, à moins de 1 m près. La flèche retombait vite parce que 40 m/s est lent pour un arc (un arc classique tire autour de 55 à 65 m/s).
- **Décision :** `maxSpeed` passé de 40 à 60 m/s dans le prefab `Bow`. L'amortissement (0,1) ne change pas.
- **Mesures avec 60 m/s**, tir à l'horizontale depuis 1,10 m :

  | Tension | Vitesse | Distance mesurée | Distance calculée |
  | --- | --- | --- | --- |
  | 23 % | 14,0 m/s | 6,4 m | 6,6 m |
  | 42 % | 25,0 m/s | 11,4 m | 11,7 m |
  | 57 % | 34,4 m/s | 15,7 m | 16,1 m |
  | 80 % | 47,8 m/s | 21,8 m | 22,4 m |
  | 100 % | 60 m/s | 27,3 m | 28,1 m |

- **Ce que montre le tableau :** la distance augmente avec la tension, ce qui répond à la remarque de la professeure. Tiré à l'horizontale, la flèche touche le sol vers 27 m; pour atteindre la cible à 30 m, il faut viser un peu au-dessus (environ 2 à 3 degrés), comme avec un vrai arc. D'après le calcul, un tir à 3 degrés à pleine tension va à environ 50 m.
- **Reste à faire :** confirmer sur le Quest 3 que le tir à 30 m se fait naturellement; afficher la tension pendant le tir (DebugOverlay de Rayann ou couleur de la corde).
- **IA :** Claude (claude-opus-5-5) — calcul de trajectoire, ajout des logs de mesure, rédaction de cette entrée. Les mesures ont été faites dans Unity par Ahamed.

## 2026-11-22 — Carquois et encochage (tâche 010, issue #16)

- **Objectif :** troisième interaction significative. Le joueur prend une flèche dans un carquois, l'encoche sur la corde, puis tire. Sans flèche encochée, la corde se tend mais rien ne part.
- **Choix de conception :** la fiche 010 prévoyait une flèche saisissable (XR Grab Interactable) et un socket sur la corde. J'ai choisi plus simple, avec le même résultat pour le joueur :
  - le carquois est un `XRSimpleInteractable` ; quand la main le saisit (grip), une flèche est prise dans l'`ArrowPool` et placée dans la main ;
  - si la main arrive à moins de 12 cm de la corde avec le grip toujours appuyé, la flèche s'encoche et la sélection de la main passe du carquois à la corde (`XRInteractionManager.SelectExit` puis `SelectEnter`) : le joueur tend directement la corde sans relâcher le bouton ;
  - au relâchement, `ArrowLauncher` tire la flèche encochée ; si le grip est lâché avant d'encocher, la flèche retourne au pool.
  - Avantage : pas de réglages de socket ni d'interaction layers à maintenir, et la flèche ne peut pas être « attrapée » par erreur par l'autre main.
- **Fichiers :**
  - `Quiver.cs` (nouveau) et prefab `Quiver` (cylindre, 10 cm × 40 cm) ;
  - `BowString` : flèche encochée (`Nock`, `TakeNockedArrow`), qui suit la corde quand on la tend ;
  - `ArrowLauncher` : tire la flèche encochée ; réglages `Require Nocked Arrow` (coché = jeu normal) et `Log Shots` (logs de mesure, à décocher dans `Main`) ; ignore les collisions avec le carquois au départ ;
  - `Arrow` : quand elle est tenue, ses colliders sont coupés et le pool ne peut pas la reprendre ; implémente `IPoolable` pour repartir propre à chaque sortie du pool ;
  - `BowKeyboardTester` : encoche automatiquement une flèche quand on appuie sur F (case `Auto Nock`).
- **Lien avec l'interface :** le carquois se place du côté de la main dominante choisie dans le panneau de Rokiatou (`HandPreference`, contrat validé le 17 nov.).
- **Tests (éditeur, XR Interaction Simulator, `Sandbox_Ahamed`) :**
  - touche F : la flèche apparaît sur la corde, recule avec elle, puis part. OK ;
  - geste complet : grip à côté du carquois -> une flèche apparaît dans la main ; la main sur la corde -> la flèche s'encoche ; recul -> la corde se tend ; relâchement -> la flèche part. OK ;
  - premier essai : le cylindre du carquois était à l'échelle 1 (1 m × 2 m) et la flèche s'y est plantée au départ. Corrigé : échelle réduite, et `ArrowLauncher` ignore les colliders du carquois.
  - Aucune erreur rouge, sauf `DllNotFoundException: UnityOpenXR` (éditeur sous Linux, connue).
- **Flèches visibles (ajout du 23 nov.) :** le carquois contient 6 flèches (une volée), dessinées dedans, pointe en bas, l'empennage dépasse de 30 cm. Une flèche disparaît quand on la prend et revient si le grip est lâché avant d'encocher. Vide, le carquois refuse de donner une flèche et se remplit seul après 3 s (`Auto Refill Delay`) ; quand le GameManager (011) existera, il appellera `Refill()` en début de manche. Ces flèches visibles sont de simples copies des maillages de la flèche (sans physique ni script), donc elles ne coûtent presque rien. Un Box Collider entoure aussi les empennages : on peut saisir une flèche par le haut, comme en vrai.
- **Intégration dans `Main` :** un carquois sur chacun des 3 postes (enfant de `Station_N`, position 0,3 / 0,9 / 0, à hauteur de hanche) ; `Log Shots` décoché sur l'arc de `Main`.
- **Reste à faire :** test du geste sur le Quest 3 (sensation de l'encochage, distance de 12 cm à ajuster si besoin).
- **IA :** Claude (claude-opus-5-5) — conception du déroulé, code des scripts, rédaction de cette entrée. Tests dans Unity faits par Ahamed.

## 2026-11-24 — Déroulement d'une partie : GameManager (tâche 011, issue #17, PR #50)

- **Objectif :** donner un début et une fin au jeu : une manche de 6 flèches (une volée, 60 points au maximum), un total qui revient à 0, et un bouton « Rejouer ».
- **Fonctionnement :** trois états, Accueil -> Partie -> FinDeManche. Le premier tir lance la manche ; au 6e tir, l'arc et les carquois se bloquent, puis la fin de manche arrive 2 s plus tard (le temps que la dernière flèche arrive). « Rejouer » (ou 15 s d'attente) remet tout en place, dans cet ordre : flèche en main -> carquois, flèche encochée -> pool, flèches plantées -> pool, carquois remplis.
- **Communication :** événements statiques `StateChanged`, `ScoreChanged(total, dernier tir)` et `ArrowsChanged`, comme `ScoreEvents` : le tableau de score s'abonne sans dépendre de l'ordre d'initialisation. Le GameManager est le seul à compter les points.
- **Correctifs de l'audit du 24 nov. faits en même temps :** la corde ne se tend que si l'arc est tenu par l'autre main ; pas de tir si la sélection est annulée ; une 2e flèche ne remplace plus la 1re ; les statiques sont remis à zéro à chaque Play (le rechargement de domaine est désactivé).
- **Réglages de `Main` :** départ au poste de 10 m, 3 carquois de 2 flèches (2 tirs par distance), flèches qui restent plantées jusqu'à « Rejouer ».
- **Tests :** `Sandbox_Ahamed` avec `GameManagerTester` (R = Rejouer, P = +7 points) : 6 tirs comptés, fin de manche, tir bloqué, remise à zéro. OK. Le geste à deux mains reste à valider au casque.
- **IA :** Claude (claude-opus-5-5) — code du GameManager et des correctifs à partir de l'audit, rédaction de cette entrée. Tests dans Unity faits par Ahamed.

## 2026-11-25 — Sons de l'arc (issue #18)

- **Objectif :** entendre l'arc : un craquement quand on tend la corde et un claquement quand la flèche part. L'audit du 24 nov. notait qu'il n'y avait encore aucun son dans le jeu.
- **Fonctionnement (`BowAudio.cs`, sur l'arc) :**
  - tension : le craquement joue seulement quand la corde recule ; son volume suit la vitesse à laquelle on tend et le son monte un peu avec la tension ; il s'arrête quand on tient la corde immobile ;
  - décoche : joué quand une flèche part vraiment (`ArrowLauncher.Fired`), plus fort si la tension est grande, avec une petite variation de hauteur pour que deux tirs ne sonnent pas pareil ;
  - les deux sons sont en 3D, portés par l'arc (lien avec le cours : audio spatial).
- **Sons :** `Arc_Tension.wav` et `Arc_Decoche.wav`, générés par notre script `tools/generer_sons_arc.py` (numpy : clics de bois de plus en plus rapprochés ; corde grave + sifflement). Faits par l'équipe, pas de licence externe à créditer.
- **Fichiers :** `BowAudio.cs`, `Interactions/Audio/`, composant ajouté au prefab `Bow` (donc présent dans `Main` sans la modifier) ; `.gitignore` : cache Python de `tools/`.
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** tension -> le craquement s'entend et suit le mouvement de la corde ; relâchement -> claquement au départ de la flèche. Aucune erreur rouge. À réécouter au casque (volume, son 3D).
- **IA :** Claude (claude-opus-5-5) — script de génération des sons, code de `BowAudio`, rédaction de cette entrée. Écoute et réglages faits par Ahamed.

## 2026-11-25 — Ressenti du tir : vibrations en crans, flèche fluide, prise de la corde

- **Objectif :** rendre le tir plus réaliste à la main et à l'œil (audit du 24 nov. : réalisme 4.1, I6 et M6 ; lien avec le cours : haptique et 72 Hz du Quest 3).
- **Vibrations en crans (`BowString`) :** avant, la manette vibrait en continu pendant la tension. Maintenant, une impulsion courte à chaque palier de 10 % de tension, de plus en plus forte : on sent la corde se tendre par étapes (Meta conseille des impulsions courtes et distinctes). Au lâcher : un choc dans la main de corde (déjà là) et, nouveau, un choc dans la main qui tient l'arc (0,5 + 0,5 × tension), comme le recul d'un vrai arc.
- **Prise de la corde (`BowString`, audit M6) :** la corde ne s'attrape que si la main est à moins de 25 cm de l'encoche (plus de prise de loin avec le rayon). Une fois la corde tenue, la main peut reculer librement, sinon la corde serait lâchée en tendant.
- **Flèche fluide (`Arrow`, audit I6) :** interpolation du Rigidbody pendant le vol, coupée quand la flèche est en main ou plantée. Sans elle, la flèche avance par petits sauts, parce que la physique tourne moins vite que l'affichage.
- **Physique à 72 Hz (Project Settings > Time) :** Fixed Timestep passé de 0,02 s (50 Hz) à 1/72 s, le rythme d'affichage du Quest 3.
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** tir complet : la flèche vole sans à-coups ; la corde ne s'attrape plus de loin avec le rayon, et on peut reculer en tendant sans la lâcher ; Fixed Timestep à 0,0139 s ; aucune erreur rouge. Les vibrations ne se testent qu'au casque : à faire avec Rayann.
- **IA :** Claude (claude-opus-5-5) — code des crans, du choc et de la distance de prise, rédaction de cette entrée. Tests et réglages faits par Ahamed.

## 2026-11-25 — La flèche : traînée, flèche plantée dans son axe, empennage

- **Objectif :** mieux voir la flèche, du départ jusqu'à la cible à 30 m, et qu'elle ressemble à une vraie flèche une fois plantée.
- **Traînée :** une fine traînée blanche (`TrailRenderer`, 0,2 s, 1,2 cm de large qui s'affine) suit la flèche en vol. Elle s'arrête à l'impact et repart propre quand la flèche ressort du pool. Matériau `Trail_Mat` (URP Particles Unlit, additif).
- **Flèche plantée dans son axe :** avant, la flèche s'arrêtait net à la surface, dans l'orientation qu'elle avait à cet instant. Maintenant, elle reste dans la direction d'arrivée (vitesse mémorisée juste avant le choc), la pointe enfoncée de 8 cm. Une flèche tirée en cloche se plante donc inclinée, comme en vrai.
- **Empennage :** 3 ailettes fines à 120° près de l'encoche, sans collider (purement visuel), du même matériau que la pointe.
- **Fichiers :** `Arrow.cs` (réglages dans une section « Rendu » : matériau de traînée, longueur de la flèche, pénétration, empennage), prefab `Arrow`, `Trail_Mat`.
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** la traînée suit la flèche et s'arrête à l'impact ; la flèche plantée garde sa direction d'arrivée, la pointe enfoncée ; les 3 ailettes sont visibles (carquois et flèches plantées) ; après « Rejouer », pas de vieille traînée. Aucune erreur rouge.
- **IA :** Claude (claude-opus-5-5) — code de la traînée, du placement à l'impact et de l'empennage, rédaction de cette entrée. Tests faits par Ahamed.

## 2026-11-25 — Aide à la visée (option d'accessibilité)

- **Objectif :** aider un joueur débutant, ou un visiteur pendant la démo, à comprendre où part sa flèche. C'est une option : elle est désactivée au lancement, le jeu normal reste sans aide.
- **Fonctionnement (`AimGuide.cs`) :** pendant que la corde est tendue avec une flèche encochée, une ligne montre la trajectoire prévue et un petit disque marque le point d'arrivée, vert sur la face d'une cible, orange ailleurs. Le disque grossit avec la distance pour rester visible à 30 m.
- **Calcul :** le même que celui du moteur physique au tir, pas à pas (1/72 s) : vitesse de départ = vitesse max × tension dans la direction de la corde, puis à chaque pas gravité, résistance de l'air (`linearDamping`) et déplacement, avec un rayon (raycast) entre deux points pour trouver le premier obstacle. La ligne tombe donc là où la flèche tombera (lien avec le cours : tension -> distance, trajectoire balistique).
- **Activer / désactiver :** bouton B (manette droite) ou Y (manette gauche), V au clavier dans l'éditeur. Un message « Aide à la visée : OUI / NON » s'affiche 2 s devant le joueur.
- **Fichiers :** `AimGuide.cs` (nouveau), objet `AimGuide` dans `Main` (matériau `Trail_Mat`) ; `ArrowLauncher.MaxSpeed` et `MinPullToFire`, `Arrow.AirDrag` (lecture seule) pour reprendre exactement les mêmes valeurs que le tir.
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** désactivée au lancement ; V affiche « OUI » puis la ligne et le disque pendant la tension (vert sur la cible, orange ailleurs) ; la flèche arrive au point marqué ; V à nouveau : « NON », plus rien. Aucune erreur rouge (seulement `DllNotFoundException: UnityOpenXR`, connue sous Linux, et l'avertissement haptique du simulateur). Boutons B / Y à vérifier au casque.
- **IA :** Claude (claude-opus-5-5) — code du calcul de trajectoire et de l'option, rédaction de cette entrée. Tests faits par Ahamed.

## 2026-11-29 — Score des cibles (issue #19, repris par le chef de projet)

- **Pourquoi je l'ai fait :** tâche de Ghita, échéance au 26 nov. dépassée sans rien sur GitHub, le jour du gel du jalon 3. Reprise déclarée dans la PR, dans l'issue #19 et dans `docs/reunions.md`.
- **Fonctionnement (`TargetFace.cs`, sur `Target_Disc`) :** blason World Archery à 10 zones de même largeur (10 au centre, 1 au bord, 0 en dehors) ; une flèche qui touche une ligne compte pour la zone supérieure (rayon de la flèche pris en compte) ; les points partent par `ScoreEvents.ReportHit`, donc au GameManager et au tableau de Rokiatou sans les modifier.
- **Retour au joueur :** son d'impact en 3D (`Min Distance` 10 m, sinon inaudible à 30 m) avec une petite variation de hauteur ; un petit effet de particules au point d'impact, un seul par cible, déplacé et rejoué (pas d'Instantiate).
- **Blason et son :** `Blason.png` et `Impact_Cible.wav` générés par nos scripts `tools/generer_blason.py` et `tools/generer_son_impact.py` (pas de licence externe). Le disque est descendu à 1,30 m (hauteur des centres en compétition).
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** `TargetFace` présent sur les 3 `Target_Disc` (pas de « Missing Script ») ; blason visible ; son et effet à l'impact ; les points arrivent au GameManager et au tableau de Rokiatou ; fin de manche après 6 flèches, bouton « Rejouer ». Aucune erreur rouge.
- **IA :** Claude (claude-opus-5-5) — calcul des zones, scripts de génération, rédaction de cette entrée. Tests faits par Ahamed.

## 2026-11-29 — Décor du terrain (issue #20, repris par le chef de projet)

- **Pourquoi je l'ai fait :** tâche de Ghita, jour du gel du jalon 3, rien de poussé. Reprise déclarée dans la PR, dans l'issue #20 et dans `docs/reunions.md`. Ghita garde les crédits (#42).
- **Contenu :**
  - mur pare-flèches derrière les cibles (40 m × 4 m, à 38 m), ajouté au prefab `Range` : les flèches qui ratent se plantent dedans au lieu de partir au loin ;
  - grand sol d'herbe (200 m × 200 m) sous le terrain, pour ne plus voir le vide ;
  - arbres et buissons dispersés hors de la zone de tir (`DecorScatter.cs`, graine fixe : même décor à chaque lancement, sans collider pour ne pas coûter de calcul de collision) ;
  - habillage d'un terrain de compétition (`RangeDressing.cs`) : ligne de tir, couloirs, « 10 m / 20 m / 30 m » et numéro du poste peints au sol, plaque numérotée au-dessus de chaque cible, banderoles sur le mur et panneaux le long du terrain aux couleurs des anneaux olympiques ;
  - drapeau de vent au-dessus de chaque cible et 4 manches à air aux coins du terrain (`Wind.cs`, `WindFlag.cs`) : en compétition, l'archer lit le vent sur ces drapeaux. Ici le vent anime seulement le décor, il ne pousse pas les flèches. Le tissu est un petit maillage (moins de 50 points) déformé à chaque image ;
  - ciel de fin d'après-midi (`Ciel_Mat`, ciel procédural), soleil chaud dans le dos du joueur, lumière d'ambiance fixée par trois couleurs (même rendu dans l'éditeur et au casque), réglés par le menu Archery > Appliquer le ciel (`Editor/CielSetup.cs`). Pas de brume.
  - Tout est fait de formes simples sans ombres portées, avec un matériau partagé par couleur (`Decor_Mat`), pour rester léger sur le Quest.
- **Pas inclus :** tribunes et public, en attendant une mesure des FPS au casque.
- **Asset externe :** « Nature Pack - Low Poly Trees & Bushes » (Downtown Game Studio, Unity Asset Store, licence standard de l'Asset Store), matériaux convertis en URP. À ajouter dans `docs/credits.md` (#42).
- **Tests (éditeur, `Main`) :** herbe partout, arbres sur les côtés et derrière, rien entre les postes et les cibles ; une flèche qui rate se plante dans le mur. Marquages, plaques et drapeaux des cibles, manches à air, banderoles, panneaux et ciel visibles et animés. Aucune erreur rouge. FPS à mesurer au casque.
- **IA :** Claude (claude-opus-5-5) — script de placement, rédaction de cette entrée. Choix du pack, réglages et tests faits par Ahamed.

## 2026-11-29 — Écran géant et pupitres

- **Objectif :** un tableau de score lisible de tous les postes, qui ne gêne pas le tir, inspiré des graphiques télé de World Archery (cases des flèches colorées par zone, impacts sur le blason comme le système Falco-eye des compétitions). Le tableau de Rokiatou était entre les postes de 10 et 20 m, dans le champ de vision.
- **Écran géant (`StadiumScreen.cs`) :** 16 m × 8 m, au-dessus du mur pare-flèches. Il affiche les 6 flèches de la volée (couleur de la zone, « M » pour une flèche manquée), le total, le record de la session, les impacts sur un blason (le dernier en vert), la distance de la cible touchée et une ligne de messages ; « 10 ! » et « NOUVEAU RECORD ! » en grand, avec un petit son. Interface en canvas Unlit, construite au lancement, mise à jour seulement quand quelque chose change.
- **Journal de manche (`RoundLog.cs`) :** garde le détail de chaque flèche (points, position sur le blason, distance). Il ne compte pas les points : le total vient toujours du GameManager. Une flèche qui se plante ailleurs que dans une cible est marquée « M » tout de suite (nouvel événement `Arrow.Landed`) ; `TargetFace` donne la liste des cibles et la position d'un impact sur le blason.
- **Pupitres :** le tableau de Rokiatou (prefab non modifié) est placé à gauche de chaque poste, réduit et incliné, avec son bouton « Rejouer » à portée de main. Installés par le menu Archery > Installer l'écran géant et les pupitres (`Editor/EcranSetup.cs`).
- **Sons :** `Ecran_Dix.wav` et `Ecran_Fin.wav`, générés par `tools/generer_sons_ecran.py` (pas de licence externe).
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** l'écran affiche « PRÊT », puis chaque flèche (case qui clignote en vol, puis couleur de la zone ou « M »), le total, les impacts sur le blason ; fin de manche après 6 flèches, Rejouer au pupitre remet l'écran à zéro en gardant le record. Aucune erreur rouge. FPS à mesurer au casque (#25).
- **IA :** Claude (claude-opus-5-5) — code de l'écran, du journal de manche et du menu d'installation, rédaction de cette entrée. Choix de la disposition et tests faits par Ahamed.

## 2026-12-04 — Support de l'arc (issue #61)

- **Objectif :** l'arc a une place à lui au poste, et on ne le perd jamais. Avant, un arc lâché restait flotter en l'air là où on l'avait laissé.
- **Fonctionnement (`BowHome.cs`, sur l'arc) :** au lancement, un petit support en bois (poteau, traverse, socle, sans collider) est construit à chaque poste, à droite et un peu devant le joueur, et l'arc est posé sur celui du poste le plus proche. Quand on lâche l'arc, il revient en douceur (0,35 s) sur le support du poste où se trouve le joueur. Si le joueur se téléporte à un autre poste sans l'arc, l'arc le suit sur le support de ce poste. Repris en main pendant le retour, il reste dans la main.
- **Choix :** pas de chute au sol ni de ramassage (version validée par Ahamed pour #61) : l'arc est cinématique, on le déplace sans physique, ce qui évite qu'il traverse le sol ou parte au loin.
- **Fichiers :** `BowHome.cs` (nouveau), composant ajouté au prefab `Bow` (donc dans `Main` sans la modifier), matériau `Mur_Mat` pour le support.
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** un support à chaque poste, l'arc posé sur celui du poste 1 ; lâché, il revient sur son support ; le tir n'est pas gêné ; après une téléportation sans l'arc, il suit le joueur au nouveau poste ; rattrapé pendant le retour, il reste dans la main. Aucune erreur rouge. À vérifier au casque.
- **IA :** Claude (claude-opus-5-5) — code du support et du retour de l'arc, rédaction de cette entrée. Tests faits par Ahamed.

## 2026-12-04 — Mains virtuelles

- **Objectif :** voir de vraies mains à la place des manettes, avec des doigts qui se ferment quand on attrape (grip) : plus de présence et d'incarnation (lien avec le cours : embodiment).
- **Fonctionnement (`VirtualHand.cs`, sur Left Controller et Right Controller) :** le modèle de main est placé sur la manette (décalage réglable), le modèle de la manette est caché. Les os des doigts sont trouvés par leur nom ; l'axe de flexion de chaque phalange est calculé au démarrage à partir du modèle (direction du doigt et normale de la paume), donc rien à régler os par os. Au grip, les doigts se plient (75° par phalange, 35° pour le pouce) ; au repos, légère flexion naturelle.
- **Assets :** seulement le nécessaire, copié sans modification dans `Assets/_Project/ThirdParty/Hands` (18 fichiers, environ 1 Mo) : les deux modèles de mains de l'exemple HandVisualizer (XR Hands) et le matériau de main de l'exemple Hands Interaction Demo (XRI), avec son shader et sa texture. Pas les exemples complets (environ 450 fichiers), comme demandé à la revue. Crédits ajoutés dans `docs/credits.md`.
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** mains visibles à la place des manettes, doigts qui se ferment au grip, prise de l'arc, encochage et tir normaux, retour de l'arc sur son support. Aucune erreur rouge. À vérifier au casque (placement sur la manette, FPS).
- **IA :** Claude (claude-opus-5-5) — code des mains et du pliage des doigts, tri des fichiers, rédaction de cette entrée. Réglages et tests faits par Ahamed.

## 2026-12-05 — Ligne de tir (bogue #74)

- **Problème (trouvé par Rayann au casque) :** depuis le retour de la marche (#69), on pouvait avancer vers la cible et tirer de plus près, et le tir comptait comme s'il était fait à 10, 20 ou 30 m.
- **Correction (`ShootingLine.cs`, sur l'arc) :** au moment du tir, l'`ArrowLauncher` demande si la tête du joueur est au poste le plus proche : pas plus de 0,5 m devant la ligne du poste (vers les cibles) et pas plus de 1 m sur le côté (réglables). Sinon, il ne tire pas : la flèche reste encochée, le message « Revenez derrière la ligne de tir » s'affiche 2 s devant le joueur et la main de corde reçoit deux petites vibrations.
- **Choix :** on garde la marche (elle sert à se replacer), sans mur invisible ni téléportation forcée. La vérification ne passe pas par `CanFire`, que le GameManager utilise pour la fin de manche.
- **Fichiers :** `ShootingLine.cs` (nouveau, ajouté au prefab `Bow`), `ArrowLauncher.cs` (vérification avant de prendre la flèche), `BowString.cs` (mémorise la main qui a lâché la corde, pour la vibration).
- **Tests (éditeur, XR Interaction Simulator, `Main`) :** tir normal aux 3 postes ; après avoir avancé d'environ 1 m vers la cible, le tir est refusé (message, flèche toujours encochée) ; revenu derrière la ligne, le tir repart ; fin de manche et corde trop peu tendue inchangées. Aucune erreur rouge. À vérifier au casque par Rayann (marche au joystick et pas réels dans la pièce).
- **IA :** Claude (claude-opus-5-5) — code de la vérification et du message, rédaction de cette entrée, à partir des consignes du superviseur. Tests faits par Ahamed.

## 2026-12-07 — Ambiance de stade : tribunes, public, fête de fin, oiseaux

- **Objectif :** rendre la démo plus vivante, à partir de ce qui avait été préparé et testé dans ma branche locale de secours (« plan B »), repris ici dans une branche partie de `main` à jour et adapté au jeu actuel.
- **Contenu :**
  - deux tribunes (gauche et droite des cibles, à x = ±24 m) avec un public assis face au terrain (`Grandstand.cs`) : spectateurs posés par « muscles » humanoïdes puis figés (Animator coupé, pas d'ombres), 60 au plus par tribune, pour rester léger sur le Quest ;
  - public qui réagit (`CrowdReactions.cs`) : murmure en continu, applaudissements et sauts sur un 9 ou un 10, « ohhh » sur une flèche manquée, ola et applaudissements en fin de manche (sons 3D ; les sons de foule sont de vrais enregistrements, voir l'entrée « Vrais sons de foule » plus bas) ;
  - un petit écran de score derrière chaque tribune (même script que l'écran géant) ;
  - fête de fin de manche (`Celebration.cs`) : feux d'artifice derrière le mur, plus nombreux si le score est haut, confettis à 40 points ou plus ou sur un record ; deux systèmes de particules réutilisés ;
  - « +points » au point d'impact, tourné vers le joueur, taille selon la distance (`HitPopup.cs`) ;
  - quelques oiseaux de décor (`Bird.cs`, `BirdFlock.cs`) : par défaut sans collider, ils ne changent rien au score ; une option « obstacles » existe mais reste désactivée ;
  - fanions au-dessus des tribunes (`RangeDressing`), brume légère au loin (55 à 220 m), arbres écartés pour laisser la place aux tribunes.
- **Installation :** menu Archery > Installer le spectacle (`Editor/SpectacleSetup.cs`) ; menu Archery > Retirer la brume si les FPS baissent.
- **Asset externe :** « Character Pack - Lowpoly FREE » (elvismd, licence standard de l'Asset Store), sans sa scène d'exemple ; ajouté dans `docs/credits.md`.
- **Tests :** testé par Ahamed le 7 déc. dans Unity puis au casque Quest 3 (Build and Run) : tribunes, public, réactions, feux d'artifice et oiseaux fonctionnent ; vidéos enregistrées. Si les FPS baissent un jour : retirer d'abord la brume, puis réduire le nombre de spectateurs.
- **IA :** Claude (claude-opus-5-5) — scripts des tribunes, du public, de la fête et des oiseaux, sons d'oiseaux et de feu d'artifice générés, menu d'installation, rédaction de cette entrée. Choix et tests faits par Ahamed.

## 2026-12-07 — Recommencer à tout moment et panneau « Comment jouer »

- **Objectif :** pendant la démo, pouvoir relancer une partie sans quitter le jeu, et expliquer les règles à un joueur qui découvre le jeu sans qu'on ait à parler.
- **Recommencer (`Core/Scripts/RestartControl.cs`) :** garder A ou X enfoncé 1 seconde (R au clavier) appelle `GameManager.ResetGame()`, même en pleine manche. Une barre de progression apparaît devant les yeux pendant l'appui, puis « Partie recommencée ». L'appui long évite les relances par erreur.
- **Panneau « Comment jouer » (`UI/Scripts/HowToPlayPanel.cs`) :** un tableau en bois sur deux pieds posé au sol, à gauche du poste 1 et tourné vers le joueur. Il explique le but, les 4 étapes du tir (mises en avant tour à tour), les règles et les boutons. Il sort du sol à l'accueil et redescend dès la première flèche tirée (il suit `GameManager.StateChanged`).
- **Installation :** menu Archery > Installer « Comment jouer » et « Recommencer » (`Editor/AideSetup.cs`).
- **Correction en cours de route :** la première version flottait devant les tribunes et cachait la vue ; déplacée à gauche du poste 1 et transformée en tableau sur pieds, puis reculée derrière la ligne de tir car le pupitre du poste 1 la masquait en partie, à la demande d'Ahamed.
- **Tests :** testé par Ahamed le 7 déc. dans Unity puis au casque Quest 3 (Build and Run) : tout fonctionne ; vidéos enregistrées.
- **IA :** Claude (claude-opus-5-5) — scripts, menu d'installation, rédaction de cette entrée. Choix de l'emplacement, du contenu et tests faits par Ahamed.

## 2026-12-07 — Vrais sons de foule

- **Problème :** les cris et les « ohhh » de la foule, générés par synthèse, sonnaient faux (voix artificielles).
- **Solution :** remplacement des 4 sons de foule par de vrais enregistrements choisis sur Pixabay et écoutés par Ahamed : acclamation, applaudissements, déception et murmure. Ils gardent les mêmes noms de fichiers (et les mêmes `.meta`), donc aucun réglage Unity ne change.
- **Traitement :** coupe des silences, mono 44,1 kHz, volume égalisé (-16 LUFS pour les réactions) et fondu en fin de son. Le murmure est rendu plus discret pour rester un vrai bruit de fond : variations de volume lissées (de 13 dB à 4 dB d'écart), aigus adoucis, -26 LUFS, et une boucle sans coupure audible grâce à un fondu croisé de la fin vers le début.
- **Script :** `tools/generer_sons_stade.py` ne régénère plus les sons de foule (sauf avec l'option `--foule-synthese`), pour ne pas écraser les enregistrements.
- **Crédits :** auteurs, liens et licence Pixabay ajoutés dans `docs/credits.md`.
- **Tests :** testé par Ahamed le 7 déc. dans Unity puis au casque Quest 3 (Build and Run) : tout fonctionne ; vidéos enregistrées.
- **IA :** Claude (claude-opus-5-5) — recherche des sons sur Pixabay, traitement audio avec ffmpeg et numpy, mise à jour des crédits et de cette entrée. Écoute et choix finaux faits par Ahamed.

## Gestion de projet assistée par IA (depuis le 17 nov.)

En plus du code (entrées ci-dessus), j'ai utilisé l'IA pour mon rôle de chef de projet et d'intégrateur.

- **Outil :** Claude (Anthropic, modèle claude-opus-5-5), dans l'application Claude.
- **Utilisations :** rédaction des fiches 010 à 014 et du README à partir de mes consignes ; découpage du travail en jalons et en issues sur GitHub ; relecture des PR de l'équipe avant leur fusion ; brouillons de messages à l'équipe ; vérification de l'état du projet par rapport à l'énoncé.
- **Mes décisions :** la répartition du travail, l'ordre des tâches, les choix techniques (vitesse de 60 m/s, fonctionnement du carquois, contrats `ScoreEvents` et `HandPreference`) et les fusions.
- **Vérification :** tout ce qui touche au projet Unity a été testé dans l'éditeur avant d'être commité (sandbox, puis `Main`), puis sur le casque pour les builds.
- **Erreur corrigée :** la première version de la fiche 012 plaçait le script de score sur un objet sans collider, qui n'aurait jamais reçu les collisions. Corrigée le 24 nov.
