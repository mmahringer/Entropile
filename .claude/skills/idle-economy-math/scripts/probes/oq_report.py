import sys,pickle
sys.path.insert(0, __import__('os').path.join(__import__('os').path.dirname(__file__), '..'))
import balance_sim as b
for f in sys.argv[1:]:
    res=pickle.load(open(f,'rb'))
    for v in sorted({k[0] for k in res}):
        c=b.calibrate(res[(v,'steady')][0],77)
        print(v,'calib',round(c,4))
        for p in ('casual','steady','engaged'):
            rec,log,br=res[(v,p)]
            inv={n:round(d,1) for d,n in log}
            f2=b.day_reaching(b.clarity_curve(rec,c),100)
            w1=b.avg_meaning(rec,0,7)*100
            ws=[sum(r['constants'] for r in rec if d<=r['day']<d+1) for d in range(7)]
            fever=[r for r in rec if r['day']<7 and r['present']]; fs=sum(r['fever'] for r in fever)/max(1,len(fever))
            print(f"  {p:8} Emerg {inv.get('Emergence')} DSO {inv.get('Directed Self-Organization')} Knot {inv.get('Knotwork')} Braid {inv.get('Braid')} Arch {inv.get('Archives')} finale {f2 and round(f2,1)} | wk1 M {w1:.0f}% wk1 C/day {[round(x) for x in ws]} fever {fs:.0%}")
