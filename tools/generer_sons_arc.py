"""Génère les sons de l'arc : tension de la corde (craquement du bois) et décoche (claquement + sifflement).
Faits par l'équipe : pas de licence externe.

Utilisation : python3 tools/generer_sons_arc.py
"""
import wave
import numpy as np

RATE = 44100
rng = np.random.default_rng(42)
DIR = "Assets/_Project/Interactions/Audio/"


def save(name, sig):
    sig = sig / np.max(np.abs(sig)) * 0.9
    n = len(sig)
    fade = np.minimum(1, np.minimum(np.arange(n), n - np.arange(n)) / (RATE * 0.01))  # pas de clic
    data = (sig * fade * 32767).astype(np.int16)
    with wave.open(DIR + name, "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes(data.tobytes())
    print("écrit", DIR + name)


def lowpass(x, k):
    return np.convolve(x, np.ones(k) / k, mode="same")


# Tension : suite de petits « clics » de bois de plus en plus rapprochés (le bois et la corde qui travaillent).
dur = 1.2
t = np.arange(int(RATE * dur)) / RATE
creak = np.zeros_like(t)
pos = 0.0
while pos < dur - 0.02:
    i = int(pos * RATE)
    n = int(RATE * 0.012)
    click_t = np.arange(n) / RATE
    f = rng.uniform(280, 420)
    click = np.sin(2 * np.pi * f * click_t) * np.exp(-click_t * 300) * rng.uniform(0.5, 1.0)
    creak[i:i + n] += click[: len(creak) - i]
    pos += rng.uniform(0.018, 0.035) * (1.3 - pos / dur)  # les clics se rapprochent
creak += lowpass(rng.standard_normal(len(t)), 40) * 0.08  # léger frottement
save("Arc_Tension.wav", creak)

# Décoche : claquement grave de la corde (90 Hz + harmoniques) puis sifflement de la flèche (bruit filtré qui s'éloigne).
dur = 0.6
t = np.arange(int(RATE * dur)) / RATE
twang = sum(np.sin(2 * np.pi * 90 * k * t) / k for k in (1, 2, 3, 5)) * np.exp(-t * 14)
thump = np.sin(2 * np.pi * 55 * t) * np.exp(-t * 40) * 1.5
noise = rng.standard_normal(len(t))
whoosh = (lowpass(noise, 3) - lowpass(noise, 25)) * np.exp(-((t - 0.12) ** 2) / 0.006) * 0.9
save("Arc_Decoche.wav", twang + thump + whoosh)
