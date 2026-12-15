"""
Sinh toàn bộ hình ảnh (sprite) cho BEE Commando bằng Python (Pillow + numpy).
Chạy:  python3 Tools/gen_sprites.py
Kết quả: Assets/Art/Sprites/*.png
"""
import glob
import math
import os
import random

import numpy as np
from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, '..', 'Assets', 'Art', 'Sprites'))
os.makedirs(OUT, exist_ok=True)

SS = 3            # siêu lấy mẫu để viền mịn
OUTLINE = (28, 22, 34)


def rgba(c, a=255):
    return (c[0], c[1], c[2], a) if len(c) == 3 else tuple(c)


def mix(c1, c2, t):
    return tuple(int(c1[i] + (c2[i] - c1[i]) * t) for i in range(3))


class Canvas:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.im = Image.new('RGBA', (w * SS, h * SS), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.im)

    def _s(self, pts):
        return [(x * SS, y * SS) for x, y in pts]

    def poly(self, pts, fill, outline=None, ow=0):
        p = self._s(pts)
        self.d.polygon(p, fill=rgba(fill))
        if outline:
            self.d.line(p + [p[0]], fill=rgba(outline), width=max(1, int(ow * SS)), joint='curve')

    def ell(self, cx, cy, rx, ry, fill, outline=None, ow=0):
        box = [(cx - rx) * SS, (cy - ry) * SS, (cx + rx) * SS, (cy + ry) * SS]
        if outline:
            self.d.ellipse(box, fill=rgba(fill), outline=rgba(outline), width=max(1, int(ow * SS)))
        else:
            self.d.ellipse(box, fill=rgba(fill))

    def rrect(self, x0, y0, x1, y1, r, fill, outline=None, ow=0):
        kw = dict(radius=r * SS, fill=rgba(fill))
        if outline:
            kw.update(outline=rgba(outline), width=max(1, int(ow * SS)))
        self.d.rounded_rectangle([x0 * SS, y0 * SS, x1 * SS, y1 * SS], **kw)

    def line(self, p0, p1, w, fill):
        self.d.line([(p0[0] * SS, p0[1] * SS), (p1[0] * SS, p1[1] * SS)], fill=rgba(fill), width=int(w * SS))
        r = w * SS / 2
        for p in (p0, p1):
            self.d.ellipse([p[0] * SS - r, p[1] * SS - r, p[0] * SS + r, p[1] * SS + r], fill=rgba(fill))

    def capsule(self, p0, p1, w, fill, outline=OUTLINE, ow=3):
        if outline:
            self.line(p0, p1, w + 2 * ow, outline)
        self.line(p0, p1, w, fill)

    def ell_rot(self, cx, cy, a, b, th, fill, outline=None, ow=0):
        t = np.linspace(0, 2 * math.pi, 90)
        x = cx + a * np.cos(t) * math.cos(th) - b * np.sin(t) * math.sin(th)
        y = cy + a * np.cos(t) * math.sin(th) + b * np.sin(t) * math.cos(th)
        self.poly(list(zip(x, y)), fill, outline, ow)

    def hexagon(self, cx, cy, r, fill, outline=None, ow=0):
        pts = [(cx + r * math.cos(math.radians(60 * i)), cy + r * math.sin(math.radians(60 * i))) for i in range(6)]
        self.poly(pts, fill, outline, ow)

    def sub(self):
        return Canvas(self.w, self.h)

    def paste(self, other, opacity=1.0):
        a = other.im.split()[3].point(lambda v: int(v * opacity))
        o = other.im.copy()
        o.putalpha(a)
        self.im = Image.alpha_composite(self.im, o)
        self.d = ImageDraw.Draw(self.im)

    def masked(self, mask_fn, draw_fn):
        m = self.sub()
        mask_fn(m)
        t = self.sub()
        draw_fn(t)
        a = ImageChops.multiply(t.im.split()[3], m.im.split()[3])
        t.im.putalpha(a)
        self.im = Image.alpha_composite(self.im, t.im)
        self.d = ImageDraw.Draw(self.im)

    def save(self, name):
        img = self.im.resize((self.w, self.h), Image.LANCZOS)
        img.save(os.path.join(OUT, name))
        return img


def find_font(size):
    cands = glob.glob('/usr/share/fonts/**/DejaVuSans-Bold.ttf', recursive=True) + \
        glob.glob('/usr/share/fonts/**/*Bold*.ttf', recursive=True) + \
        glob.glob('/usr/share/fonts/**/*.ttf', recursive=True)
    for p in cands:
        try:
            return ImageFont.truetype(p, size)
        except Exception:
            continue
    return ImageFont.load_default()


# ====================================================================== NGƯỜI LÍNH
SKIN = (238, 190, 150)
SKIN_D = (206, 150, 112)
VEST = (66, 104, 70)
VEST_D = (44, 72, 50)
PANTS = (128, 116, 82)
PANTS_D = (96, 86, 60)
BOOT = (78, 52, 38)
BOOT_D = (52, 34, 26)
BAND = (218, 50, 54)
HAIR = (42, 32, 30)
METAL = (58, 62, 74)
METAL_L = (126, 134, 150)
STRAP = (116, 76, 42)
PL_W = PL_H = 256
PL_PPU = 160          # 256px = 1.6 đơn vị
MUZZLES = {}


