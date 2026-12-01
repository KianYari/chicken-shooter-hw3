"""Synthesizes every sound and music loop into Assets/Audio. Run from the project root: python3 Tools/make_audio.py"""
import math
import random
import struct
import wave
from pathlib import Path

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Audio"
RATE = 22050
rng = random.Random(3)


def samples(seconds):
    return [0.0] * int(seconds * RATE)


def osc(shape, phase):
    p = phase % 1.0
    if shape == "sine":
        return math.sin(p * math.tau)
    if shape == "square":
        return 1.0 if p < 0.5 else -1.0
    if shape == "triangle":
        return 4.0 * abs(p - 0.5) - 1.0
    return 2.0 * p - 1.0  # saw


def tone(out, start, seconds, f0, f1=None, shape="square", volume=0.3, attack=0.005, curve=1.6):
    """Adds a note whose pitch slides from f0 to f1."""
    f1 = f0 if f1 is None else f1
    first, count, phase = int(start * RATE), int(seconds * RATE), 0.0
    for i in range(count):
        if first + i >= len(out):
            break
        t = i / count
        phase += (f0 + (f1 - f0) * t) / RATE
        envelope = min(1.0, i / (attack * RATE + 1)) * (1.0 - t) ** curve
        out[first + i] += osc(shape, phase) * envelope * volume


def noise(out, start, seconds, volume=0.5, cutoff0=6000, cutoff1=200, curve=2.0):
    """Adds low passed noise whose filter closes over time."""
    first, count, last = int(start * RATE), int(seconds * RATE), 0.0
    for i in range(count):
        if first + i >= len(out):
            break
        t = i / count
        cutoff = cutoff0 + (cutoff1 - cutoff0) * t
        a = 1.0 - math.exp(-math.tau * cutoff / RATE)
        last += a * (rng.uniform(-1, 1) - last)
        out[first + i] += last * (1.0 - t) ** curve * min(1.0, i / 40) * volume


def bandpass(signal, freq, q):
    w = math.tau * freq / RATE
    alpha = math.sin(w) / (2 * q)
    b0, a0, a1, a2 = alpha, 1 + alpha, -2 * math.cos(w), 1 - alpha
    x1 = x2 = y1 = y2 = 0.0
    result = []
    for x in signal:
        y = (b0 * x - b0 * x2 - a1 * y1 - a2 * y2) / a0
        x1, x2, y1, y2 = x, x1, y, y1
        result.append(y)
    return result


def cluck(syllables, length):
    """A chicken voice: short pitched bursts passed through two formants."""
    raw = samples(length)
    for start, seconds, f0, f1 in syllables:
        tone(raw, start, seconds, f0, f1, "saw", 0.9, 0.008, 0.7)
        noise(raw, start, seconds * 0.4, 0.25, 5000, 2000)
    low, high = bandpass(raw, 950, 4), bandpass(raw, 2300, 5)
    return [a * 1.6 + b * 1.2 for a, b in zip(low, high)]


