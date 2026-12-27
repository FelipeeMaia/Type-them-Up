"""Generates the ships, shots and coin used by the skin shop.
Needs: pip install pillow. Run from the project root."""
import os
from PIL import Image, ImageChops, ImageDraw

OUT = "Assets/Project/Art/Skins"
SHIP, SHOT, SS = 256, 128, 8
N = SHIP * SS
os.makedirs(OUT, exist_ok=True)

def mirror(points): return [(1 - x, y) for x, y in points]

def bezier(a, b, c, d, steps=24):
    points = []
    for i in range(steps + 1):
        t = i / steps; u = 1 - t
        points.append(tuple(u**3*a[k] + 3*u*u*t*b[k] + 3*u*t*t*c[k] + t**3*d[k] for k in (0, 1)))
    return points

class Shape:
    """Draws in 0..1 coordinates, nose at the top: that is where shots leave from."""
    def __init__(self):
        self.image = Image.new("RGBA", (N, N)); self.draw = ImageDraw.Draw(self.image)
    def poly(self, points, color): self.draw.polygon([(x*N, y*N) for x, y in points], fill=color); return self
    def both(self, points, left, right): return self.poly(points, left).poly(mirror(points), right)
    def line(self, points, color, width): self.draw.line([(x*N, y*N) for x, y in points], fill=color, width=int(width*N), joint="curve"); return self
    def dot(self, x, y, r, color): self.draw.ellipse([(x-r)*N, (y-r)*N, (x+r)*N, (y+r)*N], fill=color); return self
    def round(self, x0, y0, x1, y1, r, color): self.draw.rounded_rectangle([x0*N, y0*N, x1*N, y1*N], r*N, fill=color); return self
    def clip(self, points, paint):
        layer = Shape(); paint(layer)
        mask = Image.new("L", (N, N)); ImageDraw.Draw(mask).polygon([(x*N, y*N) for x, y in points], fill=255)
        layer.image.putalpha(ImageChops.multiply(layer.image.getchannel("A"), mask))
        self.image.alpha_composite(layer.image); return self
    def save(self, name, size):
        out = self.image.resize((size, size), Image.LANCZOS); out.save(f"{OUT}/{name}.png"); return out

# ---------- ships ----------
def paper_plane():
    s, wing = Shape(), [(.5, .04), (.05, .86), (.41, .75)]
    s.both(wing, "#FFFFFF", "#DAD6F2")
    def rules(layer):
        for i in range(7): layer.line([(0, .33+i*.085), (1, .33+i*.085)], "#8FB8FF", .009)
    s.clip(wing, rules).clip(mirror(wing), rules)
    return s.both([(.5, .04), (.41, .75), (.5, .95)], "#B4AEDA", "#8078B4")

def fountain_pen():
    s = Shape()
    s.poly([(.34, .80), (.66, .80), (.63, .97), (.37, .97)], "#3B2A7A").poly([(.5, .80), (.66, .80), (.63, .97), (.5, .97)], "#271A57")
    half = [(.5, .03)] + bezier((.5, .03), (.44, .26), (.20, .40), (.17, .60)) + bezier((.17, .60), (.22, .72), (.31, .74), (.32, .84)) + [(.5, .84)]
    s.both(half, "#FFDC66", "#E3A024").poly([(.32, .84), (.68, .84), (.67, .885), (.33, .885)], "#9A5F10")
    return s.line([(.5, .10), (.5, .56)], "#5A3208", .016).dot(.5, .57, .055, "#3A1F06")

def pixel():
    rows = [".....X.....", ".....X.....", "....XXX....", "....XXX....", "...XXOXX...", "...XOOOX...",
            "X..XXOXX..X", "X.XXXXXXX.X", "XXXXXXXXXXX", "XXX.XXX.XXX", "X....X....X"]
    s, cell = Shape(), .92 / 11
    for j, row in enumerate(rows):
        for i, char in enumerate(row):
            if char == ".": continue
            x, y = .04 + i*cell, .04 + j*cell
            color = "#0B2A1A" if char == "O" else "#6BFF8A" if i < 5 else "#C8FFD0" if i == 5 else "#2FC45A"
            s.draw.rectangle([round(x*N), round(y*N), round((x+cell)*N), round((y+cell)*N)], fill=color)
    return s

def falcon():
    s = Shape()
    s.both([(.44, .78), (.27, .97), (.45, .92)], "#2C5FE0", "#1C3FA6")
    s.both([(.42, .60), (.03, .32), (.07, .54), (.42, .86)], "#5C9BFF", "#2F66E8")
    s.both([(.03, .32), (.07, .54), (.15, .605), (.12, .385)], "#FFFFFF", "#CFDDFF")
    s.both([(.5, .04), (.40, .44), (.40, .88), (.5, .94)], "#8FBCFF", "#3E78F2")
    return s.poly([(.5, .24), (.575, .56), (.5, .50), (.425, .56)], "#0B1026").poly([(.5, .29), (.5, .48), (.449, .52)], "#1D3A6B")

