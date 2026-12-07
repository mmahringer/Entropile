function rng(s){return function(){s|=0;s=s+0x6D2B79F5|0;let t=Math.imul(s^s>>>15,1|s);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}}
function glow(c,x,y,r,col,a){const g=c.createRadialGradient(x,y,0,x,y,r);g.addColorStop(0,col);g.addColorStop(1,'rgba(0,0,0,0)');c.globalAlpha=a;c.fillStyle=g;c.fillRect(x-r,y-r,2*r,2*r);c.globalAlpha=1}
function stars(c,r,n,W,H,cols,m,a){for(let i=0;i<n;i++){c.globalAlpha=a*(.3+r()*.7);c.fillStyle=cols[r()*cols.length|0];c.beginPath();c.arc(r()*W,r()*H,r()*m+.3,0,7);c.fill()}c.globalAlpha=1}
function nebula(c,r,x,y,col){for(let i=0;i<7;i++)glow(c,x+(r()-.5)*70,y+(r()-.5)*50,40+r()*40,col,.25)}
function cluster(c,r,x,y,col){glow(c,x,y,40,col,.3);for(let i=0;i<14;i++){c.fillStyle=col;c.globalAlpha=.6+r()*.4;c.beginPath();c.arc(x+(r()-.5)*36,y+(r()-.5)*36,r()*1.8+.6,0,7);c.fill()}c.globalAlpha=1}
function system(c,x,y,col){glow(c,x,y,34,col,.45);c.strokeStyle='rgba(230,220,192,.35)';c.lineWidth=1;[14,22,30].forEach(rr=>{c.beginPath();c.ellipse(x,y,rr,rr*.45,-.3,0,7);c.stroke()});c.fillStyle=col;c.beginPath();c.arc(x,y,5,0,7);c.fill();c.fillStyle='#cfe3ff';c.beginPath();c.arc(x+20,y-4,2.2,0,7);c.fill()}
function bio(c,x,y,col){col=col||'#7fe0c4';glow(c,x,y,46,col,.45);const g=c.createRadialGradient(x-4,y-4,1,x,y,13);g.addColorStop(0,'#bff5e4');g.addColorStop(1,'#1d6b5c');c.fillStyle=g;c.beginPath();c.arc(x,y,13,0,7);c.fill()}
function mind(c,r,x,y){glow(c,x,y,44,'#b9a6ff',.35);const p=[];for(let i=0;i<7;i++)p.push([x+(r()-.5)*56,y+(r()-.5)*46]);c.strokeStyle='rgba(185,166,255,.55)';c.lineWidth=.8;for(let i=0;i<p.length;i++)for(let j=i+1;j<p.length;j++)if(r()<.45){c.beginPath();c.moveTo(...p[i]);c.lineTo(...p[j]);c.stroke()}c.fillStyle='#e2d9ff';p.forEach(q=>{c.beginPath();c.arc(q[0],q[1],1.8,0,7);c.fill()})}
function arch(c,x,y){glow(c,x,y,40,'#a9c7d6',.3);c.strokeStyle='rgba(200,225,235,.8)';c.fillStyle='rgba(169,199,214,.22)';c.lineWidth=1;[[0,-18,8,0,0,14,-8,0],[10,-6,16,4,10,12,5,3]].forEach(q=>{c.beginPath();c.moveTo(x+q[0],y+q[1]);c.lineTo(x+q[2],y+q[3]);c.lineTo(x+q[4],y+q[5]);c.lineTo(x+q[6],y+q[7]);c.closePath();c.fill();c.stroke()})}
function dwarf(c,x,y){glow(c,x,y,30,'#e8893a',.45);c.fillStyle='#d9503a';c.beginPath();c.arc(x,y,6,0,7);c.fill()}
function hole(c,x,y){glow(c,x,y,46,'#e8893a',.35);c.strokeStyle='rgba(242,196,109,.8)';c.lineWidth=2;c.beginPath();c.ellipse(x,y,20,7,-.2,0,7);c.stroke();c.fillStyle='#000';c.beginPath();c.arc(x,y,10,0,7);c.fill();c.strokeStyle='rgba(255,220,160,.6)';c.lineWidth=1;c.beginPath();c.arc(x,y,11,0,7);c.stroke()}
function thread(c,pts,col,w,a,dash){c.save();c.strokeStyle=col;c.globalAlpha=a;c.lineWidth=w;c.shadowColor=col;c.shadowBlur=12;if(dash)c.setLineDash(dash);c.beginPath();c.moveTo(...pts[0]);for(let i=1;i<pts.length;i++){const [x0,y0]=pts[i-1],[x1,y1]=pts[i];c.quadraticCurveTo((x0+x1)/2+(y1-y0)*.18,(y0+y1)/2-(x1-x0)*.18,x1,y1)}c.stroke();c.restore()}
function ringSel(c,x,y,rr,col){c.save();c.strokeStyle=col||'rgba(255,255,255,.5)';c.setLineDash([3,4]);c.beginPath();c.arc(x,y,rr,0,7);c.stroke();c.restore()}
function flare(c,x,y){glow(c,x,y,110,'#ffffff',.22);glow(c,x,y,60,'#f2c46d',.5);c.save();c.strokeStyle='rgba(255,236,190,.55)';c.lineWidth=1;for(let i=0;i<12;i++){const a=i*Math.PI/6;c.beginPath();c.moveTo(x+Math.cos(a)*18,y+Math.sin(a)*18);c.lineTo(x+Math.cos(a)*(i%2?44:70),y+Math.sin(a)*(i%2?44:70));c.stroke()}c.restore()}
function finger(c,x,y){c.save();c.globalAlpha=.8;c.fillStyle='rgba(255,255,255,.18)';c.strokeStyle='rgba(255,255,255,.7)';c.lineWidth=1.5;c.beginPath();c.arc(x,y,17,0,7);c.fill();c.stroke();c.restore()}
const PAL={blue:['#cfe3ff','#ffffff','#f2c46d'],gold:['#f2c46d','#ffe9b8','#e6dcc0'],amber:['#e8893a','#f2c46d','#c4412f'],red:['#c4412f','#e8893a','#7a1d18'],ir:['#5a1a1a','#3a1012','#7a2a20']};
function bg(c,r,W,H,era,n){
 if(era==='blue'){glow(c,200,350,420,'#1f2a48',.6);glow(c,350,650,300,'#3a2414',.25)}
 if(era==='gold'){glow(c,200,330,420,'#2c2616',.7);glow(c,320,620,320,'#1f2a48',.35)}
 if(era==='amber'){glow(c,215,600,520,'#4a2210',.7);glow(c,215,300,300,'#2a1c14',.5)}
 if(era==='red'){glow(c,215,700,600,'#6a1812',.8);glow(c,215,420,380,'#c4412f',.22)}
 if(era==='ir'){glow(c,215,600,560,'#2a0a0c',.9)}
 const big=era==='ir'||era==='red';stars(c,r,n||(big?120:340),W,H,PAL[era],big?2:1.2,big?.4:.6)}
// scene helper: nodes list of [type,x,y]
function scene(c,r,W,H,era,nodes,threads){bg(c,r,W,H,era);(threads||[]).forEach(t=>thread(c,...t));nodes.forEach(([t,x,y,col])=>{({neb:()=>nebula(c,r,x,y,col||'#7d8fd0'),clu:()=>cluster(c,r,x,y,col||'#e6dcc0'),sys:()=>system(c,x,y,col||'#f2c46d'),bio:()=>bio(c,x,y,col),mind:()=>mind(c,r,x,y),arch:()=>arch(c,x,y),dwarf:()=>dwarf(c,x,y),hole:()=>hole(c,x,y)})[t]()})}
function memnode(c,x,y,col,hot){glow(c,x,y,hot?60:40,col,hot?.55:.4);c.fillStyle=col;c.beginPath();c.arc(x,y,hot?7:5,0,7);c.fill();if(hot){c.save();c.strokeStyle='rgba(232,137,58,.7)';c.setLineDash([2,3]);c.beginPath();c.arc(x,y,18,0,7);c.stroke();c.restore()}}
