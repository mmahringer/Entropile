const {chromium}=require('playwright');
(async()=>{const b=await chromium.launch();const p=await b.newPage({viewport:{width:1920,height:1080}});
await p.goto('file://'+__dirname+'/deck.html');await p.waitForTimeout(800);
const n=await p.$$eval('.slide',s=>s.length);console.log('slides',n);
const over=await p.$$eval('.slide',ss=>ss.map((s,i)=>{const c=s.querySelector('.c');return c.scrollHeight>c.clientHeight+2?i+1:null}).filter(Boolean));console.log('overflow',over);
const sl=await p.$$('.slide');for(let i=0;i<sl.length;i++)await sl[i].screenshot({path:require('os').tmpdir()+`/entropile_slide${i+1}.png`});
await p.pdf({path:__dirname+'/Entropile_Pitch.pdf',width:'1920px',height:'1080px',printBackground:true,preferCSSPageSize:true});
await b.close()})();
