import sys,math,statistics,bisect,csv
from pathlib import Path
q=Path(Path('build/250/path').read_text().strip())
def read(role):
 rows=[]
 for line in (q/(role+'seventh.dat')).read_text().splitlines():
  t,i,*ds=line.split()
  d={}
  for item in ds:
   k,x,y,r,c=item.split(',')
   d[k]=(float(x),float(y),int(r),int(c))
  rows.append((int(t),int(i),d))
 print(role,'frames',len(rows),'skips',sum(b[1]-a[1]-1 for a,b in zip(rows,rows[1:])), 'active',sum(bool(r[2]) for r in rows))
 return rows
a,b=read('Host'),read('Guest')
def keys(rows):return set(k for _,_,d in rows for k in d)
print('Host, guest, shared',len(keys(a)),len(keys(b)),len(keys(a)&keys(b)))
times=[r[0] for r in a]
def measure(lag):
 ds=[];skew=[];same=close=total=draw=collide=diff=extra=0
 out=[]
 for t,i,d in b:
  target=t-lag*10000
  j=bisect.bisect_left(times,target)
  if j==0 or j>=len(a):continue
  if target-times[j-1]<times[j]-target:j-=1
  u,k,h=a[j]
  if not (h or d):continue
  total+=1
  skew.append(abs(target-u)/10000)
  common=d.keys()&h.keys()
  delta=[math.dist(d[n][:2],h[n][:2]) for n in common]
  ds.extend(delta)
  same+=d.keys()==h.keys()
  close+=d.keys()==h.keys() and max(delta,default=0)<=.1
  draw+=sum(h[n][2] and d[n][2] for n in common)
  collide+=sum(h[n][3] and d[n][3] for n in common)
  diff+=sum(h[n][3]!=d[n][3] for n in common);extra+=sum(h[n][3]==0 and d[n][3]==1 for n in common)
  out.append([i,k,round((t-u)/10000,3),len(h),len(d),len(common),round(max(delta),4) if delta else ''])
 if not ds:return
 ds.sort()
 print("individual within .1",bisect.bisect_right(ds,.1),"max",max(ds))
 print('lag',lag,'frames',total,'same',same,'within .1',close,'pairs',len(ds),'median',round(statistics.median(ds),3),'p95',round(ds[int(.95*len(ds))],3),'skew',round(statistics.median(skew),2),'renderer',draw,'collider',collide,'diff',diff,'extra',extra)
 if lag==0:
  with open('build/250/frames.csv','w') as f:
   w=csv.writer(f);w.writerow(['guest_frame','host_frame','guest_minus_host_ms','host_count','guest_count','common_ids','max_offset_units']);w.writerows(out)
native=set((q/"native7.ids").read_text().split());print("native",len(native),"missing host",len(native-keys(a)),"missing guest",len(native-keys(b)))
measure(0)
