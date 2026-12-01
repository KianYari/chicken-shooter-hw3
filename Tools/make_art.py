"""Draws every sprite of the game into Assets/Art. Run from the project root: python3 Tools/make_art.py"""
import math
import random
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Art"
S = 4  # drawn four times larger, then scaled down for smooth edges


class Canvas:
    """Drawing surface in design units. k makes a larger picture from the same coordinates."""

    def __init__(self, w, h, k=1):
        self.size = (w * k, h * k)
        self.s = S * k
        self.img = Image.new("RGBA", (w * self.s, h * self.s), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.img)

    def ellipse(self, box, fill, outline=None, width=0):
        self.d.ellipse([v * self.s for v in box], fill=fill, outline=outline, width=width * self.s)

    def poly(self, points, fill, outline=None, width=2):
        pts = [(x * self.s, y * self.s) for x, y in points]
        self.d.polygon(pts, fill=fill)
        if outline:
            self.d.line(pts + [pts[0]], fill=outline, width=width * self.s, joint="curve")

    def line(self, points, fill, width):
        self.d.line([(x * self.s, y * self.s) for x, y in points], fill=fill, width=width * self.s, joint="curve")

    def rect(self, box, fill, radius=0, outline=None, width=0):
        self.d.rounded_rectangle([v * self.s for v in box], radius * self.s, fill=fill, outline=outline, width=width * self.s)

    def save(self, name):
        self.img.resize(self.size, Image.LANCZOS).save(OUT / f"{name}.png")


def ship():
    c = Canvas(128, 140)
    c.poly([(46, 108), (64, 138), (82, 108)], (255, 140, 30, 255))
    c.poly([(54, 108), (64, 126), (74, 108)], (255, 230, 120, 255))
    c.poly([(64, 52), (4, 104), (8, 118), (54, 102)], (60, 100, 190, 255), (20, 30, 70, 255))
    c.poly([(64, 52), (124, 104), (120, 118), (74, 102)], (60, 100, 190, 255), (20, 30, 70, 255))
    c.rect((6, 78, 16, 112), (220, 60, 60, 255), 4)
    c.rect((112, 78, 122, 112), (220, 60, 60, 255), 4)
    c.poly([(64, 4), (82, 44), (86, 102), (74, 114), (54, 114), (42, 102), (46, 44)], (205, 215, 235, 255), (40, 50, 90, 255))
    c.ellipse((53, 40, 75, 76), (70, 220, 250, 255), (20, 60, 100, 255), 2)
    c.ellipse((58, 45, 66, 57), (220, 250, 255, 255))
    c.save("ship")


def wings(c, color, edge):
    for side in (-1, 1):
        x = 60 + side * 34
        c.poly([(x, 52), (x + side * 24, 40), (x + side * 21, 55), (x + side * 25, 62),
                (x + side * 17, 68), (x + side * 18, 78), (x - side * 4, 76)], color, edge)


def chicken_basic(c=None):
    own = c is None
    c = c or Canvas(120, 112)
    wings(c, (235, 235, 240, 255), (90, 80, 90, 255))
    c.ellipse((30, 40, 90, 100), (250, 248, 240, 255), (90, 80, 90, 255), 2)
    for x, y in ((52, 14), (60, 8), (68, 14)):
        c.ellipse((x - 7, y - 6, x + 7, y + 10), (225, 45, 50, 255))
    c.ellipse((38, 14, 82, 56), (255, 252, 246, 255), (90, 80, 90, 255), 2)
    for x in (51, 69):
        c.ellipse((x - 7, 25, x + 7, 39), (255, 255, 255, 255), (40, 30, 30, 255), 2)
        c.ellipse((x - 3, 30, x + 3, 37), (20, 15, 15, 255))
    c.poly([(51, 41), (69, 41), (60, 56)], (255, 175, 30, 255), (150, 80, 10, 255))
    c.ellipse((56, 53, 64, 64), (225, 45, 50, 255))
    for x in (47, 73):
        c.line([(x, 97), (x, 108)], (255, 160, 20, 255), 5)
        c.line([(x - 8, 109), (x + 8, 109)], (255, 160, 20, 255), 4)
    if own:
        c.save("chicken_basic")


