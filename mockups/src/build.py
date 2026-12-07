"""Assemble the screen parts p1..p5.html into screens.html."""
import pathlib
src=pathlib.Path(__file__).resolve().parent
body=''.join((src/f'p{i}.html').read_text() for i in range(1,6))
(src/'screens.html').write_text(f'''<!DOCTYPE html>
<html><head><meta charset="utf-8"><title>Entropile screens</title><link rel="stylesheet" href="style.css"></head><body>
{body}
<script src="draw.js"></script><script src="scenes.js"></script>
</body></html>''')
