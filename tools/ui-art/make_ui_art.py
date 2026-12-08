"""Builds the UI art of the visual pass into unity/Entropile/Assets/_Project/Resources/UI/Art and .../Fonts.

    pip install fonttools pillow
    python3 tools/ui-art/make_ui_art.py            # textures + fonts (fonts are downloaded from github.com/google/fonts)
    node tools/ui-art/make_icons.js                # dock icons (Lucide, ISC) rasterised with Playwright's Chromium

Textures are white or black with alpha, so USS tints them (-unity-background-image-tint-color). Sizes are powers of
two and the .meta files next to them turn off compression and mipmaps (gradients band when compressed).
Fonts: Cormorant Garamond (display numbers, titles, the Witness), Inter (UI text), JetBrains Mono (caps labels),
all SIL Open Font License 1.1 (docs/third-party/), instanced from the variable fonts and subset to Latin, Greek,
punctuation, super/subscripts, arrows, maths and geometric shapes (about 100 KB each).
"""
import math
import os
import random
import sys
import urllib.request
import uuid

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RES = os.path.join(ROOT, "unity", "Entropile", "Assets", "_Project", "Resources")
ART = os.path.join(RES, "UI", "Art")
FONTS = os.path.join(RES, "Fonts")

TEXTURE_META = """fileFormatVersion: 2
guid: {guid}
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {{}}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
  isReadable: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  alphaUsage: 1
  alphaIsTransparency: 1
  textureType: 0
  textureShape: 1
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
  - serializedVersion: 4
    buildTarget: WebGL
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: 4
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 1
  userData:
  assetBundleName:
  assetBundleVariant:
"""


def meta_guid(path):
    """Keep a .meta's guid when it exists, so rebuilding does not churn the repository."""
    meta = path + ".meta"
    if os.path.exists(meta):
        for line in open(meta):
            if line.startswith("guid:"):
                return line.split()[1]
    return uuid.uuid5(uuid.NAMESPACE_URL, "entropile/" + os.path.relpath(path, ROOT)).hex


def save(img, name):
    os.makedirs(ART, exist_ok=True)
    path = os.path.join(ART, name + ".png")
    img.save(path, optimize=True)
    with open(path + ".meta", "w") as f:
        f.write(TEXTURE_META.format(guid=meta_guid(path)))
    print("wrote", os.path.relpath(path, ROOT), img.size)