def chicken_armored(c=None):
    own = c is None
    c = c or Canvas(120, 112)
    steel, dark, light = (135, 148, 165, 255), (45, 52, 66, 255), (190, 202, 215, 255)
    wings(c, (105, 116, 134, 255), dark)
    c.poly([(36, 46), (84, 46), (94, 72), (78, 100), (42, 100), (26, 72)], steel, dark, 3)
    c.poly([(46, 62), (74, 62), (68, 92), (52, 92)], light, dark)
    c.poly([(60, 2), (68, 16), (52, 16)], (240, 130, 30, 255), dark)
    c.rect((37, 14, 83, 54), steel, 14, dark, 3)
    c.rect((41, 25, 79, 38), (30, 20, 25, 255), 5)
    for x in (51, 69):
        c.ellipse((x - 5, 27, x + 5, 36), (255, 70, 40, 255))
    c.poly([(50, 42), (70, 42), (60, 58)], (230, 160, 40, 255), dark)
    for x, y in ((34, 70), (86, 70), (46, 96), (74, 96), (43, 19), (77, 19)):
        c.ellipse((x - 3, y - 3, x + 3, y + 3), light, dark, 1)
    for x in (47, 73):
        c.rect((x - 4, 99, x + 4, 108), dark)
        c.rect((x - 10, 105, x + 10, 111), steel, 2, dark, 1)
    if own:
        c.save("chicken_armored")


