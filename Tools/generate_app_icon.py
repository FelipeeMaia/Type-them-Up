"""Generates the Android app icon of Type'm'up: a lit T key with an enemy ship diving at its corner.
Needs: pip install pillow numpy. Run from the project root."""
import math
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ART, FONT = "Assets/Project/Art", "Assets/Project/Fonts/Bangers.ttf"
# Android shows only the middle two thirds of an adaptive icon, so the drawing stays inside that area.
SIZE, OUT = 1296, 432
MID, VISIBLE = SIZE // 2, SIZE * 2 // 3
CYAN, CYAN_SIDE, RED, INK = (18, 228, 255), (0, 112, 146), (255, 50, 64), (20, 8, 40)
KEY, KEY_SIZE = (MID - 62, MID + 55), 490
SHIP, SHIP_SIZE, SHIP_ANGLE = (MID + 162, MID - 160), 265, 45
# Same shapes as EnemyShip in generate_art_audio.py.
ENEMY = [([(.5, .96), (.04, .10), (.5, .22)], "#FF4348"), ([(.5, .96), (.96, .10), (.5, .22)], "#D81E34"),
         ([(.04, .10), (.5, .22), (.96, .10), (.5, .10)], "#7D0F24"),
         ([(.5, .72), (.34, .36), (.5, .42), (.66, .36)], "#1A0612"), ([(.5, .66), (.5, .44), (.39, .40)], "#5B1230")]

def layer(): return Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))

def gradient(top, bottom):
    t = np.linspace(0, 1, SIZE)[:, None]
    rows = np.array(top) + (np.array(bottom) - np.array(top)) * t
    return Image.fromarray(np.repeat(rows[:, None, :], SIZE, 1).astype(np.uint8)).convert("RGBA")

def glow(img, center, radius, color, strength):
    y, x = np.mgrid[0:SIZE, 0:SIZE]
    light = np.zeros((SIZE, SIZE, 4), np.uint8); light[..., :3] = color
    light[..., 3] = (1 - np.hypot(x - center[0], y - center[1]) / radius).clip(0) ** 2 * strength * 255
    return Image.alpha_composite(img, Image.fromarray(light))

def key(img, center, size):
    x, y, w, h, depth = *center, size / 2, size * .49, int(size * .98 * .13)
    d = ImageDraw.Draw(img)
    d.rounded_rectangle((x - w, y - h + depth, x + w, y + h + depth), int(size * .17), fill=CYAN_SIDE)
    d.rounded_rectangle((x - w, y - h, x + w, y + h), int(size * .17), fill=CYAN)
    font = ImageFont.truetype(FONT, int(size * .98)); box = d.textbbox((0, 0), "T", font=font)
    d.text((x - size * .05 - (box[0] + box[2]) / 2, y + size * .02 - (box[1] + box[3]) / 2), "T", font=font, fill=(20, 14, 46))
    return img

def ship(center, size, angle, shapes=ENEMY):
    img = layer(); d = ImageDraw.Draw(img); c, s = math.cos(math.radians(angle)), math.sin(math.radians(angle))
    for points, color in shapes:
        local = [((a - .5) * size, (b - .52) * size) for a, b in points]
        d.polygon([(center[0] + u * c - v * s, center[1] + u * s + v * c) for u, v in local], fill=color)
    return img

def outline(img, width, color):
    n = SIZE // 3; solid = np.array(img.getchannel("A").resize((n, n))) > 127; grown = solid.copy()
    for a in np.linspace(0, math.tau, 48, endpoint=False):
        grown |= np.roll(solid, (round(width / 3 * math.sin(a)), round(width / 3 * math.cos(a))), (0, 1))
    mask = Image.fromarray((grown * 255).astype(np.uint8)).resize((SIZE, SIZE), Image.BICUBIC)
    mask = mask.filter(ImageFilter.GaussianBlur(3)).point(lambda v: max(0, min(255, (v - 90) * 4)))
    back = Image.new("RGBA", (SIZE, SIZE), color + (0,)); back.putalpha(mask)
    return Image.alpha_composite(back, img)

background = glow(glow(gradient((38, 14, 72), (140, 58, 180)), KEY, 600, CYAN, .55), SHIP, 380, RED, .9)
foreground = Image.alpha_composite(key(layer(), KEY, KEY_SIZE), outline(ship(SHIP, SHIP_SIZE, SHIP_ANGLE), 24, INK))
background.convert("RGB").resize((OUT, OUT), Image.LANCZOS).save(f"{ART}/AppIconBackground.png")
foreground.resize((OUT, OUT), Image.LANCZOS).save(f"{ART}/AppIconForeground.png")

# Themed icons use only the transparency: the letter, the cockpit and the edge of the ship are cut out.
def alpha(img): return np.array(img.getchannel("A")).astype(float) / 255

letter = np.array(foreground)[..., :3].max(2) < 60
cap = alpha(key(layer(), KEY, KEY_SIZE)); side = np.array(key(layer(), KEY, KEY_SIZE))[..., 0:3]
cap[(side[..., 1] > 80) & (side[..., 1] < 170)] *= .55
cap[letter] = 0
hull = ship(SHIP, SHIP_SIZE, SHIP_ANGLE, [([(.5, .96), (.04, .10), (.96, .10)], "white")])
cockpit = ship(SHIP, SHIP_SIZE, SHIP_ANGLE, [ENEMY[3]])
shape = np.maximum(cap * (1 - alpha(outline(hull, 24, INK))), alpha(hull) * (1 - alpha(cockpit)))
themed = np.full((SIZE, SIZE, 4), 255, np.uint8); themed[..., 3] = shape * 255
Image.fromarray(themed).resize((OUT, OUT), Image.LANCZOS).save(f"{ART}/AppIconMonochrome.png")

# Flat version for launchers without adaptive icons.
edge = (SIZE - VISIBLE) // 2
flat = Image.alpha_composite(background, foreground).crop((edge, edge, edge + VISIBLE, edge + VISIBLE))
corners = Image.new("L", flat.size, 0)
ImageDraw.Draw(corners).rounded_rectangle((0, 0, VISIBLE - 1, VISIBLE - 1), VISIBLE // 5, fill=255)
flat.putalpha(corners); flat.resize((OUT, OUT), Image.LANCZOS).save(f"{ART}/AppIcon.png")
