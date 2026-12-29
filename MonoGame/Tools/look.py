"""Pack Tools/look.glsl and Tools/linen.glsl into Game/Assets/Oak/Look, in the form in which MonoGame loads a program for the graphics card.
Run from the MonoGame folder after every change of one of them: python Tools/look.py
MonoGame's own tool for this needs Windows or Wine. For OpenGL the file only wraps the plain text, so it is written here directly:
version 11 of the format, as MonoGame 3.8.6 reads it (Effect.cs and Shader.cs). A newer MonoGame may need a change here."""
from pathlib import Path
import struct

FLOAT, VECTOR, OBJECT, TEXTURE = 3, 1, 3, 7


def number(n):
    return struct.pack('<i', n)


def word(s):
    assert len(s) < 128
    return bytes([len(s)]) + s.encode('ascii')


def parameter(kind, type_, name, rows, columns):
    # No annotations, no elements, no members, and zeros as the first value.
    values = bytes(4 * rows * columns) if type_ == FLOAT else b''
    return bytes([kind, type_]) + word(name) + word('') + number(0) + bytes([rows, columns]) + number(0) + number(0) + values


def key(data):
    h = 2166136261
    for b in data:
        h = (h ^ b) * 16777619 & 0xffffffff
    signed = lambda x: x - (1 << 32) if x & 0x80000000 else x
    h = (h + (h << 13)) & 0xffffffff
    h ^= signed(h) >> 7 & 0xffffffff
    h = (h + (h << 3)) & 0xffffffff
    h ^= signed(h) >> 17 & 0xffffffff
    return (h + (h << 5)) & 0xffffffff


def pack(source, target, numbers, block):
    """numbers: the names of the values the game sets, in the order of the vec4s in "block"."""
    code = Path(source).read_text(encoding='ascii').replace('\r\n', '\n').encode('ascii')
    n = len(numbers)
    body = b''.join([
        # One block of numbers, 16 bytes for each value.
        number(1), word(block), struct.pack('<h', 16 * n), number(n), b''.join(struct.pack('<iH', i, 16 * i) for i in range(n)),
        # One program, for pixels. It reads one picture (the last parameter) and the block of numbers. SpriteBatch brings the other half.
        number(1), b'\0', word(source), word('main'), number(len(code)), code,
        bytes([1, 0, 0, 0, 0]), word('ps_s0'), bytes([n]), bytes([1, 0]), bytes([0]),
        number(n + 1), *(parameter(VECTOR, FLOAT, name, 1, 4) for name in numbers), parameter(OBJECT, TEXTURE, 'Texture', 0, 0),
        # One way of drawing with one pass, which leaves blending and the rest to the game.
        number(1), word('Look'), number(0), number(1), word(''), number(0), number(-1), number(0), b'\0\0\0'])
    out = Path('Game/Assets/Oak/Look') / target
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_bytes(b'MGFX' + bytes([11, 0]) + struct.pack('<I', key(body)) + body + b'MGFX')
    print(f'{out}: {out.stat().st_size} bytes')


pack('Tools/look.glsl', 'firelight.mgfx', ['Place', 'Strength', 'Daylight'], 'look')
pack('Tools/linen.glsl', 'linen.mgfx', ['Strength'], 'linen')
