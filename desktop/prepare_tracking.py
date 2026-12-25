"""Build a mode-aware startup hook from the matching local Ultraleap 7.3.0 sources."""
from pathlib import Path
import sys
project,out=map(lambda x:Path(x).resolve(),sys.argv[1:3])
out.mkdir(exist_ok=True,parents=True)
rsp=project/'Library/Bee/artifacts/1900b0aP.dag/Ultraleap.Tracking.Core.rsp'
opts=[]
changed=False
for line in rsp.read_text(encoding='utf-8-sig').splitlines():
 if line.startswith(('-out:','-refout:','-analyzer:','/additionalfile:')): continue
 if line.startswith(('-r:"','"')):
  prefix,src=line.split('"')[:2]
  p=project/src
  assert p.is_file(),p
  if p.name=='HandTrackingHintManager.cs':
   s=p.read_text(encoding='utf-8-sig')
   hook='currentHints = UltraleapSettings.Instance.startupHints.ToList();'
   assert s.count(hook)==1
   s=s.replace(hook,'// IronWall modification: avoid opening a LeapC service in webcam and mouse sessions.\n            if (System.Environment.GetEnvironmentVariable("IW_MODE") != "leap") return;\n            '+hook)
   p=out/p.name
   p.write_text(s,encoding='utf8')
   changed=True
  line=prefix+'"'+p.as_posix()+'"'
 opts.append(line)
assert changed
(out/'tracking.rsp').write_text('\n'.join(opts)+'\n',encoding='utf8')