def smooth(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def gradient_v(w, h, stops, rgb=(255, 255, 255)):
    """A vertical gradient of alpha: stops are (y 0..1, alpha 0..1), smoothly interpolated."""
    img = Image.new("RGBA", (w, h))
    px = img.load()
    for y in range(h):
        v = (y + 0.5) / h
        a = stops[-1][1]
        for (y0, a0), (y1, a1) in zip(stops, stops[1:]):
            if y0 <= v <= y1:
                a = a0 + (a1 - a0) * smooth(0, 1, (v - y0) / (y1 - y0 or 1))
                break
        for x in range(w):
            px[x, y] = rgb + (round(255 * a),)
    return img


def radial(size, falloff, rgb=(255, 255, 255), aspect=1.0):
    """A soft radial glow: alpha = falloff(r) with r = 0 in the middle, 1 at the edge (aspect squashes y)."""
    w, h = size
    img = Image.new("RGBA", size)
    px = img.load()
    for y in range(h):
        for x in range(w):
            dx = (x + 0.5) / w * 2 - 1
            dy = ((y + 0.5) / h * 2 - 1) * aspect
            r = math.sqrt(dx * dx + dy * dy)
            px[x, y] = rgb + (max(0, min(255, round(255 * falloff(r)))),)
    return img


def textures():
    # the Sky's vignette: dark corners and a darker floor under the Cascade sheet (drawn over the Sky, under the HUD)
    w, h = 256, 512
    vig = Image.new("RGBA", (w, h))
    px = vig.load()
    for y in range(h):
        for x in range(w):
            dx = (x + 0.5) / w * 2 - 1
            dy = (y + 0.5) / h * 2 - 1
            r = math.sqrt(dx * dx * 0.9 + dy * dy * 0.55)
            a = 0.78 * smooth(0.55, 1.25, r)
            a = max(a, 0.55 * smooth(0.55, 1.0, (y + 0.5) / h))   # the floor
            a = max(a, 0.35 * smooth(0.25, 0.0, (y + 0.5) / h))   # a little shade behind the status bar
            px[x, y] = (2, 3, 8, round(255 * a))
    save(vig, "vignette")

    # glass: a faint sheen on the top of a sheet or card, over its own background colour
    save(gradient_v(4, 256, [(0, 0.10), (0.06, 0.05), (0.45, 0.0), (1, 0.0)]), "glass")
    # gloss: light on the upper half of a bar or a button, a touch of shade below
    gloss = gradient_v(4, 64, [(0, 0.42), (0.48, 0.10), (0.52, 0.0), (1, 0.0)])
    shade = gradient_v(4, 64, [(0, 0.0), (0.55, 0.0), (1, 0.22)], rgb=(0, 0, 0))
    save(Image.alpha_composite(shade, gloss), "gloss")
    # halo: a wide, soft light behind the Order (tinted by the era); gaussian-ish so it has no edge
    save(radial((256, 256), lambda r: math.exp(-r * r * 3.2) * smooth(1.0, 0.75, r)), "halo")
    # spark: a small hard core with a soft glow, for pips and lit points
    save(radial((64, 64), lambda r: max(math.exp(-r * r * 9), 1.0 if r < 0.18 else 0.0) * smooth(1.0, 0.8, r)), "spark")
    # stardust: sparse fine dots for the screens that cover the Sky (Heat Death, Invariants, return)
    random.seed(7)
    dust = Image.new("RGBA", (256, 512), (0, 0, 0, 0))
    dp = dust.load()
    for _ in range(260):
        x, y = random.randrange(256), random.randrange(512)
        a = random.random() ** 2.2
        dp[x, y] = (255, 248, 230, round(255 * (0.15 + 0.6 * a)))
        if a > 0.8:
            for ox, oy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                if 0 <= x + ox < 256 and 0 <= y + oy < 512:
                    dp[x + ox, y + oy] = (255, 248, 230, round(255 * 0.18))
    save(dust, "stardust")


FONT_SRC = "https://raw.githubusercontent.com/google/fonts/main/ofl/"
FONT_JOBS = [
    ("cormorantgaramond/CormorantGaramond%5Bwght%5D.ttf", {"wght": 300}, "Cormorant-Light"),
    ("cormorantgaramond/CormorantGaramond%5Bwght%5D.ttf", {"wght": 500}, "Cormorant-Medium"),
    ("cormorantgaramond/CormorantGaramond-Italic%5Bwght%5D.ttf", {"wght": 400}, "Cormorant-Italic"),
    ("inter/Inter%5Bopsz,wght%5D.ttf", {"wght": 400, "opsz": 14}, "Inter-Regular"),
    ("inter/Inter%5Bopsz,wght%5D.ttf", {"wght": 600, "opsz": 14}, "Inter-SemiBold"),
    ("jetbrainsmono/JetBrainsMono%5Bwght%5D.ttf", {"wght": 400}, "JetBrainsMono-Regular"),
]
UNICODES = (list(range(0x20, 0x7F)) + list(range(0xA0, 0x180)) + list(range(0x370, 0x400)) + list(range(0x2000, 0x20A0))
            + [0x20AC] + list(range(0x2190, 0x2300)) + list(range(0x25A0, 0x2600)) + [0x2605, 0x2606, 0x2728])


def freeze_lining_figures(font):
    """Cormorant's default figures are old-style (a "1" looks like an "I"); UI Toolkit applies no OpenType features, so
    point the digits' cmap entries at the glyphs the 'lnum' feature would pick (a feature freeze, as pyftfeatfreeze)."""
    if "GSUB" not in font:
        return 0
    gsub = font["GSUB"].table
    mapping = {}
    for rec in gsub.FeatureList.FeatureRecord:
        if rec.FeatureTag != "lnum":
            continue
        for li in rec.Feature.LookupListIndex:
            lookup = gsub.LookupList.Lookup[li]
            for st in lookup.SubTable:
                if lookup.LookupType == 7:
                    st = st.ExtSubTable
                if getattr(st, "mapping", None):
                    mapping.update(st.mapping)
    n = 0
    for table in font["cmap"].tables:
        for cp, glyph in list(table.cmap.items()):
            if glyph in mapping:
                table.cmap[cp] = mapping[glyph]
                n += 1
    return n


def fonts():
    from fontTools.ttLib import TTFont
    from fontTools.varLib import instancer
    from fontTools import subset
    import io
    os.makedirs(FONTS, exist_ok=True)
    cache = {}
    for src, loc, name in FONT_JOBS:
        if src not in cache:
            cache[src] = urllib.request.urlopen(FONT_SRC + src).read()
        f = instancer.instantiateVariableFont(TTFont(io.BytesIO(cache[src])), loc)
        if name.startswith("Cormorant"):
            print("  lining figures:", freeze_lining_figures(f), "cmap entries")
        o = subset.Options()
        o.layout_features = ["kern", "liga", "tnum", "lnum", "sups", "case", "calt", "ccmp", "locl", "mark", "mkmk"]
        o.name_IDs = ["*"]
        o.notdef_outline = True
        s = subset.Subsetter(o)
        s.populate(unicodes=UNICODES)
        s.subset(f)
        path = os.path.join(FONTS, name + ".ttf")
        f.save(path)
        print("wrote", os.path.relpath(path, ROOT), os.path.getsize(path) // 1024, "KB")


if __name__ == "__main__":
    what = sys.argv[1:] or ["textures", "fonts"]
    if "textures" in what:
        textures()
    if "fonts" in what:
        fonts()
