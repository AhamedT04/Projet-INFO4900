"""Génère les sons du stade : oiseaux (chant, envol effrayé), feu d'artifice et jingles de l'écran géant.
Faits par l'équipe, uniquement avec numpy (synthèse additive et bruit filtré) : pas de licence externe.

Les 4 sons de foule (Foule_*.wav) sont maintenant de vrais enregistrements Pixabay (voir docs/credits.md) :
ce script ne les régénère plus, sauf avec --foule-synthese (anciennes versions synthétiques).

Utilisation : python3 tools/generer_sons_stade.py [--foule-synthese]
"""
import sys
import wave
import numpy as np

RATE = 44100
rng = np.random.default_rng(4900)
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


def shape_noise(n, gain_of_freq):
    """Bruit blanc filtré dans le domaine fréquentiel : gain_of_freq(f) donne le gain pour chaque fréquence."""
    spec = np.fft.rfft(rng.standard_normal(n))
    f = np.fft.rfftfreq(n, 1 / RATE)
    return np.fft.irfft(spec * gain_of_freq(f), n)


def bump(f, center, width):
    return np.exp(-0.5 * ((f - center) / width) ** 2)


def vowel(f0, t, formants, harmonics=24):
    """Voix : somme d'harmoniques de f0 (qui peut varier dans le temps), pondérées par les formants de la voyelle."""
    phase = 2 * np.pi * np.cumsum(f0) / RATE
    out = np.zeros_like(t)
    for k in range(1, harmonics + 1):
        fk = k * np.mean(f0)
        amp = sum(a * np.exp(-0.5 * ((fk - c) / w) ** 2) for c, w, a in formants) / k ** 0.3
        out += amp * np.sin(k * phase + rng.uniform(0, 6.28))
    return out


def envelope(t, attack, hold, release):
    total = attack + hold + release
    e = np.interp(t, [0, attack, attack + hold, total], [0, 1, 1, 0], right=0)
    return e


# --- Foule ---

def murmure():
    seconds = 12.0
    t = t_axis(seconds)
    n = len(t)
    # Fond : brouhaha (bruit dans la bande de la voix), qui respire lentement.
    base = shape_noise(n, lambda f: bump(f, 500, 300) + 0.6 * bump(f, 1500, 500))
    base *= 0.7 + 0.3 * np.sin(2 * np.pi * t / seconds * 3)   # nombre entier de cycles : boucle propre
    # Bribes de voix : de courtes syllabes à des hauteurs différentes.
    voices = np.zeros(n)
    for _ in range(140):
        start = rng.uniform(0, seconds - 0.4)
        dur = rng.uniform(0.12, 0.35)
        i0, i1 = int(start * RATE), int((start + dur) * RATE)
        tt = t[: i1 - i0]
        f1, f2 = rng.uniform(400, 800), rng.uniform(1000, 2000)
        syllable = shape_noise(len(tt), lambda f: bump(f, f1, 120) + 0.5 * bump(f, f2, 200))
        voices[i0:i1] += syllable / (np.max(np.abs(syllable)) + 1e-9) * np.sin(np.pi * tt / dur) ** 2 * rng.uniform(0.2, 0.6)
    sig = base / np.max(np.abs(base)) + 0.35 * voices / np.max(np.abs(voices))
    # Boucle sans couture : fondu enchaîné de la fin sur le début.
    xf = int(0.5 * RATE)
    sig[:xf] = sig[:xf] * np.linspace(0, 1, xf) + sig[-xf:] * np.linspace(1, 0, xf)
    save("Foule_Murmure.wav", sig[:-xf], loop=True)


def applaudissements():
    seconds = 3.5
    t = t_axis(seconds)
    n = len(t)
    sig = np.zeros(n)
    clap = shape_noise(int(0.03 * RATE), lambda f: (f > 700) * bump(f, 2000, 1500))
    clap *= np.exp(-np.arange(len(clap)) / (0.006 * RATE))
    rate = lambda x: 900 * np.interp(x, [0, 0.4, 2.2, seconds], [0.2, 1, 0.8, 0])  # claps par seconde
    x = 0.0
    while x < seconds - 0.05:
        x += rng.exponential(1 / max(rate(x), 1))
        i = int(x * RATE)
        if i + len(clap) >= n:
            break
        g = rng.uniform(0.3, 1)
        sig[i:i + len(clap)] += clap * g * (0.8 + 0.4 * rng.random())
    save("Foule_Applaudissements.wav", sig)


