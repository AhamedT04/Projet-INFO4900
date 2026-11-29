"""Génère le blason World Archery (10 zones) utilisé sur les cibles.

Image carrée, fond transparent, rayon = moitié de l'image. Les 10 zones ont la même largeur
(R/10), exactement comme le calcul de TargetFace.cs : ce qu'on voit correspond aux points comptés.
Couleurs officielles, de l'extérieur vers le centre : blanc (1-2), noir (3-4), bleu (5-6),
rouge (7-8), or (9-10). Petit cercle du X au centre (R/20). Fait par l'équipe : pas de licence externe.

Utilisation : python3 tools/generer_blason.py
"""
import numpy as np
from PIL import Image

SIZE = 1024
OUT = "Assets/_Project/Environment/Textures/Blason.png"

GOLD, RED, BLUE, BLACK, WHITE = (255, 214, 0), (228, 32, 39), (0, 160, 222), (35, 31, 32), (245, 245, 245)
ZONE_COLORS = [WHITE, WHITE, BLACK, BLACK, BLUE, BLUE, RED, RED, GOLD, GOLD]  # zone 1 (bord) -> zone 10 (centre)

c = (SIZE - 1) / 2
y, x = np.mgrid[0:SIZE, 0:SIZE]
r = np.hypot(x - c, y - c) / (SIZE / 2)          # 0 au centre, 1 au bord
img = np.zeros((SIZE, SIZE, 4), dtype=np.uint8)

inside = r < 1.0
zone = np.clip(10 - np.floor(r * 10).astype(int), 1, 10)  # 10 au centre, 1 au bord
for z in range(1, 11):
    mask = inside & (zone == z)
    img[mask, :3] = ZONE_COLORS[z - 1]
img[inside, 3] = 255

# Lignes de séparation fines (blanches sur le noir, noires ailleurs) + cercle du X.
line = 1.2 / (SIZE / 2)
for k in list(range(1, 11)) + [0.5]:
    edge = np.abs(r - k / 10) < line
    color = WHITE if k in (7, 8) else BLACK  # bords des zones noires (3-4)
    img[edge & inside, :3] = color
# Petite croix au centre.
cross = (np.abs(x - c) < 1.5) & (np.abs(y - c) < 8) | (np.abs(y - c) < 1.5) & (np.abs(x - c) < 8)
img[cross, :3] = BLACK

Image.fromarray(img, "RGBA").save(OUT)
print("écrit", OUT)
