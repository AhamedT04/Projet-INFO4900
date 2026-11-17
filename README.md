# INFO4900 Project - Bow and arrow simulator

## Project overview

A virtual reality archery simulator for the Meta Quest 3 designed to replicate genuine bow handling. The project focuses on two-handed draw mechanics, realistic arrow trajectories, and a responsive range environment to test accuracy and technique.

### User Scenario & Gameplay Loop 
**Calibration & Spawn**: The user starts at an archery station with their height calibrated and chooses their dominant hand via the in-world user interface.\
**Quiver & Nocking**: The player reaches to their hip to grab an arrow, aligns it with the bowstring, and locks it into the nock point.\
**Drawing & Aiming**: The player pulls the string back using two-handed spatial tracking. As the draw distance increases, string tension, audio feedback, and controller haptics ramp up.\
**Release & Balistics**: Upon release, accompanied by audio feedback, the arrow fires along the draw vector with gravity drop and a fixed air-resistance slowdown. \
**Scoring & Reset**: The arrow penetrates target's triggering audio feedback and updating the range's physical scoreboard. Players can switch shooting stations using teleportation locomotion.


## Roles

| Role | Member |
| :--- | :--- |
| 1. Project manager and integration | Riley |
| 2. VR interactions | Ahamed |
| 3. Locomotion, ergonomics and interfaces | Rokiatou |
| 4. Environments and systems | Ghita |
| 5. Testing, builds and performance | Ny |

## Project structure

```
Assets/
├── Scenes/
│   ├── Main.unity                 ← the actual game (Riley only)
│   └── Sandbox/
│       ├── Sandbox_Template.unity ← starting point for every sandbox
│       ├── Sandbox_Riley.unity
│       ├── Sandbox_Ahamed.unity
│       ├── Sandbox_Rokiatou.unity
│       ├── Sandbox_Ghita.unity
│       └── Sandbox_Ny.unity
└── _Project/
    ├── Core/          → GameManager                (Riley)
    ├── Interactions/  → Bow, Arrow                 (Ahamed)
    ├── Locomotion/    → TeleportPad                (Rokiatou)
    ├── UI/            → HandednessPanel, Scoreboard (Rokiatou)
    ├── Environment/   → Range, Target              (Ghita)
    └── Systems/       → DebugOverlay, ArrowPool    (Ny)
```

Inside each `_Project/` folder, files are grouped by type: `Prefabs/`, `Scripts/`, `Materials/`, and `Models/`, `Audio/` or `Textures/` as needed. Each feature document in [`docs/features/`](docs/features/) includes a recommended file structure for that feature.

### Sandbox scenes

Each member builds and tests their features in their own sandbox scene, then shares the result as **prefabs** in their `_Project/` folder. Only the integrator assembles those prefabs in `Main.unity`, which is the only scene included in the build. This prevents merge conflicts on scene files.

**Workflow:** build in your sandbox → turn it into a prefab → open a pull request → the integrator adds the prefab to `Main.unity`. Later changes to a prefab update `Main.unity` automatically.

### Team rules

1. Only edit your own sandbox scene. Only the integrator edits `Main.unity`.
2. Share your work as prefabs in your `_Project/` folder.
3. Don't edit someone else's prefab: use it, ask its owner, or create a Prefab Variant.
4. Always commit `.meta` files together with their asset.
5. One branch per task, merged into `main` through a pull request.

## Building for the Quest 3

### 1. Required Unity modules
In **Unity Hub → Installs → Unity 6000.6.0f1 → ⚙ → Add modules**, install:
- **Android Build Support**
- **OpenJDK**
- **Android SDK & NDK Tools**

Restart Unity after installing them.

### 2. Project settings (already committed, nothing to change)
| Setting | Value |
| :--- | :--- |
| Build profile | `Assets/Settings/Build Profiles/` → **Android** |
| Scripting Backend | IL2CPP |
| Target Architectures | ARM64 only |
| Graphics API | Vulkan |
| XR Plug-in Management (Android) | OpenXR + Meta Quest feature group |
| OpenXR interaction profiles (Android) | Oculus Touch Controller Profile, Meta Quest Touch Plus Controller Profile |
| Scenes in build | `Scenes/Main` only |

Check: **Project Settings → XR Plug-in Management → Project Validation** (Android tab) must show **0 issues**. Otherwise, click **Fix All**.

### 3. Build the APK
1. Get the latest `main` and open the project.
2. **File → Build Profiles** → select **Android** → **Switch Profile** if it is not *Active* (the first switch reimports assets and takes a few minutes).
3. **Scene List**: only `Scenes/Main` is checked.
4. Check **Development Build** for test builds (allows the Profiler).
5. Click **Build** → choose the `Builds/` folder at the project root (ignored by Git) → name it `INFO4900_Archery_vX.Y.apk`.
6. The first build takes 10 to 20 minutes. The result must be *Build completed with a result of 'Succeeded'*.

