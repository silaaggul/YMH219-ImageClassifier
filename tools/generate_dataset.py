# Sentetik veri seti üreticisi: Data/Dataset/{Daire,Kare,Ucgen} klasörlerini oluşturur.
# Kullanım: python tools/generate_dataset.py Data/Dataset   (Pillow gerekir: pip install pillow)
import random, sys, os, math
from PIL import Image, ImageDraw, ImageFilter

root = sys.argv[1]
random.seed(219)
SIZE = 64
classes = ["Daire", "Kare", "Ucgen"]
PER_CLASS = 120

def rand_color():
    return tuple(random.randint(30, 255) for _ in range(3))

def make(cls):
    bg = tuple(random.randint(0, 60) for _ in range(3))
    img = Image.new("RGB", (SIZE, SIZE), bg)
    d = ImageDraw.Draw(img)
    r = random.randint(14, 24)
    cx = SIZE // 2 + random.randint(-6, 6)
    cy = SIZE // 2 + random.randint(-6, 6)
    col = rand_color()
    if cls == "Daire":
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=col)
    elif cls == "Kare":
        a = random.uniform(-10, 10)
        pts = []
        for k in range(4):
            ang = math.radians(45 + 90 * k + a)
            pts.append((cx + r * 1.2 * math.cos(ang), cy + r * 1.2 * math.sin(ang)))
        d.polygon(pts, fill=col)
    else:
        a = random.uniform(-10, 10)
        pts = []
        for k in range(3):
            ang = math.radians(-90 + 120 * k + a)
            pts.append((cx + r * 1.3 * math.cos(ang), cy + r * 1.3 * math.sin(ang)))
        d.polygon(pts, fill=col)
    img = img.filter(ImageFilter.GaussianBlur(random.uniform(0, 0.8)))
    return img

for c in classes:
    out = os.path.join(root, c)
    os.makedirs(out, exist_ok=True)
    for i in range(PER_CLASS):
        make(c).save(os.path.join(out, f"{c.lower()}_{i:03d}.png"))
print("ok")