def filtered_noise_over_time(seconds, gain_at, hop=256, size=1024):
    """Bruit dont le filtre change au fil du temps : gain_at(t, f) donne le gain à l'instant t pour chaque fréquence.
    Découpage en fenêtres qui se chevauchent (transformée de Fourier par morceaux)."""
    n = int(seconds * RATE)
    noise = rng.standard_normal(n + size)
    out = np.zeros(n + size)
    win = np.hanning(size)
    f = np.fft.rfftfreq(size, 1 / RATE)
    for start in range(0, n, hop):
        frame = noise[start:start + size] * win
        spec = np.fft.rfft(frame) * gain_at(start / RATE, f)
        out[start:start + size] += np.fft.irfft(spec, size) * win
    return out[:n]


def acclamation():
    """Clameur de stade : beaucoup de gens qui crient « ouais ! » en même temps.
    Pas de voix synthétique (qui sonnait robotique) : du souffle filtré comme une voix criée,
    découpé en centaines de cris courts qui se chevauchent, plus quelques sifflets."""
    seconds = 3.2
    t = t_axis(seconds)
    n = len(t)
    crowd = np.zeros(n)
    for _ in range(260):
        start = rng.uniform(0, 1.4) ** 1.5           # la plupart crient tout de suite
        dur = rng.uniform(0.35, 1.3)
        f1, f2 = rng.uniform(600, 950), rng.uniform(1100, 1700)   # voyelle « a » / « è » criée
        i0, i1 = int(start * RATE), min(n, int((start + dur) * RATE))
        if i1 - i0 < 512:
            continue
        m = i1 - i0
        shout = shape_noise(m, lambda f: bump(f, f1, 130) + 0.7 * bump(f, f2, 220) + 0.25 * bump(f, 2800, 500))
        env = np.sin(np.pi * np.linspace(0, 1, m)) ** 0.7
        crowd[i0:i1] += shout / (np.max(np.abs(shout)) + 1e-9) * env * rng.uniform(0.3, 1)
    # Corps de la clameur : bruit large qui gonfle puis retombe, plus brillant au sommet.
    body = filtered_noise_over_time(seconds, lambda tt, f: (bump(f, 750, 350) + 0.8 * bump(f, 1500, 600))
                                    * (0.6 + 0.4 * np.interp(tt, [0, 0.5, 1.5, seconds], [0.3, 1, 0.9, 0.4])))
    whistles = np.zeros(n)
    for _ in range(3):
        i0 = int(rng.uniform(0.1, 1.2) * RATE)
        dur = rng.uniform(0.4, 0.8)
        tt = t[: int(dur * RATE)]
        f = rng.uniform(2200, 2900) + 300 * np.sin(np.pi * tt / dur)
        w = np.sin(2 * np.pi * np.cumsum(f) / RATE) * np.sin(np.pi * tt / dur)
        whistles[i0:i0 + len(w)] += w[: n - i0]
    env = envelope(t, 0.15, 1.5, 1.55)
    sig = (crowd / np.max(np.abs(crowd)) + 0.6 * body / np.max(np.abs(body)) + 0.12 * whistles) * env
    save("Foule_Acclamation.wav", sig)