def manta():
    # Pink instead of purple, so it stands out from the background.
    s = Shape()
    wing = [(.5, .04)] + bezier((.5, .04), (.40, .30), (.16, .34), (.02, .70)) + bezier((.02, .70), (.16, .60), (.30, .62), (.40, .74)) + [(.5, .72)]
    edge = bezier((.02, .70), (.16, .60), (.30, .62), (.40, .74)) + [(.5, .72), (.5, .66)] + bezier((.40, .68), (.30, .56), (.16, .56), (.02, .70))
    s.poly([(.46, .68), (.54, .68), (.5, .98)], "#D13C97").both(wing, "#FFB0E1", "#F768BD").both(edge, "#C93690", "#962368")
    return s.both([(.42, .33), (.35, .42), (.42, .45)], "#3A0B2B", "#3A0B2B")

def crystal():
    s = Shape()
    s.poly([(.17, .46), (.06, .70), (.17, .95)], "#D9F6FF").poly([(.17, .46), (.27, .68), (.17, .95)], "#F0B8FF")
    s.poly([(.83, .46), (.73, .68), (.83, .95)], "#BDEBFF").poly([(.83, .46), (.94, .70), (.83, .95)], "#A78CFF")
    s.poly([(.5, .04), (.29, .52), (.43, .46)], "#FFFFFF").poly([(.5, .04), (.43, .46), (.57, .46)], "#CFF3FF").poly([(.5, .04), (.57, .46), (.71, .52)], "#F3C2FF")
    return s.poly([(.29, .52), (.43, .46), (.5, .96)], "#BCE9FF").poly([(.43, .46), (.57, .46), (.5, .96)], "#F9DDFF").poly([(.57, .46), (.71, .52), (.5, .96)], "#9C86FF")

def phantom():
    s, neon, soft = Shape(), "#DFFF3D", "#A9C233"
    hull = [(.5, .045), (.955, .77), (.81, .91), (.66, .76), (.5, .93), (.34, .76), (.19, .91), (.045, .77)]
    s.poly(hull, "#120A22").poly(hull[:5], "#0A0515").line(hull + hull[:2], neon, .042)
    return s.line([(.5, .30), (.5, .72)], neon, .024).line([(.5, .30), (.34, .76)], soft, .016).line([(.5, .30), (.66, .76)], soft, .016)

# ---------- shots ----------
def paper_shot(): return Shape().both([(.5, .06), (.24, .94), (.5, .76)], "#FFFFFF", "#B9B4E6")
def ink_shot():
    drop = [(.5, .06)] + bezier((.5, .06), (.55, .35), (.76, .5), (.76, .68)) + bezier((.76, .68), (.76, 1.03), (.24, 1.03), (.24, .68)) + bezier((.24, .68), (.24, .5), (.45, .35), (.5, .06))
    return Shape().poly(drop, "#7C6BFF").dot(.41, .68, .07, "#E3DEFF")
def pixel_shot(): return Shape().poly([(.36, .08), (.64, .08), (.64, .92), (.36, .92)], "#D8FFE0")
def falcon_shot(): return Shape().round(.22, .12, .36, .88, .07, "#E3EDFF").round(.64, .12, .78, .88, .07, "#E3EDFF")
def manta_shot(): return Shape().poly(bezier((.08, .74), (.24, .12), (.76, .12), (.92, .74)) + bezier((.92, .74), (.70, .44), (.30, .44), (.08, .74)), "#FFE3F5")
def crystal_shot(): return Shape().poly([(.5, .04), (.3, .5), (.5, .96)], "#FFFFFF").poly([(.5, .04), (.7, .5), (.5, .96)], "#E3B5FF")
def phantom_shot(): return Shape().round(.44, .02, .56, .98, .06, "#F6FFC0")

SKINS = {"PaperPlane": (paper_plane, paper_shot), "FountainPen": (fountain_pen, ink_shot), "Pixel": (pixel, pixel_shot),
         "Falcon": (falcon, falcon_shot), "Manta": (manta, manta_shot), "Crystal": (crystal, crystal_shot), "Phantom": (phantom, phantom_shot)}

for name, (ship, shot) in SKINS.items():
    alpha = ship().save(f"{name}Ship", SHIP).getchannel("A")
    flash = Image.new("RGBA", alpha.size, "white"); flash.putalpha(alpha); flash.save(f"{OUT}/{name}ShipFlash.png")
    shot().save(f"{name}Shot", SHOT)

# ---------- coin ----------
hexagon = [(.5, .03), (.91, .265), (.91, .735), (.5, .97), (.09, .735), (.09, .265)]
inner = [(.5 + (x-.5)*.74, .5 + (y-.5)*.74) for x, y in hexagon]
coin = Shape().poly(hexagon, "#D98A12").poly(hexagon[3:] + [hexagon[0]], "#F0A91F").poly(inner, "#FFD23C").poly(inner[3:] + [inner[0]], "#FFE98A")
coin.poly([(.5, .28), (.68, .68), (.5, .60), (.32, .68)], "#9A5A08").save("Coin", 128)
