"""Génère le son d'impact d'une flèche dans la cible (son « thock » sourd et court).

Mélange : un coup grave qui descend vite (le choc dans la paille), un court souffle de bruit filtré
(l'attaque) et une légère vibration (la flèche qui vibre). Fait par l'équipe : pas de licence externe.

Utilisation : python3 tools/generer_son_impact.py
"""
import wave
import numpy as np

RATE = 44100
OUT = "Assets/_Project/Environment/Audio/Impact_Cible.wav"
rng = np.random.default_rng(7)

t = np.arange(int(RATE * 0.35)) / RATE

# Coup grave : fréquence qui descend de 180 à 70 Hz, décroissance rapide.
freq = 70 + 110 * np.exp(-t * 40)
phase = 2 * np.pi * np.cumsum(freq) / RATE
thud = np.sin(phase) * np.exp(-t * 18)

# Attaque : bruit filtré (moyenne glissante = passe-bas), très court.
noise = rng.standard_normal(len(t))
noise = np.convolve(noise, np.ones(12) / 12, mode="same")
attack = noise * np.exp(-t * 90) * 1.6

# Vibration de la flèche : 210 Hz, faible, un peu plus longue.
twang = np.sin(2 * np.pi * 210 * t) * np.exp(-t * 12) * 0.15

sig = thud + attack + twang
sig /= np.max(np.abs(sig))
sig *= 0.9
fade = np.minimum(1, (len(t) - np.arange(len(t))) / (RATE * 0.02))  # pas de clic à la fin
data = (sig * fade * 32767).astype(np.int16)

with wave.open(OUT, "wb") as w:
    w.setnchannels(1)
    w.setsampwidth(2)
    w.setframerate(RATE)
    w.writeframes(data.tobytes())
print("écrit", OUT)
