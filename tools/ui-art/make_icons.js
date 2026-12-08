// Rasterises the dock icons (Lucide, ISC licence: icons/LICENSE-lucide.txt) to white 128 px PNGs with Playwright's
// Chromium, into unity/Entropile/Assets/_Project/Resources/UI/Art/icon-<name>.png (+ .meta from a texture next to it).
//   node tools/ui-art/make_icons.js
const fs = require('fs');
const path = require('path');
const { chromium } = require('playwright');

const here = __dirname;
const out = path.join(here, '..', '..', 'unity', 'Entropile', 'Assets', '_Project', 'Resources', 'UI', 'Art');
const icons = { invariants: 'waypoints', patterns: 'spline', observatory: 'telescope', side: 'columns-2', menu: 'menu' };

(async () => {
  const browser = await chromium.launch();
  const page = await browser.newPage({ viewport: { width: 128, height: 128 }, deviceScaleFactor: 1 });
  const meta = fs.readFileSync(path.join(out, 'glass.png.meta'), 'utf8');
  for (const [name, file] of Object.entries(icons)) {
    let svg = fs.readFileSync(path.join(here, 'icons', file + '.svg'), 'utf8')
      .replace(/stroke="currentColor"/, 'stroke="#ffffff"').replace(/stroke-width="2"/, 'stroke-width="1.6"')
      .replace(/width="24"/, 'width="112"').replace(/height="24"/, 'height="112"');
    await page.setContent(`<html><body style="margin:0;background:transparent;display:flex;align-items:center;justify-content:center;width:128px;height:128px">${svg}</body></html>`);
    const target = path.join(out, `icon-${name}.png`);
    await page.screenshot({ path: target, omitBackground: true });
    const guid = require('crypto').createHash('md5').update('entropile/icon-' + name).digest('hex');
    fs.writeFileSync(target + '.meta', meta.replace(/guid: \w+/, 'guid: ' + guid));
    console.log('wrote', path.relative(path.join(here, '..', '..'), target));
  }
  await browser.close();
})();
