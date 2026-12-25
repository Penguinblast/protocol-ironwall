from pathlib import Path
from base64 import b64encode
from html import escape
import sys
d=Path(__file__).resolve().parent
a=Path(sys.argv[1])
s=(d/'lab.template.html').read_text(encoding='utf-8-sig')
s=s.replace('@@GESTURES@@',(d/'gestures.js').read_text(encoding='utf-8-sig')).replace('@@LICENSE@@',escape((a/'license.txt').read_text(encoding='utf8')))
for tag,name in [('LIB','vision.mjs'),('LOADER','loader.js'),('WASM','engine.wasm'),('MODEL','hand2.task')]:
 s=s.replace('@@'+tag+'@@',b64encode((a/name).read_bytes()).decode())
Path(sys.argv[2]).write_text(s,encoding='utf8')
