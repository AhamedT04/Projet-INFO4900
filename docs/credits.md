# Crédits et licences

Ce document présente les ressources externes utilisées dans le projet INFO4900 – Simulateur d'arc et de flèches, ainsi que leurs auteurs, leurs sources, leurs licences et leur utilisation dans le projet.

## 1. Packages et ressources Unity

| Ressource | Auteur | Source | Licence | Utilisation |
| --- | --- | --- | --- | --- |
| XR Interaction Toolkit 3.6.1 | Unity Technologies | [Documentation](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.6/manual/index.html) | Unity Companion License | Interactions en réalité virtuelle, manipulation des objets et téléportation. |
| XR Interaction Toolkit Starter Assets | Unity Technologies | [Documentation](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.6/manual/index.html) | Unity Companion License, sous réserve des licences tierces incluses | Configuration des interactions XR et ressources de base. |
| XR Interaction Simulator | Unity Technologies | [Documentation](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.6/manual/index.html) | Unity Companion License, sous réserve des licences tierces incluses | Tests du jeu dans Unity avec le clavier et la souris, sans casque VR. |
| Modèles de mains (XR Hands 1.9.0, exemple HandVisualizer) et matériau de main (XR Interaction Toolkit 3.6.1, exemple Hands Interaction Demo) | Unity Technologies | [Documentation](https://docs.unity3d.com/Packages/com.unity.xr.hands@1.9/manual/index.html) | Unity Companion License | Mains virtuelles du joueur (copiées sans modification dans `Assets/_Project/ThirdParty/Hands`). |
| OpenXR Plugin 1.18.0 | Unity Technologies ApS | [Documentation](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.18/manual/index.html) | Unity Companion License pour le code source et Unity Package Distribution License pour le reste du package | Compatibilité avec le casque Meta Quest 3. |
| Universal Render Pipeline (URP) 17.6.0 | Unity Technologies ApS | [Documentation](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.6/manual/index.html) | Unity Companion License | Rendu graphique de l'environnement et des objets du jeu. |
| Input System 1.20.0 | Unity Technologies | [Documentation](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/index.html) | Unity Companion License | Gestion des commandes et des entrées utilisateur. |
| Unity UI (uGUI) 2.6.0 | Unity Technologies | [Documentation](https://docs.unity3d.com/Packages/com.unity.ugui@2.6/manual/index.html) | Unity Companion License | Création des interfaces utilisateur. |
| TextMesh Pro | Unity Technologies | [Documentation](https://docs.unity3d.com/Manual/com.unity.textmeshpro.html) | Licence du package Unity UI, avec licences propres aux ressources tierces | Affichage des textes, des scores et des informations dans le jeu. |

## 2. Modèles 3D et environnement

| Ressource | Auteur | Source | Licence | Utilisation |
| --- | --- | --- | --- | --- |
| Nature Pack - Low Poly Trees & Bushes | Downtown Game Studio | [Unity Asset Store](https://assetstore.unity.com/packages/3d/vegetation/nature-pack-low-poly-trees-bushes-210184) | Standard Unity Asset Store EULA | Arbres et végétation utilisés pour le décor du champ de tir. |
| Character Pack - Lowpoly FREE | elvismd | Unity Asset Store | Standard Unity Asset Store EULA | Spectateurs assis dans les tribunes (sans la scène d'exemple du pack). |

Les matériaux du pack ont été adaptés au pipeline de rendu URP utilisé dans le projet.

### Sons de foule

Enregistrements téléchargés sur Pixabay le 7 décembre 2026. Ils ont été coupés, mis en mono 44,1 kHz et égalisés en volume (et le murmure rendu bouclable) avant d'être placés dans `Assets/_Project/Environment/Audio/`.

| Fichier du projet | Son original | Auteur | Source | Licence | Utilisation |
| --- | --- | --- | --- | --- | --- |
| `Foule_Acclamation.wav` | Crowd Cheer and Applause | DRAGON-STUDIO | [Pixabay](https://pixabay.com/sound-effects/people-crowd-cheer-and-applause-406644/) | Pixabay Content License | Acclamation du public pour un 10 ou un nouveau record. |
| `Foule_Applaudissements.wav` | Crowd applause | Driken5482 | [Pixabay](https://pixabay.com/sound-effects/people-crowd-applause-236697/) | Pixabay Content License | Applaudissements pour un 7 à 9 et en fin de manche. |
| `Foule_Deception.wav` | Crowd Disappointment Reaction | Universfield | [Pixabay](https://pixabay.com/sound-effects/people-crowd-disappointment-reaction-352718/) | Pixabay Content License | « Ohhh » déçu quand une flèche rate la cible. |
| `Foule_Murmure.wav` | Crowd Talking Quietly Stadium | freesound_community | [Pixabay](https://pixabay.com/sound-effects/people-crowd-talking-quietly-stadium-102065/) | Pixabay Content License | Murmure de foule en fond sonore, joué en boucle. |

## 3. Polices de caractères

| Ressource | Titulaires des droits | Source | Licence | Utilisation |
| --- | --- | --- | --- | --- |
| Liberation Sans | Google Corporation (2010) et Red Hat, Inc. (2012) | [Liberation Fonts](https://github.com/liberationfonts/liberation-fonts) | SIL Open Font License 1.1 | Police fournie avec les ressources TextMesh Pro. |

Le fichier de licence original est disponible dans `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`.

## 4. Ressources créées par l'équipe

Les ressources suivantes ont été générées par les scripts de l'équipe et ne nécessitent pas de crédit externe.

| Ressource | Script de génération | Utilisation |
| --- | --- | --- |
| `Arc_Tension.wav` | `tools/generer_sons_arc.py` | Son de tension de la corde de l'arc. |
| `Arc_Decoche.wav` | `tools/generer_sons_arc.py` | Son produit au relâchement de la corde. |
| `Impact_Cible.wav` | `tools/generer_son_impact.py` | Son d'impact de la flèche sur la cible. |
| `Blason.png` | `tools/generer_blason.py` | Texture du blason à 10 zones utilisée pour les cibles et l'affichage des impacts. |
| `Ecran_Dix.wav` | `tools/generer_sons_ecran.py` | Retour sonore lorsqu'un joueur obtient 10 points. |
| `Ecran_Fin.wav` | `tools/generer_sons_ecran.py` | Retour sonore de fin de manche. |
| `Oiseau_Chant.wav`, `Oiseau_Effraye.wav` | `tools/generer_sons_stade.py` | Chant des oiseaux et envol quand une flèche les effraie. |
| `Feu_Artifice.wav` | `tools/generer_sons_stade.py` | Feu d'artifice de fin de manche. |

Le ciel procédural est également configuré directement dans Unity par l'équipe.

## 5. Liens vers les licences

- [Unity Companion License](https://unity3d.com/legal/licenses/unity_companion_license)
- [Unity Package Distribution License](https://unity3d.com/legal/licenses/Unity_Package_Distribution_License)
- [Unity Asset Store EULA](https://unity.com/legal/as-terms)
- [SIL Open Font License 1.1](https://openfontlicense.org/open-font-license-official-text/)
- [Pixabay Content License](https://pixabay.com/service/license-summary/)

Les licences et les notices tierces des packages Unity sont également disponibles dans leurs fichiers `LICENSE.md` et `Third Party Notices.md`, lorsqu'ils sont fournis.

## 6. Composants tiers inclus dans les packages Unity

| Nom | Auteur | Source | Licence | Utilisation |
| --- | --- | --- | --- | --- |
| FXAA3_11.hlsl | NVIDIA Corporation | [GitHub](https://github.com/hghdev/NVIDIAGameWorks-GraphicsSamples/blob/master/samples/es3-kepler/FXAA/FXAA3_11.h) | FXAA3_11.h License | Composant inclus dans URP pour l'anticrénelage. |
| ARCore ObjectManipulation | Google Inc. | [GitHub](https://github.com/google-ar/arcore-unity-sdk) | Apache 2.0 | Code de manipulation d'objets inclus dans XR Interaction Toolkit. |
| OpenXR-SDK-Source | Khronos Group | [GitHub](https://github.com/KhronosGroup/OpenXR-SDK-Source) | Apache 2.0 | Composant inclus dans le package OpenXR. |
| Oculus OpenXR Mobile SDK | Facebook Technologies, LLC | [Oculus SDK](https://developer.oculus.com/licenses/oculussdk/) | Oculus SDK License Agreement | Composant OpenXR pour la prise en charge du casque Quest sous Android. |

Ces composants sont fournis avec les packages Unity.
Leurs licences sont disponibles dans les fichiers Third Party Notices.md.