def leg_geom(hip, a, bend, L1=44, L2=44):
    k = (hip[0] + L1 * math.sin(a), hip[1] + L1 * math.cos(a))
    b = a - bend
    f = (k[0] + L2 * math.sin(b), k[1] + L2 * math.cos(b))
    return k, f


def draw_boot(c, f, dark):
    col = BOOT_D if dark else BOOT
    fx, fy = f
    c.poly([(fx - 9, fy - 8), (fx + 7, fy - 8), (fx + 24, fy + 6), (fx + 24, fy + 13), (fx - 10, fy + 13)],
           col, OUTLINE, 3)
    c.line((fx - 8, fy + 9), (fx + 22, fy + 9), 3, (36, 26, 24))


def draw_leg(c, hip, a, bend, dark):
    k, f = leg_geom(hip, a, bend)
    col = PANTS_D if dark else PANTS
    c.capsule(hip, k, 19, col)
    c.capsule(k, f, 16, col)
    c.ell(k[0], k[1], 9, 9, mix(col, (60, 56, 40), 0.4), OUTLINE, 2)
    draw_boot(c, f, dark)


def player(name, legs, gun_deg=0, torso_h=62, hip=(128, 146), lean=0):
    c = Canvas(PL_W, PL_H)
    bottoms = []
    for a, b in legs:
        _, f = leg_geom(hip, a, b)
        bottoms.append(f[1] + 13)
    dy = 249 - max(bottoms)
    hx, hy = hip[0], hip[1] + dy

    # chân sau, thân, chân trước
    draw_leg(c, (hx, hy), legs[1][0], legs[1][1], True)
    c.rrect(hx - 22 + lean, hy - torso_h, hx + 24 + lean, hy + 8, 11, VEST, OUTLINE, 3)
    c.rrect(hx - 22 + lean, hy - 10, hx + 24 + lean, hy + 6, 4, (74, 50, 34), OUTLINE, 2)
    c.rrect(hx - 3 + lean, hy - 9, hx + 9 + lean, hy + 4, 2, (214, 176, 70), OUTLINE, 1.5)
    c.line((hx - 16 + lean, hy - torso_h + 12), (hx + 18 + lean, hy - 16), 8, STRAP)
    for i in range(4):
        t = 0.15 + i * 0.22
        px = hx - 16 + lean + (34) * t
        py = hy - torso_h + 12 + (torso_h - 28) * t
        c.rrect(px - 3, py - 4, px + 3, py + 4, 1.5, (214, 176, 70), None)
    draw_leg(c, (hx, hy), legs[0][0], legs[0][1], False)

    # đầu
    S = (hx + 8 + lean, hy - torso_h + 16)
    hc = (hx + 8 + lean, hy - torso_h - 14)
    c.capsule((hc[0] - 2, hc[1] + 10), (S[0] - 2, S[1] - 6), 15, SKIN_D, OUTLINE, 2)
    cx, cy = hc
    c.ell(cx - 3, cy - 6, 21, 19, HAIR, OUTLINE, 3)
    c.ell(cx + 2, cy + 3, 18, 20, SKIN, OUTLINE, 3)
    c.poly([(cx - 19, cy - 8), (cx + 19, cy - 15), (cx + 20, cy - 3), (cx - 19, cy + 3)], BAND, OUTLINE, 2.5)
    c.poly([(cx - 19, cy - 4), (cx - 42, cy + 4), (cx - 34, cy + 10), (cx - 40, cy + 18), (cx - 17, cy + 4)],
           BAND, OUTLINE, 2.5)
    c.ell(cx + 11, cy + 4, 5.5, 6.5, (255, 255, 255), OUTLINE, 1.5)
    c.ell(cx + 13, cy + 5, 2.6, 3.6, (30, 24, 30))
    c.line((cx + 5, cy - 1), (cx + 18, cy - 2), 3, HAIR)
    c.poly([(cx + 19, cy + 3), (cx + 25, cy + 10), (cx + 18, cy + 11)], SKIN_D)
    c.line((cx + 8, cy + 15), (cx + 16, cy + 15), 2.5, (150, 80, 70))

    # súng + tay
    g = math.radians(gun_deg)
    d = (math.cos(g), -math.sin(g))
    perp = (-d[1], d[0])
    p0 = (S[0] - d[0] * 14, S[1] - d[1] * 14)
    p1 = (S[0] + d[0] * 88, S[1] + d[1] * 88)
    c.capsule(p0, (S[0] + d[0] * 40, S[1] + d[1] * 40), 15, METAL)
    c.capsule((S[0] + d[0] * 30, S[1] + d[1] * 30), p1, 10, METAL)
    c.capsule((S[0] + d[0] * 70, S[1] + d[1] * 70), p1, 7, METAL_L, OUTLINE, 2)
    m0 = (S[0] + d[0] * 38 + perp[0] * 6, S[1] + d[1] * 38 + perp[1] * 6)
    m1 = (m0[0] + perp[0] * 22, m0[1] + perp[1] * 22)
    c.capsule(m0, m1, 8, (90, 94, 108))
    mid1 = (S[0] + d[0] * 24 + perp[0] * 16, S[1] + d[1] * 24 + perp[1] * 16)
    hand1 = (S[0] + d[0] * 54, S[1] + d[1] * 54)
    c.capsule(S, mid1, 12, SKIN)
    c.capsule(mid1, hand1, 11, SKIN)
    c.ell(hand1[0], hand1[1], 8, 8, SKIN, OUTLINE, 2)
    mid2 = (S[0] + d[0] * 8 + perp[0] * 14, S[1] + d[1] * 8 + perp[1] * 14)
    hand2 = (S[0] + d[0] * 24, S[1] + d[1] * 24)
    c.capsule((S[0] - 2, S[1] + 2), mid2, 12, SKIN_D)
    c.capsule(mid2, hand2, 11, SKIN_D)
    c.ell(hand2[0], hand2[1], 8, 8, SKIN_D, OUTLINE, 2)
    c.rrect(S[0] - 10, S[1] - 12, S[0] + 12, S[1] + 6, 5, VEST_D, OUTLINE, 2.5)

    c.save(name)
    mx, my = p1
    MUZZLES[name] = ((mx - 128) / PL_PPU, (PL_H - my) / PL_PPU - 0.8)