def save(name, signal, peak=0.8):
    top = max(1e-6, max(abs(v) for v in signal))
    gain = min(1.0, peak / top)
    OUT.mkdir(parents=True, exist_ok=True)
    with wave.open(str(OUT / f"{name}.wav"), "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(RATE)
        f.writeframes(b"".join(struct.pack("<h", int(v * gain * 32767)) for v in signal))


def effects():
    for name, f0, f1, extra in (("laser1", 950, 260, 0), ("laser2", 1200, 360, 6), ("laser3", 1500, 480, 11)):
        s = samples(0.13)
        tone(s, 0, 0.13, f0, f1, "square", 0.22)
        if extra:
            tone(s, 0, 0.13, f0 + extra * 12, f1 + extra * 8, "triangle", 0.2)
        save(name, s, 0.35)

    s = samples(0.7)
    noise(s, 0, 0.7, 0.5, 400, 5000, 0.8)
    tone(s, 0, 0.7, 120, 700, "saw", 0.25, 0.05, 0.8)
    save("missile_launch", s, 0.6)

    s = samples(1.8)
    noise(s, 0, 1.8, 1.0, 4000, 60, 2.0)
    tone(s, 0, 1.4, 90, 28, "sine", 0.9, 0.002, 1.4)
    tone(s, 0.05, 0.5, 160, 40, "square", 0.25)
    save("explosion_big", s, 0.95)

    s = samples(0.45)
    noise(s, 0, 0.45, 0.9, 3500, 150, 2.2)
    tone(s, 0, 0.3, 110, 40, "sine", 0.5)
    save("explosion_small", s, 0.6)

    s = samples(0.4)
    tone(s, 0, 0.4, 420, 70, "square", 0.4)
    noise(s, 0, 0.25, 0.5, 3000, 300)
    save("hit", s, 0.7)

    s = samples(0.12)
    noise(s, 0, 0.1, 0.8, 7000, 1500, 3.0)
    tone(s, 0, 0.06, 700, 250, "triangle", 0.3)
    save("egg_crack", s, 0.45)

    save("cluck_lay", cluck([(0.0, 0.07, 520, 430), (0.1, 0.09, 600, 400)], 0.22), 0.4)
    save("cluck_death", cluck([(0.0, 0.08, 500, 620), (0.1, 0.08, 640, 700), (0.2, 0.28, 900, 380)], 0.5), 0.6)

    s = samples(0.3)
    for i, f in enumerate((660, 880, 1320)):
        tone(s, i * 0.06, 0.14, f, None, "triangle", 0.5)
    save("pickup_food", s, 0.55)

    s = samples(0.55)
    for i, f in enumerate((523, 659, 784, 1047, 1319)):
        tone(s, i * 0.07, 0.2, f, None, "square", 0.2)
        tone(s, i * 0.07, 0.2, f * 2, None, "sine", 0.2)
    save("pickup_gift", s, 0.6)

    s = samples(0.28)
    tone(s, 0, 0.28, 240, 90, "saw", 0.3)
    noise(s, 0, 0.2, 0.3, 1500, 200)
    save("boss_attack", s, 0.45)

    s = samples(1.3)
    for i in range(13):
        tone(s, i * 0.09, 0.2, 150 - i * 6 + (i % 2) * 40, 90, "saw", 0.5, 0.02, 0.6)
    noise(s, 0, 1.3, 0.4, 1800, 200, 1.0)
    save("boss_roar", s, 0.85)

    s = samples(2.4)
    for start, f, length in ((0, 523, .2), (.2, 523, .2), (.4, 523, .2), (.6, 659, .5), (1.1, 587, .3), (1.4, 784, 1.0)):
        tone(s, start, length, f, None, "square", 0.2, 0.01, 0.8)
        tone(s, start, length, f / 2, None, "triangle", 0.35, 0.01, 0.8)
    save("victory", s, 0.7)

    s = samples(2.0)
    for i, f in enumerate((392, 370, 330, 262)):
        tone(s, i * 0.4, 0.8 if i == 3 else 0.4, f, f * 0.97, "triangle", 0.5, 0.01, 0.8)
    save("game_over", s, 0.7)


def note(semitones):
    return 220.0 * 2 ** (semitones / 12)


def music(name, bpm, chords, melody, drive):
    """A loop of one bar per chord: bass, arpeggio, melody and drums."""
    beat = 60.0 / bpm
    s = samples(len(chords) * 4 * beat)
    for bar, (root, third, fifth) in enumerate(chords):
        base = bar * 4 * beat
        for step in range(8):
            at = base + step * beat / 2
            tone(s, at, beat / 2, note(root - 12), None, "triangle", 0.35 if step % 2 == 0 else 0.22, 0.01, 0.9)
            arp = (root, third, fifth, third)[step % 4] + 12
            tone(s, at, beat / 2.2, note(arp), None, "square", 0.05, 0.005, 1.5)
            noise(s, at, 0.05, 0.12 if step % 2 else 0.07, 9000, 6000, 3.0)
            if drive or step % 4 == 0:
                if step % 2 == 0:
                    tone(s, at, 0.14, 130, 45, "sine", 0.55, 0.002, 1.5)
            if step in (2, 6):
                noise(s, at, 0.14, 0.28, 5000, 1200, 2.5)
        for position, pitch, length in melody[bar % len(melody)]:
            tone(s, base + position * beat, length * beat, note(pitch + 12), None, "square", 0.09, 0.02, 0.9)
            tone(s, base + position * beat, length * beat, note(pitch + 12) * 1.004, None, "triangle", 0.12, 0.02, 0.9)
    save(name, s, 0.7)


def soundtrack():
    c, f, g, am = (3, 7, 10), (-4, 0, 3), (-2, 2, 5), (0, 3, 7)
    music("music_menu", 92, [c, am, f, g] * 2,
          [[(0, 10, 1.5), (2, 7, 2)], [(0, 7, 1), (1, 12, 3)], [(0, 8, 2), (2, 3, 2)], [(0, 5, 3)]], False)
    music("music_level1", 124, [c, g, am, f] * 2,
          [[(0, 7, 1), (1, 10, 1), (2, 15, 2)], [(0, 14, 1.5), (2, 10, 1), (3, 5, 1)],
           [(0, 12, 1), (1, 7, 1), (2, 3, 2)], [(0, 8, 2), (2, 12, 1), (3, 10, 1)]], True)
    dm, bb = (5, 8, 12), (1, 5, 8)
    music("music_level2", 134, [am, am, f, g, am, dm, bb, g],
          [[(0, 0, 0.5), (0.5, 3, 0.5), (1, 7, 1), (2.5, 5, 1.5)], [(0, 3, 1), (1, 0, 3)],
           [(0, 8, 1), (1, 7, 1), (2, 3, 2)], [(0, 5, 1), (1.5, 2, 2)]], True)
    am2, bf, gm = (0, 3, 7), (1, 5, 8), (-2, 1, 5)
    music("music_level3", 150, [am2, bf, am2, gm, am2, bf, f, bf],
          [[(0, 12, 0.5), (0.5, 13, 0.5), (1, 12, 1), (2, 7, 2)], [(0, 13, 1), (1, 8, 1), (2, 5, 2)],
           [(0, 3, 0.5), (0.5, 7, 0.5), (1, 12, 0.5), (1.5, 15, 2.5)], [(0, 10, 2), (2, 13, 2)]], True)


if __name__ == "__main__":
    effects()
    soundtrack()