def chicken_alien(c=None):
    own = c is None
    c = c or Canvas(120, 112)
    purple, dark, neon = (110, 50, 160, 255), (30, 8, 50, 255), (60, 255, 170, 255)
    for side in (-1, 1):
        x = 60 + side * 26
        c.poly([(x, 52), (x + side * 32, 30), (x + side * 24, 52), (x + side * 33, 62),
                (x + side * 18, 66), (x + side * 22, 82), (x, 74)], (70, 25, 110, 255), neon)
    c.poly([(60, 40), (88, 62), (74, 98), (60, 104), (46, 98), (32, 62)], purple, dark, 3)
    c.line([(60, 60), (60, 94)], neon, 3)
    c.line([(46, 72), (60, 80), (74, 72)], neon, 3)
    for side in (-1, 1):
        c.line([(60 + side * 14, 20), (60 + side * 30, 3)], purple, 5)
        c.ellipse((60 + side * 30 - 5, 0, 60 + side * 30 + 5, 10), neon)
    c.poly([(60, 10), (84, 28), (76, 54), (44, 54), (36, 28)], purple, dark, 3)
    c.poly([(42, 26), (57, 34), (46, 40)], neon)
    c.poly([(78, 26), (63, 34), (74, 40)], neon)
    c.ellipse((56, 17, 64, 25), (255, 60, 200, 255))
    c.poly([(52, 42), (68, 42), (60, 62)], (255, 90, 60, 255), dark)
    for x in (48, 72):
        c.line([(x, 96), (x + (x - 60) // 2, 109)], neon, 4)
    if own:
        c.save("chicken_alien")


def egg():
    c = Canvas(34, 42)
    c.ellipse((3, 3, 31, 39), (255, 238, 200, 255), (170, 125, 75, 255), 2)
    c.ellipse((9, 9, 17, 20), (255, 252, 240, 255))
    c.save("egg")


def asteroid():
    rng = random.Random(4)
    c = Canvas(120, 120)
    pts = []
    for i in range(14):
        a = i / 14 * math.tau
        r = rng.uniform(44, 57)
        pts.append((60 + math.cos(a) * r, 60 + math.sin(a) * r))
    c.poly(pts, (130, 100, 82, 255), (60, 42, 34, 255), 4)
    for x, y, r in ((42, 44, 13), (76, 70, 17), (74, 34, 8), (40, 80, 9)):
        c.ellipse((x - r, y - r, x + r, y + r), (96, 70, 58, 255), (70, 50, 40, 255), 2)
    c.save("asteroid")


def bullet(name, core, glow):
    c = Canvas(20, 52)
    c.ellipse((1, 1, 19, 51), glow[:3] + (110,))
    c.ellipse((4, 4, 16, 48), glow)
    c.ellipse((7, 8, 13, 44), core)
    c.save(name)


def gift():
    c = Canvas(64, 64)
    c.rect((8, 22, 56, 60), (60, 170, 90, 255), 5, (15, 70, 35, 255), 2)
    c.rect((4, 16, 60, 28), (80, 205, 115, 255), 4, (15, 70, 35, 255), 2)
    c.rect((27, 16, 37, 60), (255, 210, 60, 255))
    c.ellipse((14, 3, 32, 19), None, (255, 210, 60, 255), 5)
    c.ellipse((32, 3, 50, 19), None, (255, 210, 60, 255), 5)
    c.save("gift")


def missile():
    c = Canvas(40, 80)
    c.poly([(12, 62), (20, 79), (28, 62)], (255, 170, 40, 255))
    c.poly([(11, 42), (2, 66), (13, 60)], (200, 40, 40, 255))
    c.poly([(29, 42), (38, 66), (27, 60)], (200, 40, 40, 255))
    c.rect((11, 18, 29, 62), (225, 230, 235, 255), 6, (60, 60, 80, 255), 2)
    c.poly([(11, 24), (20, 2), (29, 24)], (225, 50, 50, 255), (90, 20, 20, 255))
    c.rect((11, 34, 29, 42), (255, 200, 50, 255))
    c.save("missile")


def dot():
    img = Image.new("RGBA", (64, 64), (255, 255, 255, 0))
    alpha = Image.new("L", (64, 64), 0)
    ImageDraw.Draw(alpha).ellipse((14, 14, 50, 50), fill=255)
    img.putalpha(alpha.filter(ImageFilter.GaussianBlur(6)))
    img.save(OUT / "dot.png")


def star():
    c = Canvas(8, 8)
    c.ellipse((1, 1, 7, 7), (255, 255, 255, 255))
    c.save("star")


def planet(name, base, bands, seed, size=640):
    rng = random.Random(seed)
    body = Image.new("RGBA", (size, size), base)
    d = ImageDraw.Draw(body)
    if bands:  # gas giant stripes
        y = 0
        while y < size:
            h = rng.randint(14, 52)
            d.rectangle((0, y, size, y + h), fill=rng.choice(bands))
            y += h
        d.ellipse((size * .55, size * .58, size * .74, size * .68), fill=(180, 80, 50, 255))
        body = body.filter(ImageFilter.GaussianBlur(4))
    else:  # continents
        for _ in range(46):
            x, y = rng.randint(60, size - 60), rng.randint(60, size - 60)
            for _ in range(7):
                r = rng.randint(10, 36)
                d.ellipse((x - r, y - r, x + r, y + r), fill=(60, 150, 80, 255))
                x, y = x + rng.randint(-34, 34), y + rng.randint(-26, 26)
        body = body.filter(ImageFilter.GaussianBlur(2))
    shade = Image.new("L", (size, size), 0)
    ImageDraw.Draw(shade).ellipse((-size * .35, -size * .35, size * .85, size * .85), fill=255)
    shade = shade.filter(ImageFilter.GaussianBlur(size // 9))
    body = Image.composite(body, Image.new("RGBA", (size, size), (5, 5, 20, 255)), shade)
    mask = Image.new("L", (size * 2, size * 2), 0)
    ImageDraw.Draw(mask).ellipse((8, 8, size * 2 - 8, size * 2 - 8), fill=255)
    body.putalpha(mask.resize((size, size), Image.LANCZOS))
    body.save(OUT / f"{name}.png")


def nebula(size=900):
    rng = random.Random(11)
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    for color in ((150, 40, 200), (40, 90, 220), (220, 40, 130), (40, 200, 180)):
        layer = Image.new("RGBA", (size, size), color + (0,))
        alpha = Image.new("L", (size, size), 0)
        d = ImageDraw.Draw(alpha)
        x, y = rng.randint(300, 600), rng.randint(300, 600)
        for _ in range(26):
            r = rng.randint(30, 90)
            d.ellipse((x - r, y - r, x + r, y + r), fill=rng.randint(70, 150))
            x = min(max(x + rng.randint(-90, 90), 220), size - 220)
            y = min(max(y + rng.randint(-90, 90), 220), size - 220)
        layer.putalpha(alpha.filter(ImageFilter.GaussianBlur(55)))
        img = Image.alpha_composite(img, layer)
    img.save(OUT / "nebula.png")


def boss_giant():
    c = Canvas(120, 112, 3)
    chicken_basic(c)
    c.line([(40, 20), (56, 28)], (90, 20, 20, 255), 3)
    c.line([(80, 20), (64, 28)], (90, 20, 20, 255), 3)
    c.ellipse((52, 66, 68, 84), (240, 230, 215, 255), (150, 120, 90, 255), 1)
    c.save("boss_giant")


def boss_mecha():
    c = Canvas(120, 112, 3)
    chicken_armored(c)
    for x in (20, 100):
        c.rect((x - 7, 56, x + 7, 90), (70, 80, 100, 255), 4, (30, 34, 46, 255), 2)
        c.ellipse((x - 5, 84, x + 5, 96), (255, 120, 30, 255), (60, 20, 0, 255), 1)
    c.ellipse((52, 68, 68, 84), (60, 230, 255, 255), (20, 40, 60, 255), 2)
    c.ellipse((56, 72, 62, 78), (230, 255, 255, 255))
    c.save("boss_mecha")


def boss_emperor():
    c = Canvas(120, 112, 3)
    chicken_alien(c)
    crown = [(40, 16), (38, 1), (49, 9), (60, 0), (71, 9), (82, 1), (80, 16)]
    c.poly(crown, (255, 205, 60, 255), (140, 90, 10, 255), 1)
    for x in (49, 60, 71):
        c.ellipse((x - 3, 10, x + 3, 15), (255, 50, 90, 255))
    c.ellipse((50, 66, 70, 86), (255, 60, 200, 255), (255, 210, 240, 255), 2)
    c.save("boss_emperor")


def drumstick():
    c = Canvas(52, 52)
    c.line([(30, 30), (43, 43)], (245, 238, 220, 255), 7)
    c.ellipse((38, 36, 48, 46), (245, 238, 220, 255))
    c.ellipse((36, 40, 44, 50), (245, 238, 220, 255))
    c.ellipse((4, 4, 34, 34), (190, 105, 35, 255), (110, 55, 15, 255), 2)
    c.ellipse((10, 9, 22, 19), (235, 165, 70, 255))
    c.save("drumstick")


def burger():
    c = Canvas(56, 48)
    c.rect((5, 32, 51, 43), (215, 150, 65, 255), 6, (120, 75, 25, 255), 1)
    c.rect((4, 26, 52, 33), (110, 55, 30, 255), 3)
    c.poly([(5, 23), (51, 23), (46, 28), (34, 24), (28, 31), (20, 24), (10, 28)], (255, 205, 50, 255))
    c.rect((3, 20, 53, 25), (80, 180, 60, 255), 2)
    c.ellipse((5, 4, 51, 38), (232, 168, 75, 255))
    c.rect((0, 21, 56, 40), (0, 0, 0, 0))
    c.rect((5, 32, 51, 43), (215, 150, 65, 255), 6, (120, 75, 25, 255), 1)
    c.rect((4, 26, 52, 33), (110, 55, 30, 255), 3)
    c.rect((3, 20, 53, 26), (80, 180, 60, 255), 2)
    c.poly([(6, 25), (50, 25), (44, 31), (34, 26), (28, 33), (20, 26), (10, 30)], (255, 205, 50, 255))
    for x, y in ((18, 10), (28, 7), (38, 11), (24, 15), (34, 16)):
        c.ellipse((x - 2, y - 1, x + 2, y + 2), (255, 240, 200, 255))
    c.save("burger")


def energy_feather():
    c = Canvas(26, 60)
    c.poly([(13, 59), (3, 38), (4, 18), (13, 1), (22, 18), (23, 38)], (255, 90, 190, 255), (255, 190, 235, 255), 1)
    c.line([(13, 4), (13, 57)], (255, 245, 252, 255), 2)
    c.save("feather_energy")


def particle_feather():
    c = Canvas(32, 64)
    c.poly([(16, 62), (6, 42), (5, 22), (16, 2), (27, 22), (26, 42)], (255, 255, 255, 255))
    c.line([(16, 6), (16, 62)], (180, 180, 180, 255), 2)
    for y in (22, 34, 46):
        c.line([(16, y + 6), (7, y)], (205, 205, 205, 255), 1)
        c.line([(16, y + 6), (25, y)], (205, 205, 205, 255), 1)
    c.save("feather")


def ring(size=128):
    alpha = Image.new("L", (size, size), 0)
    d = ImageDraw.Draw(alpha)
    d.ellipse((6, 6, size - 6, size - 6), outline=255, width=7)
    img = Image.new("RGBA", (size, size), (255, 235, 200, 0))
    img.putalpha(alpha.filter(ImageFilter.GaussianBlur(2.5)))
    img.save(OUT / "ring.png")


def cloud(size=192):
    rng = random.Random(8)
    alpha = Image.new("L", (size, size), 0)
    d = ImageDraw.Draw(alpha)
    for _ in range(12):
        x, y, r = rng.randint(55, size - 55), rng.randint(75, size - 75), rng.randint(14, 32)
        d.ellipse((x - r, y - r, x + r, y + r), fill=rng.randint(90, 180))
    img = Image.new("RGBA", (size, size), (255, 255, 255, 0))
    img.putalpha(alpha.filter(ImageFilter.GaussianBlur(14)))
    img.save(OUT / "cloud.png")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    ship(); chicken_basic(); chicken_armored(); chicken_alien(); egg(); asteroid()
    bullet("laser_blue", (235, 255, 255, 255), (40, 200, 255, 255))
    bullet("laser_green", (240, 255, 230, 255), (80, 240, 90, 255))
    bullet("laser_pink", (255, 240, 250, 255), (255, 70, 180, 255))
    gift(); missile(); dot(); star()
    planet("planet_earth", (30, 90, 190, 255), None, 2)
    planet("planet_jupiter", (200, 160, 120, 255),
           [(222, 190, 150, 255), (170, 115, 80, 255), (240, 220, 190, 255), (190, 140, 105, 255)], 5)
    nebula()
    boss_giant(); boss_mecha(); boss_emperor()
    drumstick(); burger(); energy_feather(); particle_feather(); ring(); cloud()