def make_player():
    idle = [(0.14, 0.05), (-0.14, 0.05)]
    player('player_idle.png', idle)
    runs = [
        [(0.75, 0.2), (-0.65, 0.9)],
        [(0.25, 0.4), (-0.1, 1.6)],
        [(-0.6, 0.9), (0.7, 0.2)],
        [(-0.1, 1.6), (0.25, 0.4)],
    ]
    for i, legs in enumerate(runs):
        player('player_run%d.png' % i, legs)
    player('player_jump.png', [(0.9, 1.3), (-0.2, 1.5)])
    player('player_up.png', idle, gun_deg=90)
    player('player_diag.png', [(0.4, 0.3), (-0.4, 0.6)], gun_deg=45)
    player('player_crouch.png', [(1.35, 1.35), (0.7, 2.0)], torso_h=46, hip=(112, 190), lean=12)


# ====================================================================== QUÁI ONG
BEE_PPU = {}


def wing(c, base, theta, length, width, opacity=0.6):
    t = c.sub()
    cx = base[0] + math.cos(theta) * length / 2
    cy = base[1] + math.sin(theta) * length / 2
    t.ell_rot(cx, cy, length / 2, width / 2, theta, (215, 235, 255), (150, 180, 220), 2)
    for k in (-0.5, 0, 0.5):
        e = (base[0] + math.cos(theta) * length * 0.9 + math.sin(theta) * width * 0.3 * k,
             base[1] + math.sin(theta) * length * 0.9 - math.cos(theta) * width * 0.3 * k)
        t.line(base, e, 1.5, (150, 180, 220))
    c.paste(t, opacity)


