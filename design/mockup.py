#!/usr/bin/env python3
"""Mockup direcao visual UI mobile Gnomoria - 3 telas 1080x2125, codigo apenas."""
from PIL import Image, ImageDraw, ImageFont, ImageFilter

W, H = 1080, 2125
# Paleta tirada da skin original: ardósia azul-acinzentada, moldura escura, pergaminho
BG      = (24, 28, 34)      # fundo quase preto azulado
SURFACE = (43, 52, 63)      # painel
SURFACE2= (54, 66, 79)      # painel elevado / linha
EDGE    = (16, 19, 24)      # borda escura
EDGE_L  = (92, 108, 124)    # borda clara (bevel da skin)
TEXT    = (232, 236, 240)
MUTED   = (156, 168, 180)
ACCENT  = (216, 164, 65)    # dourado dos rebites do logo
ACCENT_D= (146, 108, 36)
GREEN   = (122, 184, 92)
BLUE    = (106, 168, 216)

F = "/usr/share/fonts/truetype/noto/NotoSans-%s.ttf"
def font(style, size): return ImageFont.truetype(F % style, size)
TITLE = font("Bold", 64); H1 = font("Bold", 44); BODY = font("Regular", 40)
BODYB = font("Bold", 40); SMALL = font("Regular", 33); SMALLB = font("Bold", 33)
CAPS = font("Bold", 30)

def panel(d, box, fill=SURFACE, r=18):
    d.rounded_rectangle(box, r, fill=fill, outline=EDGE, width=3)
    x0,y0,x1,y1 = box
    d.line([x0+r, y0+2, x1-r, y0+2], fill=EDGE_L, width=2)  # bevel topo

def text(d, xy, s, f=BODY, fill=TEXT, anchor="la"):
    d.text(xy, s, font=f, fill=fill, anchor=anchor)

