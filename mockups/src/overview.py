"""Write ../overview.html from ../screens.json."""
import json,html,pathlib
root=pathlib.Path(__file__).resolve().parent.parent
m=json.load(open(root/'screens.json'))
secs=[]
for x in m:
    if not secs or secs[-1][0]!=x['sec']: secs.append((x['sec'],[]))
    secs[-1][1].append(x)
cards=''
for i,(s,items) in enumerate(secs):
    cards+=f'<section><h2><span>{i+1:02d}</span>{html.escape(s)}</h2><div class="grid">'
    for x in items:
        cards+=f'<figure><img src="png/{x["file"]}"><figcaption><b>{x["id"][1:]} · {html.escape(x["title"])}</b><p>{html.escape(x["note"])}</p></figcaption></figure>'
    cards+='</div></section>'
out=f'''<!DOCTYPE html><html><head><meta charset="utf-8"><title>Entropile · screen overview</title><style>
@page{{size:1600px 2000px;margin:0}}
*{{box-sizing:border-box;margin:0;padding:0}}
body{{background:#05060a;color:#ece6d8;font-family:Inter,sans-serif;width:1600px;padding:70px 70px 40px}}
header{{display:flex;justify-content:space-between;align-items:flex-end;border-bottom:1px solid rgba(255,255,255,.1);padding-bottom:28px;margin-bottom:10px}}
h1{{font-family:"Bitstream Charter",Georgia,serif;font-weight:400;font-size:64px}}
.k{{font-family:"JetBrains Mono","DejaVu Sans Mono",monospace;font-size:13px;letter-spacing:.18em;color:#f2c46d;text-transform:uppercase}}
.lead{{font-size:16px;color:#9a97a3;max-width:620px;line-height:1.6;text-align:right}}
section{{padding-top:44px;break-inside:auto}}
h2{{font-family:"Bitstream Charter",Georgia,serif;font-weight:400;font-size:34px;margin-bottom:22px;display:flex;gap:18px;align-items:baseline}}
h2 span{{font-family:"JetBrains Mono","DejaVu Sans Mono",monospace;font-size:15px;color:#f2c46d;letter-spacing:.1em}}
.grid{{display:grid;grid-template-columns:repeat(6,1fr);gap:26px 22px}}
figure{{break-inside:avoid}}
img{{width:100%;border-radius:18px;display:block;border:1px solid rgba(255,255,255,.08)}}
figcaption b{{display:block;font-weight:500;font-size:14px;margin-top:10px}}
figcaption p{{font-size:11.5px;color:#9a97a3;line-height:1.5;margin-top:4px}}
footer{{margin-top:50px;font-size:12px;color:#5d5b66;border-top:1px solid rgba(255,255,255,.08);padding-top:18px}}
</style></head><body>
<header><div><div class="k">Entropile · concept v0.8</div><h1>Every screen of the game</h1></div>
<div class="lead">{len(m)} concept mockups at phone size (430 × 932 pt), designed from the concept document, mostly §5, §7 and §8. Nothing here is a build. Numbers come from the concept and its simulations where it gives them; others are placeholders.</div></header>
{cards}
<footer>Visual language: dark sky whose palette ages from blue-white to gold, amber, deep red and infrared black · serif numerals and titles, Inter for UI, mono for labels · gold for Light and actions · the Witness in faint lowercase italic, never instructing · every control in the lower 40 % of the screen.</footer>
</body></html>'''
open(root/'overview.html','w').write(out)
