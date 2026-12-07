// node render.js [deviceScaleFactor=2] -> ../png/*.png and ../screens.json
const {chromium}=require('playwright');const fs=require('fs');const path=require('path');
(async()=>{const b=await chromium.launch();const dsf=+process.argv[2]||2;const p=await b.newPage({viewport:{width:1400,height:1000},deviceScaleFactor:dsf});
const errs=[];p.on('pageerror',e=>errs.push(e.message));p.on('console',m=>{if(m.type()==='error')errs.push(m.text())});
await p.goto('file://'+path.join(__dirname,'screens.html'));await p.waitForTimeout(800);
const meta=await p.$$eval('.scr',els=>els.map(e=>({id:e.id,sec:e.dataset.sec,title:e.dataset.title,note:e.dataset.note})));
const root=path.join(__dirname,'..'),dir=path.join(root,'png');fs.mkdirSync(dir,{recursive:true});
for(const m of meta){const slug=m.title.toLowerCase().replace(/[^a-z0-9]+/g,'-').replace(/^-|-$/g,'');m.file=`${m.id.slice(1)}_${slug}.png`;await (await p.$('#'+m.id)).screenshot({path:path.join(dir,m.file)})}
fs.writeFileSync(path.join(root,'screens.json'),JSON.stringify(meta,null,1));console.log(meta.length,'screens',errs);await b.close()})();