def toggle(d, cx, cy, on=True):
    w,h = 116,64
    d.rounded_rectangle([cx-w//2,cy-h//2,cx+w//2,cy+h//2], h//2,
                        fill=ACCENT if on else (70,80,92), outline=EDGE, width=3)
    kx = cx+w//2-h//2 if on else cx-w//2+h//2
    d.ellipse([kx-h//2+6,cy-h//2+6,kx+h//2-6,cy+h//2-6], fill=(245,247,250), outline=EDGE, width=2)

def stepper(d, cx, cy, value):
    bw,bh,gap = 84,84,14
    vw = 150
    x = cx - (bw+gap+vw+gap+bw)//2
    for label,xx in (("-",x),("+",x+bw+gap+vw+gap)):
        panel(d,[xx,cy-bh//2,xx+bw,cy+bh//2],fill=SURFACE2,r=14)
        text(d,(xx+bw//2,cy),label,H1,ACCENT,"mm")
    text(d,(x+bw+gap+vw//2,cy),value,BODYB,TEXT,"mm")

def header(d, title):
    d.rectangle([0,0,W,150], fill=(32,39,48))
    d.line([0,150,W,150], fill=EDGE, width=3)
    d.line([0,153,W,153], fill=ACCENT_D, width=2)
    # back chevron
    d.line([70,45,38,75,70,105], fill=TEXT, width=9, joint="curve")
    text(d,(W//2,75),title,TITLE,TEXT,"mm")

def row(d, y, label, kind, value=None, h=132):
    panel(d,[36,y,W-36,y+h],r=16)
    text(d,(72,y+h//2),label,BODY,TEXT,"lm")
    if kind=="toggle": toggle(d, W-150, y+h//2, value)
    elif kind=="stepper": stepper(d, W-330, y+h//2, value)
    elif kind=="value":
        text(d,(W-110,y+h//2),value,BODY,MUTED,"rm")
        d.line([W-86,y+h//2-16,W-64,y+h//2,W-86,y+h//2+16], fill=MUTED, width=7, joint="curve")
    return y+h+22

def section(d, y, s):
    text(d,(40,y),s,CAPS,ACCENT,"la")
    return y+58

# ---------- TELA 1: MENU ----------
img = Image.new("RGB",(W,H),BG); d = ImageDraw.Draw(img)
# mapa preview desfocado ao fundo (screenshot real do jogo)
try:
    shot = Image.open("/home/hatch/workspace/gnomoria-port/colonia.png").convert("RGB")
    shot = shot.resize((W,int(W*shot.height/shot.width)))
    shot = shot.filter(ImageFilter.GaussianBlur(6))
    img.paste(shot,(0,520))
    d = ImageDraw.Draw(img,"RGBA")
    d.rectangle([0,520,W,520+shot.height], fill=(24,28,34,120))
    d = ImageDraw.Draw(img)
except Exception as e:
    print("sem preview",e)
text(d,(W//2,300),"GNOMORIA",font("Bold",118),TEXT,"mm")
d.line([W//2-260,390,W//2+260,390],fill=ACCENT,width=4)
text(d,(W//2,450),"A kingdom beneath the mountain",SMALL,MUTED,"mm")
y=980
for label,primary in [("New Game",True),("Continue",False),("Options",False)]:
    if primary:
        d.rounded_rectangle([72,y,W-72,y+150],20,fill=ACCENT,outline=ACCENT_D,width=3)
        text(d,(W//2,y+75),label,H1,(32,26,12),"mm")
    else:
        panel(d,[72,y,W-72,y+150],r=20)
        text(d,(W//2,y+75),label,H1,TEXT,"mm")
    y+=182
text(d,(W-48,H-56),"v0.4.0",SMALL,MUTED,"rm")
img.save("/home/hatch/workspace/gnomoria-port/design/mock-menu.png")

# ---------- TELA 2: OPTIONS ----------
img = Image.new("RGB",(W,H),BG); d = ImageDraw.Draw(img)
header(d,"Options")
y=210
y=section(d,y,"GAMEPLAY")
y=row(d,y,"Autosave","stepper","3 days")
y=row(d,y,"Pause on enemy","toggle",True)
y=row(d,y,"Pause on gnomads","toggle",True)
y=row(d,y,"Pause on merchant","toggle",False)
y=row(d,y,"Auto-generate jobs","toggle",True)
y=row(d,y,"Max game speed","stepper","4x")
y+=26; y=section(d,y,"AUDIO")
y=row(d,y,"Music volume","stepper","100%")
y=row(d,y,"Sound volume","stepper","80%")
y+=26; y=section(d,y,"INTERFACE")
y=row(d,y,"UI scale","stepper","100%")
y=row(d,y,"Language","value","English")
img.save("/home/hatch/workspace/gnomoria-port/design/mock-options.png")

# ---------- TELA 3: EM JOGO ----------
img = Image.new("RGB",(W,H),BG)
try:
    shot = Image.open("/home/hatch/workspace/gnomoria-port/colonia.png").convert("RGB")
    # recorte portrait do centro
    sw,sh = shot.size; cw = int(sh*W/H)
    shot = shot.crop(((sw-cw)//2,0,(sw+cw)//2,sh)).resize((W,H),Image.NEAREST)
    img.paste(shot,(0,0))
except Exception as e:
    print("sem shot",e)
d = ImageDraw.Draw(img,"RGBA")
# barra topo
d.rectangle([0,0,W,118],fill=(24,28,34,235))
d.line([0,118,W,118],fill=EDGE,width=3)
text(d,(36,59),"1 Spr  07:22",BODYB,TEXT,"lm")
# play/pause + velocidade
panel(d,[430,17,514,101],fill=ACCENT,r=14)
d.polygon([(462,38),(462,80),(498,59)],fill=(32,26,12))
panel(d,[528,17,640,101],fill=SURFACE2,r=14)
text(d,(584,59),"1x",BODYB,TEXT,"mm")
text(d,(720,59),"64",BODYB,GREEN,"mm")
text(d,(880,59),"128",BODYB,BLUE,"mm")
text(d,(672,59),"●",SMALL,GREEN,"mm"); text(d,(832,59),"●",SMALL,BLUE,"mm")
# abas
d.rectangle([0,118,W,246],fill=(24,28,34,225))
tabs=["Keep","Goods","Folk","Army","Log","Help"]
tw=W//6
for i,t in enumerate(tabs):
    cx=tw*i+tw//2
    d.ellipse([cx-26,140,cx+26,192],outline=MUTED,width=5)
    text(d,(cx,222),t,SMALL,TEXT,"mm")
d.line([0,246,W,246],fill=EDGE,width=3)
# stepper Z direita
for i,label in enumerate(["◎","Z+","Z−"]):
    y=820+i*150
    panel(d,[W-168,y,W-36,y+132],fill=SURFACE,r=18)
    text(d,(W-102,y+66),label,H1,ACCENT if i==0 else TEXT,"mm")
# dock inferior
d.rectangle([0,H-210,W,H],fill=(24,28,34,240))
d.line([0,H-210,W,H-210],fill=EDGE,width=3)
tools=["Terrain","Farm","Build","Zone","Jobs"]
tw=W//5
for i,t in enumerate(tools):
    cx=tw*i+tw//2
    panel(d,[cx-62,H-188,cx+62,H-64],fill=SURFACE2,r=18)
    text(d,(cx,H-34),t,SMALL,TEXT,"mm")
img.save("/home/hatch/workspace/gnomoria-port/design/mock-ingame.png")
print("ok")
