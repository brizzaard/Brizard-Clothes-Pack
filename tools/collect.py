"""Import standalone ViceRPF builds only. Run from this repository."""
import hashlib,json,subprocess,sys,zipfile
from pathlib import Path
import numpy as np
vice,game=map(Path,sys.argv[1:3])
h=lambda data:hashlib.sha256(data).hexdigest()
dest=Path("assets")
inputs=json.loads(Path("collection.json").read_text())
single=len(sys.argv)==4
if single:
    inputs=[item for item in inputs if item['id']==sys.argv[3]]
    if len(inputs)!=1: raise ValueError('Unknown mod')
    dest=Path('dist')/inputs[0]['id']
    dest.mkdir(exist_ok=True,parents=True)
raw={}; edits={}; textures={}; items=[]
for entry in inputs:
    src=Path("..")/entry["folder"]/entry["archive"]
    with zipfile.ZipFile(src) as z:
        manifest=json.loads(z.read("vicerpf-mod.json"))
        if manifest["build"]!="1.0.2.1" or manifest["name"]!=entry["id"]: raise ValueError(src)
        if entry.get("version",manifest["version"])!=manifest["version"]: raise ValueError(src)
        for key in manifest["files"]:
            data=z.read(key)
            if key.endswith(".png"):
                if key in textures:raise ValueError("Duplicate texture "+key)
                textures[key]=data
                continue
            if not key.endswith(".zmt"):raise ValueError(key)
            if key not in raw:
                raw[key]=subprocess.check_output([vice,"--exe",game/"game_scarlett_master.exe","cat",game/key])
                edits[key]={}
            if len(data)!=len(raw[key]):raise ValueError(key)
            delta=np.flatnonzero(np.frombuffer(raw[key],"u1")!=np.frombuffer(data,"u1"))
            if not len(delta) or len(delta)>5000:raise ValueError("Review patch size "+key)
            for i in delta:
                if i in edits[key] and edits[key][i]!=data[i]:raise ValueError("Overlapping edits "+key)
                edits[key][int(i)]=data[i]
        items.append(entry["character"]+" - "+entry["id"]+" "+manifest["version"])
lines=[]
for key,base in sorted(raw.items()):
    merged=bytearray(base)
    for i,b in edits[key].items():merged[i]=b
    lines.append(" ".join([key,h(base),h(merged)]+[f"{i}:{b}" for i,b in sorted(edits[key].items())]))
    print(key,len(edits[key]))
for key,data in sorted(textures.items()):
    (dest/Path(key).name).write_bytes(data)
    lines.append(key+" "+h(data))
(dest/"index.txt").write_text("\n".join(lines)+"\n")
meta=dict(name="brizard-clothes-pack",author="Brizard",version="1.6.0",build="1.0.2.1",description="Brizard Clothes Pack | "+" / ".join(items),files=sorted([*raw,*textures]))
if single: meta.update(name=manifest["name"],version=manifest["version"],description=manifest["name"])
(dest/"vicerpf-mod.json").write_text(json.dumps(meta,indent=2))
