#!/usr/bin/env python3
"""Generate Noto Sans glyph atlas PNG + metrics TSV for mobile UI.

Atlas: 2048x2048 RGBA, drawn white-on-transparent at 48px (upem scaled),
two rows of styles: Regular first 55% height band, Bold second band.
Metrics file mirrors the exact same packing/advance so build and runtime agree.
Only needs PIL (system python3 has it). No AI images: glyphs from the TTF.
"""
import sys, os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))  # Gnomoria/Content-src/Fonts/Scripts -> .../Gnomoria/Content-src? handled below
# HERE is .../Gnomoria/Content-src/Fonts/Scripts ; Fonts dir is HERE/..
FONTS = os.path.abspath(os.path.join(HERE, ".."))
if not os.path.isfile(os.path.join(FONTS, "NotoSans-Regular.ttf")):
    # fallback: cwd relative
    FONTS = os.getcwd()

SIZE = 48
W = H = 2048
PAD = 3

def charlist():
    out = []
    for cp in range(32, 127):
        out.append(chr(cp))
    for cp in range(0xA0, 0x100):
        out.append(chr(cp))
    for cp in (0x2022, 0x2026, 0x2013, 0x2014, 0x2018, 0x2019, 0x201C, 0x201D,
               0x2190, 0x2191, 0x2192, 0x2193, 0x00D7, 0x2605):
        out.append(chr(cp))
    seen = set(); r = []
    for c in out:
        if c not in seen:
            seen.add(c); r.append(c)
    return r

def build_style(fontpath, band_y0, band_y1, img, draw):
    font = ImageFont.truetype(fontpath, SIZE)
    ascent, descent = font.getmetrics()
    line_h = ascent + descent
    entries = {}
    x = PAD; y = band_y0
    row_h = 0
    for ch in charlist():
        adv = font.getlength(ch)
        if ch == ' ':
            entries[ch] = dict(x=0, y=0, w=0, h=0, bx=0, by=0, adv=adv)
            continue
        bb = font.getbbox(ch)  # (l,t,r,b) relative to origin at (0,0) baseline-top? PIL: bbox from anchor top-left
        bw = bb[2] - bb[0]; bh = bb[3] - bb[1]
        if x + bw + PAD > W:
            x = PAD; y += row_h + PAD; row_h = 0
        if y + padded_height(bh) > band_y1:
            raise RuntimeError(f"atlas overflow band {band_y0}-{band_y1} at y={y} char U+{ord(ch):04X}")
        # draw at (x - bb[0], y - bb[1]) so glyph bbox lands at (x,y)
        draw.text((x - bb[0], y - bb[1]), ch, font=font, fill=(255,255,255,255))
        entries[ch] = dict(x=x, y=y, w=bw, h=bh, bx=bb[0], by=bb[1], adv=adv)
        x += bw + PAD
        row_h = max(row_h, bh)
    return entries, ascent, descent

def padded_height(bh):
    return bh

def main():
    img = Image.new("RGBA", (W, H), (0,0,0,0))
    draw = ImageDraw.Draw(img)
    half = H // 2
    reg, ra, rd = build_style(os.path.join(FONTS, "NotoSans-Regular.ttf"), 2, half - 2, img, draw)
    bol, ba, bd = build_style(os.path.join(FONTS, "NotoSans-Bold.ttf"), half + 2, H - 2, img, draw)
    out_png = os.path.join(FONTS, "NotoSans-Atlas.png")
    img.save(out_png)
    out_tsv = os.path.join(FONTS, "NotoSans-Metrics.tsv")
    with open(out_tsv, "w", encoding="utf-8", newline="\n") as f:
        f.write(f"# NotoSans atlas metrics v1 size={SIZE} atlas={W}x{H} ascentRegular={ra} descentRegular={rd} ascentBold={ba} descentBold={bd}\n")
        f.write("# style\tcodepoint\tx\ty\tw\th\tbearingX\tbearingY\tadvance\n")
        for ch, e in reg.items():
            f.write(f"R\t{ord(ch)}\t{e['x']}\t{e['y']}\t{e['w']}\t{e['h']}\t{e['bx']}\t{e['by']}\t{e['adv']:.4f}\n")
        for ch, e in bol.items():
            f.write(f"B\t{ord(ch)}\t{e['x']}\t{e['y']}\t{e['w']}\t{e['h']}\t{e['bx']}\t{e['by']}\t{e['adv']:.4f}\n")
    print("wrote", out_png, os.path.getsize(out_png), out_tsv, os.path.getsize(out_tsv), "chars", len(reg), len(bol))

if __name__ == "__main__":
    main()