The `..._BackUpThisFolder_ButDontShipItWithYourGame` folder created next to the APK is normal: never share it or commit it.

### 4. Install on the headset
**Once per headset:**
1. Enable **Developer Mode**: Meta Horizon app (phone) → Devices → the headset → Headset settings → Developer Mode.
2. Connect the headset with a **USB-C data cable**.
3. Put the headset on and accept **Allow USB debugging** (check *Always allow*).

**Install:**
- Command line:
  ```bash
  adb devices                                   # must show: <serial>  device
  adb install -r Builds/INFO4900_Archery_vX.Y.apk
  ```
- Or **SideQuest** / **Meta Quest Developer Hub**: drag and drop the APK.
- Or directly from Unity: **Build Profiles → Run Device → Refresh** → select the Quest → **Build And Run**.

**Launch:** in the headset, **Library → Unknown Sources → INFO4900 Archery**.

**Linux:** if `adb devices` does not see the headset:
```bash
echo 'SUBSYSTEM=="usb", ATTR{idVendor}=="2833", MODE="0666", GROUP="plugdev"' | sudo tee /etc/udev/rules.d/51-android.rules
sudo udevadm control --reload-rules && sudo udevadm trigger
```

### 5. Troubleshooting
| Problem | Fix |
| :--- | :--- |
| No **Build** button, only *Switch Profile* | Activate the Android profile first |
| "No Android module loaded" | Install the modules (step 1) |
| `adb devices` shows `unauthorized` | Put the headset on and accept USB debugging |
| Black screen at launch | Check Project Validation, and that OpenXR is enabled for Android |

## Backlog

Link: https://docs.google.com/spreadsheets/d/1Oo0zfx4uswTTy0x0BhZgoyRGSEZG6QcqcQnDa6j-dgI/edit?usp=sharing

---

# Projet INFO4900 - Simulateur d'arc et de flèches

## Aperçu du projet

Un simulateur de tir à l'arc en réalité virtuelle pour le Meta Quest 3, conçu pour reproduire fidèlement le maniement d'un véritable arc. Le projet se concentre sur une mécanique de tension à deux mains, des trajectoires de flèches réalistes et un environnement de tir réactif permettant de tester la précision et la technique.

### Scénario utilisateur et boucle de jeu
**Calibration et apparition** : L'utilisateur commence à un poste de tir, avec sa taille calibrée, et choisit sa main dominante via l'interface utilisateur intégrée au monde virtuel.\
**Carquois et encochage** : Le joueur porte la main à sa hanche pour saisir une flèche, l'aligne avec la corde et l'enclenche au point d'encochage.\
**Tension et visée** : Le joueur tire la corde vers l'arrière grâce au suivi spatial des deux mains. À mesure que la distance de tension augmente, la tension de la corde, le retour sonore et les vibrations des manettes s'intensifient.\
**Décoche et balistique** : Au relâchement, accompagné d'un retour sonore, la flèche est tirée selon le vecteur de tension, avec une chute due à la gravité et un ralentissement fixe dû à la résistance de l'air.\
**Pointage et réinitialisation** : La flèche se plante dans la cible, déclenchant un retour sonore et mettant à jour le tableau de score physique du champ de tir. Les joueurs peuvent changer de poste de tir grâce à la locomotion par téléportation.


## Rôles

| Rôle | Membre |
| :--- | :--- |
| 1. Gestion de projet et intégration | Riley |
| 2. Interactions en RV | Ahamed |
| 3. Locomotion, ergonomie et interfaces | Rokiatou |
| 4. Environnements et systèmes | Ghita |
| 5. Tests, compilations et performance | Ny |

## Structure du projet

```
Assets/
├── Scenes/
│   ├── Main.unity                 ← le jeu final (Riley seulement)
│   └── Sandbox/
│       ├── Sandbox_Template.unity ← point de départ de chaque sandbox
│       ├── Sandbox_Riley.unity
│       ├── Sandbox_Ahamed.unity
│       ├── Sandbox_Rokiatou.unity
│       ├── Sandbox_Ghita.unity
│       └── Sandbox_Ny.unity
└── _Project/
    ├── Core/          → GameManager                (Riley)
    ├── Interactions/  → Bow, Arrow                 (Ahamed)
    ├── Locomotion/    → TeleportPad                (Rokiatou)
    ├── UI/            → HandednessPanel, Scoreboard (Rokiatou)
    ├── Environment/   → Range, Target              (Ghita)
    └── Systems/       → DebugOverlay, ArrowPool    (Ny)
```

Dans chaque dossier de `_Project/`, les fichiers sont regroupés par type : `Prefabs/`, `Scripts/`, `Materials/`, et au besoin `Models/`, `Audio/` ou `Textures/`. Chaque document de fonctionnalité dans [`docs/features/`](docs/features/) propose une structure de fichiers recommandée pour cette fonctionnalité.