def bee(name, body, stripe, eye, wing_state, leg_phase, kind, scale_wings=1.0):
    c = Canvas(256, 256)
    belly = mix(body, (255, 255, 255), 0.12)

    # cánh sau
    if wing_state == 'up':
        wing(c, (150, 104), -2.35, 100 * scale_wings, 32 * scale_wings, 0.45)
    elif wing_state == 'down':
        wing(c, (150, 104), -2.85, 105 * scale_wings, 34 * scale_wings, 0.45)
    else:
        wing(c, (160, 108), 3.0, 95, 24, 0.55)

    # chân
    if kind != 'bomber':
        anchors = [(128, 152), (152, 158), (176, 154)]
        feet = [(108, 246), (150, 248), (194, 246)]
        for i, (a, f) in enumerate(zip(anchors, feet)):
            for side in (0, 1):
                ph = 2 * math.pi * (leg_phase / 3.0) + i * 2.1 + side * math.pi
                dx = 9 * math.sin(ph) if leg_phase >= 0 else 0
                lift = -9 * max(0, math.cos(ph)) if leg_phase >= 0 else 0
                foot = (f[0] + dx + side * 6, f[1] + lift)
                knee = ((a[0] + foot[0]) / 2 + (-14 if i == 0 else 12 if i == 2 else 0), (a[1] + foot[1]) / 2 - 12)
                col = mix(body, (0, 0, 0), 0.25) if side == 0 else body
                c.capsule(a, knee, 7, col, OUTLINE, 2)
                c.capsule(knee, foot, 6, col, OUTLINE, 2)

    # bụng + sọc
    th = 0.12
    c.ell_rot(88, 152, 66, 46, th, body, OUTLINE, 3.5)

    def abd_mask(m):
        m.ell_rot(88, 152, 64, 44, th, (255, 255, 255))

    def abd_stripes(t):
        for i, x in enumerate((52, 82, 112)):
            t.poly([(x - 8, 100), (x + 10, 100), (x + 2, 210), (x - 16, 210)], stripe)

    c.masked(abd_mask, abd_stripes)
    c.ell_rot(80, 128, 40, 12, th, mix(body, (255, 255, 255), 0.22), None)  # ánh sáng trên lưng
    c.poly([(26, 156), (0, 182), (32, 174)], (36, 30, 40), OUTLINE, 3)

    if kind == 'boss':
        for x in (44, 70, 96, 122):
            c.poly([(x - 9, 112 + (x - 44) * -0.05), (x, 84 + (x - 44) * -0.1), (x + 9, 112 + (x - 44) * -0.05)],
                   (210, 40, 60), OUTLINE, 2.5)

    # ngực
    c.ell(152, 130, 38, 36, mix(body, (255, 255, 255), 0.06), OUTLINE, 3.5)
    c.ell(176, 134, 14, 26, mix(stripe, (255, 255, 255), 0.1), None)   # cổ lông
    c.ell(152, 130, 38, 36, (0, 0, 0, 0))

    # đầu
    c.ell(206, 124, 33, 31, body, OUTLINE, 3.5)
    c.ell_rot(214, 116, 15, 20, 0.3, eye, OUTLINE, 2.5)
    c.ell_rot(219, 109, 5, 7, 0.3, (255, 255, 255))
    c.poly([(224, 144), (250, 154), (238, 136)], (210, 200, 190), OUTLINE, 2.5)
    c.poly([(214, 148), (236, 164), (230, 142)], (170, 160, 150), OUTLINE, 2.5)
    for a0, mid, end in (((208, 96), (222, 64), (246, 58)), ((200, 98), (208, 62), (226, 40))):
        c.capsule(a0, mid, 4, body, OUTLINE, 2)
        c.capsule(mid, end, 3.5, body, OUTLINE, 2)
        c.ell(end[0], end[1], 5, 5, stripe, OUTLINE, 2)

    if kind == 'shooter':
        c.poly([(176, 70), (200, 56), (232, 66), (238, 100), (196, 92)], (112, 118, 134), OUTLINE, 3)
        c.line((190, 74), (230, 82), 4, (170, 176, 192))
        c.capsule((176, 160), (250, 170), 15, METAL)
        c.capsule((214, 164), (252, 172), 9, METAL_L, OUTLINE, 2)
        c.ell(252, 172, 9, 9, (255, 170, 60), OUTLINE, 2)
        c.ell(252, 172, 4, 4, (255, 245, 200))
    if kind == 'bomber':
        for sx in (-1, 1):
            c.capsule((140 + sx * 8, 160), (112 + sx * 30, 198), 7, body, OUTLINE, 2)
            c.capsule((172 + sx * 6, 162), (130 + sx * 28, 202), 7, body, OUTLINE, 2)
        c.ell(122, 212, 32, 32, (36, 36, 46), OUTLINE, 4)
        c.ell(110, 200, 9, 9, (120, 124, 144))
        c.capsule((122, 180), (132, 168), 5, (120, 80, 50), OUTLINE, 2)
        c.ell(134, 166, 6, 6, (255, 180, 60), OUTLINE, 1.5)
        c.ell(134, 166, 3, 3, (255, 250, 210))
    if kind == 'boss':
        gold = (255, 210, 70)
        c.poly([(184, 96), (190, 66), (200, 86), (210, 58), (220, 86), (232, 64), (234, 98)], gold, OUTLINE, 3)
        c.ell(210, 92, 5, 5, (230, 60, 70), OUTLINE, 1.5)
        c.ell(190, 90, 3.5, 3.5, (90, 190, 255))
        c.ell(228, 92, 3.5, 3.5, (90, 190, 255))

    # cánh trước
    if wing_state == 'up':
        wing(c, (148, 100), -2.05, 104 * scale_wings, 36 * scale_wings, 0.62)
    elif wing_state == 'down':
        wing(c, (148, 100), -2.55, 112 * scale_wings, 38 * scale_wings, 0.62)
    else:
        wing(c, (150, 102), 3.05, 100, 26, 0.7)
    c.save(name)


def make_bees():
    # Ong lính: bò trên đất, 3 khung bước chân
    for i in range(3):
        bee('bee_walker_%d.png' % i, (54, 28, 74), (238, 112, 40), (255, 72, 60), 'folded', i, 'walker')
    for i, w in enumerate(('up', 'down')):
        bee('bee_shooter_%d.png' % i, (66, 22, 30), (232, 62, 62), (255, 210, 60), 'folded', i, 'shooter')
        bee('bee_bomber_%d.png' % i, (44, 44, 58), (246, 198, 44), (255, 170, 40), w, -1, 'bomber', 0.9)
        bee('bee_boss_%d.png' % i, (26, 18, 54), (232, 172, 42), (255, 40, 60), w, i, 'boss', 0.95)


# ====================================================================== ĐẠN, BOM, VẬT PHẨM
def radial(size, stops, edge_power=1.0, jitter=0.0, seed=1):
    yy, xx = np.mgrid[0:size, 0:size]
    cx = cy = (size - 1) / 2
    r = np.sqrt((xx - cx) ** 2 + (yy - cy) ** 2) / (size / 2)
    if jitter:
        rng = np.random.RandomState(seed)
        ph = rng.rand(3) * 6.28
        ang = np.arctan2(yy - cy, xx - cx)
        r = r / (1 + jitter * (np.sin(7 * ang + ph[0]) * 0.5 + np.sin(11 * ang + ph[1]) * 0.5))
    img = np.zeros((size, size, 4), dtype=np.float32)
    pos = [s[0] for s in stops]
    for ch in range(4):
        img[..., ch] = np.interp(r, pos, [s[1][ch] for s in stops])
    img[..., 3] *= np.clip(1 - r, 0, 1) ** edge_power * 0 + np.where(r < 1, 1, 0)
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), 'RGBA')


