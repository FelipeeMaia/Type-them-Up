"""Generates the sprites and sounds used by Type'm'up.
Needs: pip install pillow numpy soundfile. Run from the project root."""
import os
import numpy as np
import soundfile as sf
from PIL import Image, ImageDraw, ImageFilter

ART, AUDIO, SR = "Assets/Project/Art", "Assets/Project/Audio", 44100
os.makedirs(ART, exist_ok=True); os.makedirs(AUDIO, exist_ok=True)
rng = np.random.default_rng(7)

# ---------- art ----------
def poly(name, size, shapes, ss=8):
    img = Image.new("RGBA", (size * ss, size * ss), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    for pts, color in shapes:
        d.polygon([(x * size * ss, y * size * ss) for x, y in pts], fill=color)
    # Transparent pixels keep the ship colour, so edges do not turn dark.
    out = img.resize((size, size), Image.LANCZOS)
    out.save(f"{ART}/{name}.png")

hull = [(.5, .04), (.95, .93), (.5, .80), (.05, .93)]
left, right = [(.5, .04), (.5, .80), (.05, .93)], [(.5, .04), (.95, .93), (.5, .80)]
poly("PlayerShip", 256, [(left, "#12E4FF"), (right, "#00B4D8"), ([(.5, .80), (.95, .93), (.5, .88), (.05, .93)], "#036E8C"),
                         ([(.5, .30), (.66, .66), (.5, .60), (.34, .66)], "#0B1026"), ([(.5, .34), (.5, .58), (.39, .62)], "#1D3A6B")])
poly("EnemyShip", 256, [([(.5, .96), (.04, .10), (.5, .22)], "#FF4348"), ([(.5, .96), (.96, .10), (.5, .22)], "#D81E34"),
                        ([(.04, .10), (.5, .22), (.96, .10), (.5, .10)], "#7D0F24"),
                        ([(.5, .72), (.34, .36), (.5, .42), (.66, .36)], "#1A0612"), ([(.5, .66), (.5, .44), (.39, .40)], "#5B1230")])
poly("PlayerShipFlash", 256, [(hull, "white")])
poly("EnemyShipFlash", 256, [([(.5, .96), (.04, .10), (.96, .10)], "white")])

def save_alpha(name, a):
    a = np.clip(a, 0, 1)
    rgba = np.full(a.shape + (4,), 255, np.uint8); rgba[..., 3] = (a * 255).astype(np.uint8)
    Image.fromarray(rgba, "RGBA").save(f"{ART}/{name}.png")

def grid(w, h=None):
    h = h or w
    return np.meshgrid(np.linspace(-1, 1, w), np.linspace(-1, 1, h))

x, y = grid(128); r = np.hypot(x, y)
save_alpha("Glow", (1 - r).clip(0) ** 2)
save_alpha("Dot", (1 - r) * 24)
x, y = grid(256); r = np.hypot(x, y)
save_alpha("Ring", np.exp(-((r - .86) / .045) ** 2))
save_alpha("Square", np.minimum(1 - abs(x), 1 - abs(y)) * 60)
x, y = grid(64, 128)
save_alpha("Bolt", (1 - np.hypot(x * 1.15, y)).clip(0) * 3)
x, y = grid(96); q = np.hypot((abs(x) - .5).clip(0), (abs(y) - .5).clip(0))
save_alpha("Panel", (.5 - q) * 40)
x, y = grid(256); save_alpha("Edge", (np.maximum(abs(x), abs(y)) - .45).clip(0) ** 1.6 * 2.2)

top, bottom = np.array([24, 10, 46]), np.array([122, 52, 158])
t = np.linspace(0, 1, 512)[:, None] ** 1.25
Image.fromarray(np.repeat((top + (bottom - top) * t)[:, None, :], 8, 1).astype(np.uint8), "RGB").save(f"{ART}/Background.png")

def icon(name, draw, n=128, ss=6):
    img = Image.new("RGBA", (n * ss, n * ss), (255, 255, 255, 0)); draw(ImageDraw.Draw(img), n * ss)
    img.resize((n, n), Image.LANCZOS).save(f"{ART}/{name}.png")
def speaker(d, s): d.polygon([(a * s, b * s) for a, b in [(.12, .38), (.28, .38), (.5, .18), (.5, .82), (.28, .62), (.12, .62)]], fill="white")
def sound_on(d, s):
    speaker(d, s)
    for k in (.17, .32): d.arc([(.5 - k) * s, (.5 - k) * s, (.5 + k + .06) * s, (.5 + k) * s], -48, 48, fill="white", width=int(.07 * s))
def sound_off(d, s):
    speaker(d, s)
    for a, b in ((.38, .62), (.62, .38)): d.line([.62 * s, a * s, .88 * s, b * s], fill="white", width=int(.08 * s))
def pause(d, s):
    for a in (.24, .58): d.rectangle([a * s, .2 * s, (a + .18) * s, .8 * s], fill="white")
Image.new("RGBA", (8, 8), "white").save(f"{ART}/White.png")
icon("IconSoundOn", sound_on); icon("IconSoundOff", sound_off); icon("IconPause", pause)

# ---------- audio ----------
def tt(sec): return np.arange(int(SR * sec)) / SR
def sweep(f0, f1, sec, curve=1.0):
    t = tt(sec); f = f0 * (f1 / f0) ** ((t / sec) ** curve); return 2 * np.pi * np.cumsum(f) / SR
def env(n, attack=.002, power=4.0):
    a = max(1, int(attack * SR)); e = np.exp(-power * np.arange(n) / n); e[:a] *= np.linspace(0, 1, a); e[-200:] *= np.linspace(1, 0, 200); return e
def lowpass(s, cut):
    f = np.fft.rfftfreq(len(s), 1 / SR); return np.fft.irfft(np.fft.rfft(s) / np.sqrt(1 + (f / cut) ** 6), len(s))
def highpass(s, cut): return s - lowpass(s, cut)
def square(p): return np.tanh(3 * np.sin(p))
def saw(p): return 2 * ((p / (2 * np.pi)) % 1) - 1
def noise(n): return rng.uniform(-1, 1, n)
def mix(*parts):
    out = np.zeros(max(int(o * SR) + len(s) for o, s in parts))
    for o, s in parts: i = int(o * SR); out[i:i + len(s)] += s
    return out
def write(name, s, peak=.85):
    s = s - s.mean(axis=0); sf.write(f"{AUDIO}/{name}.wav", s / np.abs(s).max() * peak, SR, subtype="PCM_16")

for i, k in enumerate((1.0, 1.09, .93, 1.17)):
    p = sweep(1500 * k, 420 * k, .085, .6); n = len(p)
    write(f"Shot{i + 1}", lowpass(square(p) * env(n, .001, 5), 5200) + .35 * highpass(noise(n), 5000) * env(n, .0005, 22))
for i, k in enumerate((1.0, .84, 1.14)):
    n = int(.05 * SR); write(f"Hit{i + 1}", lowpass(noise(n), 2600 * k) * env(n, .0005, 9) + .8 * np.sin(sweep(300 * k, 120 * k, .05)) * env(n, .001, 6))
for i, k in enumerate((1.0, .86, 1.15)):
    n = int(.6 * SR); crack = int(.09 * SR)
    body = lowpass(noise(n), 950 * k) * env(n, .001, 6) * 2.4
    boom = np.sin(sweep(170 * k, 38 * k, .6, .45)) * env(n, .002, 5) * 1.3
    write(f"Explosion{i + 1}", np.tanh(mix((0, body), (0, boom), (0, highpass(noise(crack), 2500) * env(crack, .0005, 7) * .8)) * 1.3))
buzz = saw(sweep(118, 104, .075)); write("Error", lowpass(mix((0, buzz * env(len(buzz), .002, 2)), (.095, buzz * .8 * env(len(buzz), .002, 3))), 1100))
b1, b2 = np.sin(sweep(990, 990, .045)), np.sin(sweep(1485, 1485, .09)); write("Lock", mix((0, b1 * env(len(b1), .002, 3)), (.045, b2 * env(len(b2), .002, 5))))
n = int(.8 * SR); write("Damage", np.tanh(2.2 * (np.sin(sweep(130, 32, .8, .5)) * env(n, .001, 4) + .5 * lowpass(noise(n), 700) * env(n, .001, 5) + .32 * lowpass(saw(sweep(620, 150, .8, .8)), 1800) * env(n, .004, 4))))
def pluck(f, sec, power=5, kind=square, cut=4200): p = sweep(f, f, sec); return lowpass(kind(p), cut) * env(len(p), .003, power)
A = 220.0
def note(semi): return A * 2 ** (semi / 12)
def bell(f, sec): t = tt(sec); return (np.sin(2 * np.pi * f * t) + .4 * np.sin(2 * np.pi * f * 2.76 * t) * np.exp(-9 * t)) * env(len(t), .001, 6)
write("Combo", mix(*[(i * .055, bell(note(s + 24), .5) * .7) for i, s in enumerate((0, 4, 7, 12))]))
write("Wave", mix(*[(i * .11, pluck(note(s), .42 if i < 3 else .8, 4)) for i, s in enumerate((0, 7, 12, 19))]))
write("GameOver", mix(*[(i * .24, (lowpass(saw(sweep(note(s), note(s) * .985, 1.0)) + saw(sweep(note(s) * 1.008, note(s), 1.0)), 1500)) * env(SR, .006, 4)) for i, s in enumerate((12, 8, 3, 0, -12))]))
write("Record", mix(*[(i * .09, bell(note(s + 12), .8)) for i, s in enumerate((0, 4, 7, 12, 16, 19, 24))]))
n = int(.55 * SR); write("Start", highpass(noise(n), 900) * np.linspace(0, 1, n) ** 2 * env(n, .1, 1) * .5 + lowpass(saw(sweep(110, 880, .55, 1.6)), 2600) * env(n, .02, 1.2) * .6)
n = int(.035 * SR); write("Click", np.sin(sweep(720, 380, .035)) * env(n, .001, 5) + .2 * noise(n) * env(n, .0005, 20)); write("Hover", np.sin(sweep(520, 560, .03)) * env(int(.03 * SR), .003, 4), .4)

# Music: 16 bars, A minor, 124 BPM. Tails wrap around so the loop is seamless.
beat = 60 / 124; total = int(round(64 * beat * SR)); music = np.zeros((total, 2))
def put(s, at, gain, pan=0.0):
    idx = (int(at * SR) + np.arange(len(s))) % total
    music[idx, 0] += s * gain * (1 - max(0, pan)); music[idx, 1] += s * gain * (1 + min(0, pan))
kick = np.sin(sweep(150, 42, .24, .4)) * env(int(.24 * SR), .001, 5)
hat = highpass(noise(int(.05 * SR)), 7000) * env(int(.05 * SR), .001, 7)
n = int(.17 * SR); snare = highpass(noise(n), 1500) * env(n, .001, 6) + .5 * np.sin(sweep(230, 160, .17)) * env(n, .001, 7)
chords = [(0, 3, 7), (-4, 0, 3), (3, 7, 10), (-2, 2, 5)]
for bar in range(16):
    c = chords[bar % 4]; t0 = bar * 4 * beat; full = bar >= 4
    for k in range(3):
        for det, pan in ((.996, -.5), (1.004, .5)):
            sec = 4.4 * beat; p = sweep(note(c[k]) * det, note(c[k]) * det, sec); e = np.minimum(1, np.minimum(tt(sec) / .5, (sec - tt(sec)) / .5)); put(lowpass(saw(p), 900) * e, t0, .055, pan)
    for i in range(8): put(pluck(note(c[0] - 24 + (12 if i % 4 == 3 else 0)), beat * .46, 3, saw, 620), t0 + i * beat / 2, .30)
    pat = [0, 1, 2, 1, 0, 2, 1, 2] if bar % 2 else [0, 2, 1, 2, 0, 1, 2, 1]
    for i in range(16):
        if not full and i % 2: continue
        s = pluck(note(c[pat[i % 8]] + (24 if (i // 8 + bar // 8) % 2 else 12)), .2, 5, square, 2600)
        put(s, t0 + i * beat / 4, .075, -.35 if i % 2 else .35); put(s, t0 + i * beat / 4 + beat * .75, .026, .6 if i % 2 else -.6)
    for i in range(4):
        put(kick, t0 + i * beat, .55); put(hat, t0 + (i + .5) * beat, .13, .2)
        if full and i % 2: put(snare, t0 + i * beat, .20)
    if bar % 8 == 7:
        for i in range(4): put(snare, t0 + (3 + i / 4) * beat, .08 + i * .04)
music = np.tanh(music * 1.25); music = music / np.abs(music).max() * .8
with sf.SoundFile(f"{AUDIO}/Music.ogg", "w", SR, 2, format="OGG", subtype="VORBIS") as f:
    for i in range(0, total, 8192): f.write(music[i:i + 8192])
for f in sorted(os.listdir(AUDIO)):
    if f.endswith((".wav", ".ogg")): s, _ = sf.read(f"{AUDIO}/{f}"); print(f"{f:16}{len(s) / SR:6.2f}s rms={np.sqrt((s ** 2).mean()):.3f} peak={np.abs(s).max():.2f}")