### Scènes sandbox

Chaque membre développe et teste ses fonctionnalités dans sa propre scène sandbox, puis partage le résultat sous forme de **prefabs** dans son dossier `_Project/`. Seul l'intégrateur assemble ces prefabs dans `Main.unity`, la seule scène incluse dans le build. Cela évite les conflits de fusion sur les fichiers de scène.

**Flux de travail :** développer dans sa sandbox → en faire un prefab → ouvrir une pull request → l'intégrateur ajoute le prefab à `Main.unity`. Les modifications ultérieures d'un prefab se répercutent automatiquement dans `Main.unity`.

### Règles d'équipe

1. Ne modifier que sa propre scène sandbox. Seul l'intégrateur modifie `Main.unity`.
2. Partager son travail sous forme de prefabs dans son dossier `_Project/`.
3. Ne pas modifier le prefab d'un autre membre : l'utiliser, demander à son responsable ou créer une Prefab Variant.
4. Toujours committer les fichiers `.meta` avec leur asset.
5. Une branche par tâche, fusionnée dans `main` au moyen d'une pull request.

## Compiler pour le Quest 3

### 1. Modules Unity à installer
Dans **Unity Hub → Installs → Unity 6000.6.0f1 → ⚙ → Add modules**, installer :
- **Android Build Support**
- **OpenJDK**
- **Android SDK & NDK Tools**

Redémarrer Unity après l'installation.

### 2. Réglages du projet (déjà committés, rien à changer)
| Réglage | Valeur |
| :--- | :--- |
| Profil de build | `Assets/Settings/Build Profiles/` → **Android** |
| Scripting Backend | IL2CPP |
| Target Architectures | ARM64 uniquement |
| API graphique | Vulkan |
| XR Plug-in Management (Android) | OpenXR + Meta Quest feature group |
| OpenXR interaction profiles (Android) | Oculus Touch Controller Profile, Meta Quest Touch Plus Controller Profile |
| Scènes du build | `Scenes/Main` uniquement |

Vérification : **Project Settings → XR Plug-in Management → Project Validation** (onglet Android) doit afficher **0 problème**. Sinon, cliquer sur **Fix All**.

### 3. Générer l'APK
1. Récupérer la dernière version de `main` et ouvrir le projet.
2. **File → Build Profiles** → sélectionner **Android** → **Switch Profile** s'il n'est pas *Active* (le premier passage réimporte les assets, quelques minutes).
3. **Scene List** : seule `Scenes/Main` est cochée.
4. Cocher **Development Build** pour les builds de test (permet d'utiliser le Profiler).
5. Cliquer sur **Build** → choisir le dossier `Builds/` à la racine du projet (ignoré par Git) → nommer le fichier `INFO4900_Archery_vX.Y.apk`.
6. Le premier build prend 10 à 20 minutes. Le résultat doit être *Build completed with a result of 'Succeeded'*.

Le dossier `..._BackUpThisFolder_ButDontShipItWithYourGame` créé à côté de l'APK est normal : ne jamais le partager ni le committer.

### 4. Installer sur le casque
**Une seule fois par casque :**
1. Activer le **mode développeur** : appli Meta Horizon (téléphone) → Appareils → le casque → Paramètres du casque → Mode développeur.
2. Brancher le casque avec un **câble USB-C data**.
3. Mettre le casque et accepter **Autoriser le débogage USB** (cocher *Toujours autoriser*).

**Installation :**
- En ligne de commande :
  ```bash
  adb devices                                   # doit afficher : <numéro>  device
  adb install -r Builds/INFO4900_Archery_vX.Y.apk
  ```
- Ou avec **SideQuest** / **Meta Quest Developer Hub** : glisser-déposer l'APK.
- Ou directement depuis Unity : **Build Profiles → Run Device → Refresh** → choisir le Quest → **Build And Run**.

**Lancement :** dans le casque, **Bibliothèque → Sources inconnues → INFO4900 Archery**.

**Linux :** si `adb devices` ne voit pas le casque :
```bash
echo 'SUBSYSTEM=="usb", ATTR{idVendor}=="2833", MODE="0666", GROUP="plugdev"' | sudo tee /etc/udev/rules.d/51-android.rules
sudo udevadm control --reload-rules && sudo udevadm trigger
```

### 5. Problèmes fréquents
| Problème | Solution |
| :--- | :--- |
| Pas de bouton **Build**, seulement *Switch Profile* | Activer d'abord le profil Android |
| « No Android module loaded » | Installer les modules (étape 1) |
| `adb devices` affiche `unauthorized` | Mettre le casque et accepter le débogage USB |
| Écran noir au lancement | Vérifier la Project Validation et qu'OpenXR est activé pour Android |

## Backlog

Lien : https://docs.google.com/spreadsheets/d/1Oo0zfx4uswTTy0x0BhZgoyRGSEZG6QcqcQnDa6j-dgI/edit?usp=sharing