def make_projectiles():
    radial(64, [(0, (255, 255, 255, 255)), (0.28, (255, 250, 190, 255)), (0.55, (255, 200, 60, 200)),
                (1.0, (255, 140, 20, 0))]).save(os.path.join(OUT, 'bullet_player.png'))
    radial(64, [(0, (255, 255, 235, 255)), (0.28, (255, 170, 140, 255)), (0.55, (255, 70, 50, 210)),
                (1.0, (220, 20, 30, 0))]).save(os.path.join(OUT, 'bullet_enemy.png'))
    radial(64, [(0, (255, 255, 255, 255)), (1.0, (255, 255, 255, 0))]).save(os.path.join(OUT, 'fx_glow.png'))
    radial(128, [(0, (255, 255, 230, 255)), (0.25, (255, 220, 90, 255)), (0.55, (255, 130, 30, 230)),
                 (0.85, (200, 40, 20, 120)), (1.0, (120, 20, 20, 0))], jitter=0.12).save(
        os.path.join(OUT, 'explosion.png'))

    c = Canvas(96, 96)
    c.capsule((56, 22), (66, 8), 5, (130, 88, 54), OUTLINE, 2)
    c.ell(48, 56, 34, 34, (40, 42, 54), OUTLINE, 4)
    c.ell(38, 44, 13, 11, (130, 136, 160))
    c.ell(34, 40, 5, 4, (230, 235, 250))
    c.rrect(36, 18, 60, 30, 3, (96, 98, 112), OUTLINE, 2.5)
    c.ell(68, 7, 8, 8, (255, 190, 70), OUTLINE, 2)
    c.ell(68, 7, 4, 4, (255, 250, 210))
    c.save('bomb.png')


def pickup(name, base, label):
    c = Canvas(128, 128)
    glow = radial(128, [(0, base + (170,)), (0.7, base + (60,)), (1.0, base + (0,))])
    c.im = Image.alpha_composite(c.im, glow.resize(c.im.size, Image.LANCZOS))
    c.d = ImageDraw.Draw(c.im)
    c.hexagon(64, 64, 50, mix(base, (0, 0, 0), 0.45), OUTLINE, 3)
    c.hexagon(64, 64, 43, base, (255, 255, 255), 3)
    c.hexagon(64, 58, 33, mix(base, (255, 255, 255), 0.22), None)
    img = c.im.resize((128, 128), Image.LANCZOS)
    d = ImageDraw.Draw(img)
    if label == '+':
        d.rounded_rectangle([54, 36, 74, 92], 4, fill=(255, 255, 255, 255))
        d.rounded_rectangle([36, 54, 92, 74], 4, fill=(255, 255, 255, 255))
    else:
        f = find_font(52 if len(label) == 1 else 34)
        bb = d.textbbox((0, 0), label, font=f)
        tx = 64 - (bb[0] + bb[2]) / 2
        ty = 64 - (bb[1] + bb[3]) / 2
        d.text((tx + 2, ty + 3), label, font=f, fill=(0, 0, 0, 150))
        d.text((tx, ty), label, font=f, fill=(255, 255, 255, 255))
    img.save(os.path.join(OUT, name))


def make_pickups():
    pickup('pickup_rapid.png', (50, 140, 255), 'R')
    pickup('pickup_spread.png', (240, 70, 70), 'S')
    pickup('pickup_health.png', (60, 200, 100), '+')
    pickup('pickup_life.png', (250, 190, 40), '1UP')


# ====================================================================== NỀN
def vgradient(w, h, stops):
    """stops: [(v 0..1 từ trên xuống, (r,g,b))]"""
    v = np.linspace(0, 1, h)
    arr = np.zeros((h, w, 3), dtype=np.float32)
    for ch in range(3):
        col = np.interp(v, [s[0] for s in stops], [s[1][ch] for s in stops])
        arr[:, :, ch] = col[:, None]
    return arr


