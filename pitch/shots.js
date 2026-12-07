const {chromium}=require('playwright');
(async()=>{const b=await chromium.launch();const p=await b.newPage({viewport:{width:2400,height:1000},deviceScaleFactor:3});
await p.goto('file://'+__dirname+'/mock.html');await p.waitForTimeout(600);
for(const id of ['sky','cascade','fever','return','bang']){await (await p.$('#'+id)).screenshot({path:__dirname+`/screens/mock_${id}.png`});}
await b.close()})();
