"""Génère les sons de l'écran géant : « ding ding ding » pour un 10 et petite fanfare de fin de manche.
Faits par l'équipe, uniquement avec numpy (synthèse additive) : pas de licence externe.

Utilisation : python3 tools/generer_sons_ecran.py
"""
import wave
import numpy as np

RATE = 44100
DIR = "Assets/_Project/Environment/Audio/"


def save(name, sig, loop=False):
    sig = sig - np.mean(sig)
    sig = sig / (np.max(np.abs(sig)) + 1e-9) * 0.9
    n = len(sig)
    if not loop:
        fade = np.minimum(1, np.minimum(np.arange(n), n - np.arange(n)) / (RATE * 0.01))  # pas de clic
        sig = sig * fade
    data = (sig * 32767).astype(np.int16)
    with wave.open(DIR + name, "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes(data.tobytes())
    print("écrit", DIR + name, f"{n / RATE:.1f} s")


def t_axis(seconds):
    return np.arange(int(seconds * RATE)) / RATE


def bell(freq, t):
    out = np.zeros_like(t)
    for ratio, amp, decay in [(1, 1, 0.9), (2.0, 0.5, 0.6), (3.0, 0.25, 0.4), (4.2, 0.15, 0.25)]:
        out += amp * np.sin(2 * np.pi * freq * ratio * t) * np.exp(-t / decay)
    return out


def ecran_dix():
    seconds = 1.8
    t = t_axis(seconds)
    sig = np.zeros(len(t))
    for start, freq in [(0.0, 784), (0.22, 1047), (0.44, 1319)]:   # sol, do, mi : « ding ding ding » qui monte
        i = int(start * RATE)
        sig[i:] += bell(freq, t[: len(t) - i])
    save("Ecran_Dix.wav", sig)


def ecran_fin():
    seconds = 2.4
    t = t_axis(seconds)
    sig = np.zeros(len(t))
    notes = [(0.0, 523, 0.2), (0.2, 659, 0.2), (0.4, 784, 0.2), (0.6, 1047, 1.6)]   # do mi sol do : petite fanfare
    for start, f, dur in notes:
        i0 = int(start * RATE)
        tt = t[: int((dur + 0.2) * RATE)]
        brass = sum(np.sin(2 * np.pi * f * k * tt) / k ** 1.2 for k in range(1, 9))
        env = np.interp(tt, [0, 0.03, dur, dur + 0.2], [0, 1, 0.8, 0])
        piece = brass * env * (1 + 0.04 * np.sin(2 * np.pi * 5.5 * tt))
        sig[i0:i0 + len(piece)] += piece[: len(sig) - i0]
    save("Ecran_Fin.wav", sig)


if __name__ == "__main__":
    ecran_dix()
    ecran_fin()
