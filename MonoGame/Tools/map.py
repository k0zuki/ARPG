"""Bring ChatGPT's map of Skuodas from art/source into the game folder.
Run from the MonoGame folder: python Tools/map.py
The pictures are copied as they are. map.json says where each of them stands, in points of the 1280 x 720 screen, 32 to a tile.
Where one can walk is not decided here but in Core/Oak/scene.json."""
from pathlib import Path
import json
import shutil

art = Path('../art/source')
out = Path('Game/Assets/Oak/Map')
packs = {k: json.loads((art / f'Skuodas-{k}/manifest.json').read_text('utf-8')) for k in ('Crossings-B', 'Oak-and-Ash-B', 'Roads-B')}
# The fire at the ford came later, with order A-004.
ford = json.loads((art / 'A-004/manifest.json').read_text('utf-8'))
water, homes, roads = packs.values()
cells = {i['file']: i for m in packs.values() for i in m['items']}
shutil.rmtree(out, ignore_errors=True)
out.mkdir(parents=True)
for key, m in packs.items():
    for i in m['items']:
        shutil.copyfile(art / f'Skuodas-{key}' / i['file'], out / i['file'])


for f in ford['fires']:
    cells[f['file']] = next(i for i in ford['items'] if i['file'] == f['file'])
    shutil.copyfile(art / 'A-004' / f['file'], out / f['file'])


def name(file):
    return file[:-4]


def move(site, x, y):
    return [site['originPx'][0] + x, site['originPx'][1] + y]


def place(file, at):
    return dict(file=name(file), x=at[0], y=at[1])


def ellipse(at, rest):
    return [*at, *rest, *[0] * (4 - len(rest))]


def fire(f, site=None):
    at = move(site, *f['atPx']) if site else f['atPx']
    glows = [[*(move(site, *g[:2]) if site else g[:2]), *g[2:]] for g in f.get('glows', [])]
    c = cells[f['file']]
    return dict(file=name(f['file']), replaces=f['replacesFire'], x=at[0], y=at[1], cell=c['cell'], anchor=c['anchor'],
                wet=c['frames'] > 24, glows=glows, gain=f.get('glowGain', []))


def leaves(group, site=None):
    return dict(life=group['life'], paths=[[p[0], *([move(site, p[1], p[3])[0], p[2], move(site, p[1], p[3])[1]] if site else p[1:4]), p[4]] for p in group['paths']])


oak, cottage = homes['sites']
plume, pennon = cottage['plume'], roads['pennon']
props, contacts = [], [*roads['groundContacts']]
for site in homes['sites']:
    for p in site['props']:
        props.append(place(p['file'], move(site, *p['offsetPx'])) | dict(foot=move(site, *p['footPx'])[1]))
        contacts += [ellipse(move(site, *p[k][:2]), p[k][2:]) for k in ('contact', 'contactInner') if k in p]
for p in roads['props']:
    props.append(place(p['file'], p['originPx']) | dict(foot=p['footPx'][1]))
    contacts += p.get('contacts', [])
book = dict(
    ground=[place(g['file'], g['originPx']) for g in roads['groundSections']],
    water=[dict(bed=place(s['bed'], s['originPx']), bank=place(s['bank'], move(s, *s['bankOffsetPx'])), current=name(s['current']), cell=s['cell'],
                bands=[[*b[:4], *move(s, *b[4:])] for b in s['bands']], rain=[[*move(s, *r[:2]), r[2]] for r in s['rainSites']]) for s in water['sites']],
    beds=[place(s['bed'], s['originPx']) for s in homes['sites']],
    details=[place(g['file'], g['originPx']) for g in roads['groundDetails']],
    contacts=contacts, props=props,
    fires=[fire(f, s) for s in homes['sites'] for f in s['fires']] + [fire(f) for f in roads['fires'] + ford['fires']],
    leaves=[leaves(oak['leaves'], oak), leaves(roads['leaves'])],
    glints=[[*move(cottage, *g[:2]), *g[2:]] for g in cottage['glints']['paths']],
    plume=place(plume['file'], move(cottage, *plume['offsetPx'])) | dict(size=plume['drawSizePx'], cell=cells[plume['file']]['cell']),
    pennon=place(pennon['file'], pennon['atPx']) | dict(parent=name(pennon['parent']), cell=cells[pennon['file']]['cell'], anchor=cells[pennon['file']]['anchor']),
    # Trees, stones and bushes: atlas number, foot y, left, top, width, height, mirrored, shade.
    plants=[[r[0], r[2], *r[3:9]] for r in roads['atlasRows']])
(out / 'map.json').write_text('{\n' + ',\n'.join(f' {json.dumps(k)}: {json.dumps(v, separators=(",", ":"))}' for k, v in book.items()) + '\n}\n', 'utf-8')
print(len(cells), 'pictures,', len(props), 'landmarks and fences,', len(book['plants']), 'plants and stones')