def make_sky():
    W, H = 1440, 600
    arr = vgradient(W, H, [(0.0, (6, 5, 28)), (0.15, (10, 8, 40)), (0.4, (48, 24, 92)), (0.62, (132, 62, 134)),
                           (0.78, (236, 122, 118)), (0.9, (255, 178, 118)), (1.0, (255, 206, 140))])
    img = Image.fromarray(arr.astype(np.uint8), 'RGB').convert('RGBA')
    rng = random.Random(5)

    # tinh vân
    neb = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    nd = ImageDraw.Draw(neb)
    for _ in range(14):
        x, y = rng.randint(0, W), rng.randint(40, 300)
        nd.ellipse([x - 200, y - 50, x + 200, y + 50], fill=(150, 70, 190, 26))
    img = Image.alpha_composite(img, neb.filter(ImageFilter.GaussianBlur(40)))

    # sao
    d = ImageDraw.Draw(img)
    for _ in range(260):
        x, y = rng.randint(0, W - 1), int(rng.random() ** 1.6 * H * 0.62)
        s = rng.choice((1, 1, 1, 2, 2, 3))
        a = rng.randint(120, 255)
        d.ellipse([x, y, x + s, y + s], fill=(255, 250, 235, a))
    for _ in range(14):
        x, y = rng.randint(0, W - 1), rng.randint(10, 260)
        d.line([(x - 7, y), (x + 7, y)], fill=(255, 250, 235, 150), width=1)
        d.line([(x, y - 7), (x, y + 7)], fill=(255, 250, 235, 150), width=1)

    # mặt trăng + quầng sáng
    mx, my, mr = 1010, 175, 54
    halo = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(halo).ellipse([mx - 190, my - 190, mx + 190, my + 190], fill=(255, 215, 190, 90))
    img = Image.alpha_composite(img, halo.filter(ImageFilter.GaussianBlur(50)))
    moon = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    md = ImageDraw.Draw(moon)
    md.ellipse([mx - mr, my - mr, mx + mr, my + mr], fill=(255, 246, 222, 255))
    for cx, cy, r, a in ((-20, -14, 16, 70), (22, 10, 12, 60), (-6, 28, 9, 55), (28, -24, 7, 50), (-34, 18, 6, 45)):
        md.ellipse([mx + cx - r, my + cy - r, mx + cx + r, my + cy + r], fill=(205, 190, 165, a))
    img = Image.alpha_composite(img, moon)

    # mây mỏng gần chân trời
    clouds = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    cd = ImageDraw.Draw(clouds)
    for _ in range(16):
        x, y = rng.randint(-100, W), rng.randint(300, 470)
        cd.ellipse([x - 170, y - 14, x + 170, y + 14], fill=(255, 150, 140, 70))
    img = Image.alpha_composite(img, clouds.filter(ImageFilter.GaussianBlur(10)))
    img.save(os.path.join(OUT, 'bg_sky.png'))


def ridge_layer(W, H, base, amp, freqs, seed, top, bottom):
    rng = np.random.RandomState(seed)
    x = np.arange(W)
    y = np.full(W, base, dtype=np.float32)
    for f, a in freqs:
        y += amp * a * np.sin(x / f + rng.rand() * 6.28)
    mask = Image.new('L', (W, H), 0)
    md = ImageDraw.Draw(mask)
    md.polygon([(0, H)] + [(int(i), int(H - y[i] * H)) for i in range(W)] + [(W, H)], fill=255)
    arr = vgradient(W, H, [(0.0, top), (1.0, bottom)]).astype(np.uint8)
    img = Image.fromarray(arr, 'RGB').convert('RGBA')
    img.putalpha(mask)
    return img


def make_mountains():
    W, H = 2000, 400
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    far = ridge_layer(W, H, 0.42, 0.13, [(210, 1.0), (90, 0.5), (37, 0.2)], 3, (96, 58, 138), (196, 120, 160))
    near = ridge_layer(W, H, 0.27, 0.1, [(150, 1.0), (63, 0.55), (23, 0.25)], 9, (58, 34, 100), (110, 66, 130))
    img = Image.alpha_composite(img, far)
    img = Image.alpha_composite(img, near)
    # đèn nhỏ của ngôi làng trên sườn núi
    d = ImageDraw.Draw(img)
    rng = random.Random(11)
    a = np.array(near.split()[3])
    for _ in range(46):
        x = rng.randint(20, W - 20)
        col = np.where(a[:, x] > 0)[0]
        if len(col) == 0:
            continue
        y = col[0] + rng.randint(14, 70)
        d.ellipse([x - 2, y - 2, x + 2, y + 2], fill=(255, 205, 110, 230))
    img.save(os.path.join(OUT, 'bg_mountains.png'))