def deception():
    """« Ohhh » déçu de la foule : souffle filtré sur la voyelle « o » dont le timbre descend, sans voix synthétique."""
    seconds = 1.9
    t = t_axis(seconds)
    n = len(t)
    crowd = np.zeros(n)
    for _ in range(120):
        start = rng.uniform(0, 0.35)
        dur = rng.uniform(0.9, 1.5)
        i0, i1 = int(start * RATE), min(n, int((start + dur) * RATE))
        m = i1 - i0
        if m < 512:
            continue
        drop = rng.uniform(0.7, 0.85)
        f1 = rng.uniform(420, 520)
        # Timbre qui descend : on filtre par morceaux.
        piece = filtered_noise_over_time(m / RATE, lambda tt, f, f1=f1, drop=drop, d=m / RATE:
                                         bump(f, f1 * np.interp(tt, [0, d], [1, drop]), 90)
                                         + 0.5 * bump(f, 850 * np.interp(tt, [0, d], [1, drop]), 130), hop=512)
        piece = np.resize(piece, m)
        env = np.interp(np.linspace(0, 1, m), [0, 0.12, 0.6, 1], [0, 1, 0.7, 0])
        crowd[i0:i1] += piece / (np.max(np.abs(piece)) + 1e-9) * env * rng.uniform(0.3, 1)
    sig = crowd * envelope(t, 0.1, 0.8, 1.0)
    save("Foule_Deception.wav", sig)


# --- Oiseaux ---

def chant():
    seconds = 0.9
    t = t_axis(seconds)
    sig = np.zeros(len(t))
    for k, start in enumerate([0.0, 0.18, 0.34, 0.52]):
        dur = 0.11 if k < 3 else 0.2
        i0 = int(start * RATE)
        tt = t[: int(dur * RATE)]
        f = np.interp(tt, [0, dur], [3800, 5200] if k % 2 == 0 else [5000, 3300])
        tone = np.sin(2 * np.pi * np.cumsum(f) / RATE) * np.sin(np.pi * tt / dur) ** 2
        tone *= 1 + 0.3 * np.sin(2 * np.pi * 60 * tt)  # léger trille
        sig[i0:i0 + len(tone)] += tone
    save("Oiseau_Chant.wav", sig)


def effraye():
    seconds = 1.2
    t = t_axis(seconds)
    sig = np.zeros(len(t))
    # Cri : son rauque (modulation de fréquence) qui monte puis retombe.
    tt = t[: int(0.35 * RATE)]
    f = np.interp(tt, [0, 0.1, 0.35], [1600, 2600, 1900])
    cry = np.sign(np.sin(2 * np.pi * np.cumsum(f + 300 * np.sin(2 * np.pi * 90 * tt)) / RATE)) * 0.5
    cry *= np.sin(np.pi * tt / 0.35)
    sig[: len(cry)] += cry
    # Battements d'ailes : souffles courts et rapides.
    flap = shape_noise(int(0.06 * RATE), lambda f: bump(f, 600, 400))
    flap *= np.sin(np.pi * np.arange(len(flap)) / len(flap))
    for k in range(9):
        i = int((0.25 + k * 0.085) * RATE)
        if i + len(flap) < len(sig):
            sig[i:i + len(flap)] += flap / np.max(np.abs(flap)) * (1 - k / 10)
    save("Oiseau_Effraye.wav", sig)


# --- Feu d'artifice et écran ---

def feu_artifice():
    seconds = 2.6
    t = t_axis(seconds)
    boom = np.sin(2 * np.pi * np.cumsum(np.interp(t, [0, 0.4], [90, 40])) / RATE) * np.exp(-t / 0.25)
    blast = shape_noise(len(t), lambda f: 1 / (1 + f / 300)) * np.exp(-t / 0.12)
    crackle = np.zeros(len(t))
    for _ in range(180):
        i = int(rng.uniform(0.35, 2.4) * RATE)
        k = int(0.004 * RATE)
        if i + k < len(t):
            crackle[i:i + k] += rng.standard_normal(k) * np.exp(-np.arange(k) / (0.001 * RATE)) * rng.uniform(0.2, 1)
    crackle *= np.interp(t, [0, 0.4, 2.6], [0, 1, 0.2])
    sig = boom * 1.0 + blast / np.max(np.abs(blast)) * 0.6 + crackle / np.max(np.abs(crackle)) * 0.45
    save("Feu_Artifice.wav", sig)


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
    if "--foule-synthese" in sys.argv:
        murmure()
        applaudissements()
        acclamation()
        deception()
    chant()
    effraye()
    feu_artifice()
    ecran_dix()
    ecran_fin()
