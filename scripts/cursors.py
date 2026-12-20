"""Build web and WinForms cursors from the same vector, with a (0,0) tip."""
import struct, subprocess
from pathlib import Path
from PIL import Image
for active in (False, True):
    name = 'nail-active' if active else 'nail'
    color = '#ffffff' if active else '#bbcde6'
    gem = '#99efff' if active else '#384c71'
    svg = f'''<svg xmlns="http://www.w3.org/2000/svg" width="32" height="32">
    <g transform="translate(-2 -2)" stroke="#060916" stroke-width="1.3" stroke-linejoin="round">
    <path d="M2 2L19 12L22 18L18 22L12 19Z" fill="{color}"/>
    <path d="M2 2L18 18L15 21Z" fill="#758bab" stroke="none"/>
    <path d="M18 20L20 18L30 27L27 30Z" fill="#a5b6d2"/>
    <path d="M9 24Q17 22 17 17Q22 17 24 9Q29 19 21 21Q19 29 9 24Z" fill="{color}"/>
    <path d="M15 19L20 15L23 20L19 23Z M25 27L27 25L31 30L30 31Z" fill="{gem}"/>
    </g>
    <path d="M0 0L14 12" stroke="white" stroke-width="1.2"/>
    </svg>'''
    png = Path('docs/images/'+name+'.png')
    subprocess.run(['rsvg-convert','-o',str(png)],input=svg.encode(),check=True)
    im = Image.open(png).convert('RGBA').transpose(Image.Transpose.FLIP_TOP_BOTTOM)
    mask = im.getchannel('A').point(lambda a: 255 if not a else 0).convert('1')
    dib = struct.pack('<IiiHHIIiiII',40,32,64,1,32,0,4096,0,0,0,0)+im.tobytes('raw','BGRA')+mask.tobytes()
    Path('installer/'+name+'.cur').write_bytes(struct.pack('<HHHBBBBHHII',0,2,1,32,32,0,0,0,0,len(dib),22)+dib)