def hex_cluster(c, cx, cy, rows, cols, r, base, lit_chance, rng):
    for col in range(cols):
        for row in range(rows - abs(col - cols // 2)):
            x = cx + col * 1.5 * r
            y = cy + row * 1.732 * r + (col % 2) * 0.866 * r
            lit = rng.random() < lit_chance
            c.hexagon(x, y, r * 0.93, (255, 196, 84) if lit else base, mix(base, (0, 0, 0), 0.5), 2)
            if lit:
                c.hexagon(x, y, r * 0.55, (255, 236, 160), None)


def make_jungle():
    W, H = 2000, 480
    c = Canvas(W // 2, H // 2)      # vẽ ở nửa kích thước rồi phóng ×2 để nhẹ
    rng = random.Random(21)
    dark = (26, 20, 62)
    mid = (38, 30, 84)
    rim = (74, 62, 130)
    x = 90
    while x < W // 2 - 40:
        th = rng.randint(90, 150)
        tw = rng.randint(16, 24)
        base_y = H // 2
        top_y = base_y - th
        # thân cây
        c.poly([(x - tw * 1.4, base_y), (x - tw * 0.5, base_y - 50), (x - tw * 0.4, top_y), (x + tw * 0.4, top_y),
                (x + tw * 0.55, base_y - 50), (x + tw * 1.5, base_y)], dark, None)
        c.line((x - tw * 0.3, base_y - 30), (x - tw * 0.3, top_y + 10), 3, mid)
        # cành + tán lá
        for s in (-1, 1):
            c.line((x, top_y + 24), (x + s * rng.randint(30, 55), top_y - rng.randint(0, 20)), 8, dark)
        for _ in range(7):
            bx = x + rng.randint(-55, 55)
            by = top_y + rng.randint(-25, 20)
            r = rng.randint(18, 32)
            c.ell(bx, by, r, r * 0.8, dark)
        for _ in range(5):
            bx = x + rng.randint(-45, 40)
            by = top_y + rng.randint(-28, -4)
            c.ell(bx, by, rng.randint(10, 18), rng.randint(7, 12), mid)
        # dây leo
        for _ in range(4):
            vx = x + rng.randint(-50, 50)
            vy = top_y + rng.randint(10, 40)
            c.line((vx, vy), (vx + rng.randint(-6, 6), vy + rng.randint(24, 60)), 2.5, dark)
        # tổ ong treo trên thân
        if rng.random() < 0.65:
            hex_cluster(c, x + tw * 0.2, top_y + 52, 3, 3, 10, (120, 72, 44), 0.32, rng)
        x += rng.randint(120, 175)

    img = c.im.resize((W, H), Image.LANCZOS)
    # sương mù chân cây
    fog = np.zeros((H, W, 4), dtype=np.uint8)
    t = np.clip((np.arange(H) - H * 0.55) / (H * 0.45), 0, 1)
    fog[..., 0], fog[..., 1], fog[..., 2] = 120, 70, 140
    fog[..., 3] = (t ** 1.4 * 130).astype(np.uint8)[:, None]
    fog_img = Image.fromarray(fog, 'RGBA')
    alpha = ImageChops.multiply(img.split()[3], fog_img.split()[3])
    # chỉ phủ sương lên phần có cây
    fog_img.putalpha(alpha.point(lambda v: min(255, v)))
    img = Image.alpha_composite(img, fog_img)
    img.save(os.path.join(OUT, 'bg_jungle.png'))


def make_foliage():
    W, H = 2000, 220
    c = Canvas(W // 2, H // 2)
    rng = random.Random(33)
    leaf = (24, 56, 62)
    leaf_l = (46, 104, 92)
    flowers = [(255, 126, 190), (255, 214, 80), (140, 176, 255), (255, 150, 90)]
    base = H // 2
    x = 0
    while x < W // 2:
        # bụi cây
        r = rng.randint(10, 20)
        c.ell(x, base - r * 0.35, r * 1.3, r * 0.8, leaf)
        c.ell(x - r * 0.3, base - r * 0.55, r * 0.8, r * 0.5, leaf_l)
        # lá dương xỉ
        for _ in range(5):
            ang = rng.uniform(-1.2, 1.2)
            ln = rng.randint(14, 30)
            ex, ey = x + math.sin(ang) * ln, base - math.cos(ang) * ln
            c.line((x, base), (ex, ey), 4, leaf)
            c.line((x, base), (ex, ey), 1.5, leaf_l)
        x += rng.randint(22, 40)
    for _ in range(55):
        fx = rng.randint(0, W // 2)
        fh = rng.randint(10, 28)
        c.line((fx, base), (fx + rng.randint(-3, 3), base - fh), 1.6, (34, 86, 70))
        col = rng.choice(flowers)
        ex = fx
        ey = base - fh
        c.ell(ex, ey, 4, 4, mix(col, (0, 0, 0), 0.2))
        for k in range(5):
            a = k * 1.2566
            c.ell(ex + math.cos(a) * 3.6, ey + math.sin(a) * 3.6, 2.8, 2.8, col)
        c.ell(ex, ey, 1.8, 1.8, (255, 245, 190))
    img = c.im.resize((W, H), Image.LANCZOS)
    img.save(os.path.join(OUT, 'bg_foliage.png'))


def tile_noise(size, blur, seed):
    rng = np.random.RandomState(seed)
    n = rng.rand(size, size)
    big = np.tile(n, (3, 3))
    im = Image.fromarray((big * 255).astype(np.uint8), 'L').filter(ImageFilter.GaussianBlur(blur))
    arr = np.array(im, dtype=np.float32)[size:2 * size, size:2 * size]
    arr = (arr - arr.min()) / (arr.max() - arr.min() + 1e-6)
    return arr


def make_ground():
    S = 256
    rng = random.Random(8)
    n1 = tile_noise(S, 5, 1)
    n2 = tile_noise(S, 2, 2)
    dirt_a = np.array((98, 62, 74), dtype=np.float32)
    dirt_b = np.array((58, 36, 56), dtype=np.float32)
    v = np.linspace(0, 1, S)[:, None, None]
    base = dirt_a * (1 - v) + dirt_b * v
    arr = base * (0.82 + 0.3 * n1[..., None]) * (0.94 + 0.12 * n2[..., None])
    img = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), 'RGB').convert('RGBA')
    ia = np.array(img)
    ia[:20, :, 3] = 0                      # phía trên mép cỏ trong suốt
    img = Image.fromarray(ia, 'RGBA')
    d = ImageDraw.Draw(img)

    def wrap(fn):
        for off in (-S, 0, S):
            fn(off)

    # đá cuội và tổ ong nhỏ trong đất
    for _ in range(18):
        x, y = rng.randint(0, S), rng.randint(70, S - 10)
        rx, ry = rng.randint(6, 15), rng.randint(5, 10)
        col = rng.choice(((122, 96, 110), (92, 70, 90), (140, 108, 100)))

        def rock(off, x=x, y=y, rx=rx, ry=ry, col=col):
            d.ellipse([x + off - rx, y - ry, x + off + rx, y + ry], fill=col + (255,), outline=(44, 28, 44, 255), width=2)
            d.ellipse([x + off - rx * 0.5, y - ry * 0.6, x + off, y - ry * 0.1], fill=mix(col, (255, 255, 255), 0.25) + (255,))
        wrap(rock)
    for _ in range(3):
        x, y = rng.randint(0, S), rng.randint(130, S - 20)

        def cell(off, x=x, y=y):
            pts = [(x + off + 14 * math.cos(math.radians(60 * i)), y + 14 * math.sin(math.radians(60 * i))) for i in range(6)]
            d.polygon(pts, fill=(150, 96, 44, 255), outline=(84, 50, 34, 255))
        wrap(cell)
    for _ in range(7):
        x, y = rng.randint(0, S), rng.randint(60, S - 40)

        def root(off, x=x, y=y):
            d.line([(x + off, y), (x + off + 30, y + 14), (x + off + 44, y + 40)], fill=(40, 26, 40, 255), width=4)
        wrap(root)

    # lớp cỏ
    grass = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    gd = ImageDraw.Draw(grass)
    gtop, gbot = 20, 62
    for y in range(gtop, gbot):
        t = (y - gtop) / (gbot - gtop)
        col = mix((104, 170, 112), (52, 108, 84), t)
        gd.line([(0, y), (S, y)], fill=col + (255,))
    gd.line([(0, gtop), (S, gtop)], fill=(168, 228, 150, 255), width=3)
    # viền cỏ lượn phía dưới
    for x in range(0, S, 4):
        h = 6 + int(5 * math.sin(x / 256 * 2 * math.pi * 6)) + rng.randint(0, 4)
        gd.polygon([(x - 3, gbot - 2), (x + 3, gbot - 2), (x, gbot + h)], fill=(52, 108, 84, 255))
    img = Image.alpha_composite(img, grass)
    d = ImageDraw.Draw(img)
    # ngọn cỏ nhô lên trên mép
    for x in range(0, S, 5):
        h = rng.randint(8, 18)
        lean = rng.randint(-4, 4)
        col = mix((104, 170, 112), (150, 214, 140), rng.random()) + (255,)
        for off in (-S, 0, S):
            d.polygon([(x + off - 3, gtop + 2), (x + off + 3, gtop + 2), (x + off + lean, gtop - h)], fill=col)
    # nhấc toàn bộ xuống 14px để ngọn cỏ vẫn nằm trong ảnh
    shifted = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    shifted.paste(img, (0, 0))
    shifted.save(os.path.join(OUT, 'ground_tile.png'))


def make_platform():
    W, H = 320, 48
    c = Canvas(W, H)
    # thân cành gỗ
    c.rrect(2, 12, W - 2, H - 6, 14, (112, 72, 50), OUTLINE, 3)
    c.rrect(8, 18, W - 8, 24, 3, (140, 94, 64), None)
    rng = random.Random(4)
    for _ in range(14):
        x = rng.randint(16, W - 40)
        c.line((x, rng.randint(26, 36)), (x + rng.randint(20, 46), rng.randint(26, 36)), 2, (78, 48, 38))
    # rêu trên mặt
    pts = [(0, 18)]
    for x in range(0, W + 8, 8):
        pts.append((x, 8 + 4 * math.sin(x / 14) + rng.randint(0, 3)))
    pts += [(W, 20)]
    c.poly(pts, (80, 156, 100), OUTLINE, 2.5)
    c.line((10, 10), (W - 10, 10), 2, (150, 214, 140))
    # mật ong nhỏ giọt phía dưới
    for x in (48, 130, 214, 276):
        h = rng.randint(6, 12)
        c.capsule((x, H - 14), (x, H - 8 + h * 0.2), 7, (255, 184, 52), (150, 90, 30), 1.5)
        c.ell(x, H - 8 + h * 0.4, 5, 5, (255, 196, 72), (150, 90, 30), 1.5)
    c.save('platform.png')


def main():
    make_player()
    make_bees()
    make_projectiles()
    make_pickups()
    make_sky()
    make_mountains()
    make_jungle()
    make_foliage()
    make_ground()
    make_platform()
    print('MUZZLES (x, y so với tâm người chơi, đơn vị thế giới):')
    for k, v in MUZZLES.items():
        print('  %-20s %.3f %.3f' % (k, v[0], v[1]))
    print('Đã tạo %d ảnh trong %s' % (len(os.listdir(OUT)), OUT))


if __name__ == '__main__':
    main()
