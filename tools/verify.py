"""Read back every installed entry from a dedicated test directory."""
import sys,subprocess,hashlib,json,tempfile
from pathlib import Path
from PIL import Image,ImageChops,ImageStat
v,g,m=map(Path,sys.argv[1:])
assets=Path(__file__).resolve().parents[1]/'assets'
def run(*a):return subprocess.check_output([v,'--exe',g/'game_scarlett_master.exe',*a])
state=json.loads((m/'vicerpf/mods.json').read_bytes())
assert [i['name'] for i in state['mods']]==['brizard-clothes-pack']
for line in (assets/'index.txt').read_text().splitlines():
    f,*checks=line.split()
    src=m/'rpf'/f
    if f.endswith('.zmt'):
        assert hashlib.sha256(run('cat',src)).hexdigest()==checks[1]
    else:
        with tempfile.TemporaryDirectory() as out:
            run('convert',src,'-o',out)
            im=Image.open(Path(out)/src.parent.name/src.name).convert('RGBA')
            ref=Image.open(assets/src.name).convert('RGBA')
            assert ref.size==im.size
            err=ImageStat.Stat(ImageChops.difference(im,ref)).mean
            assert err[3]<2 and max(err[:3])<10,err
    print('OK',f)

# Vodka reads the following palette chunks using the first stream's size.
import zlib
def palette_start(path):
    with open(path,'rb') as f:
        f.seek(452243456)
        data=f.read(65536)
    stream=zlib.decompressobj()
    out=stream.decompress(data)
    assert stream.eof and len(out)==65536 and out.startswith(b'PSIN')
    return len(data)-len(stream.unused_data)
assert palette_start(g/'data.rpf')==palette_start(m/'rpf/data.rpf')
print('OK palette stream boundary')
