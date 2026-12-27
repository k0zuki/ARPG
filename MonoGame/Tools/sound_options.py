"""Three versions, A, B and C, of each sound the director wants changed. For listening only.

The version the director picks moves to sounds.py, and then this file goes away.
"""
import zlib

import numpy as np

import sounds as s
from sounds import (about, air, band, bell, chord, click, crackle, drive, fade, horn, iron, mix, noise, pluck, ring,
                    room, scatter, skin, swell, thump, wood)


def rustle(seconds, count=26):
    return scatter(seconds, count, lambda: click(.04, s.rng.uniform(900, 2200), s.rng.uniform(3000, 6500), s.rng.uniform(.003, .009)), 1.3)


def spear_a():
    return room(mix((0, .5, air(.1, [1500, 3400], .45) * swell(.1, .07, 1.8)), (.06, 1, wood(.1, about(520), .012)),
                    (.06, .7, click(.09, 900, 4500, .014))), .07)


def spear_b():
    return room(mix((0, .5, air(.2, [500, 1100, 700], .6) * swell(.2, .11, 1.7)), (.1, 1, wood(.2, about(215), .035)),
                    (.1, .6, click(.08, 250, 1800, .012))), .12)


def spear_c():
    return room(mix((0, .7, air(.13, [2000, 3800], .4) * swell(.13, .09, 1.6)), (.08, .8, iron(.35, about(1850), .04, 5)),
                    (.08, .7, wood(.1, about(420), .012))), .12)


def bow_a():
    return room(mix((0, 1, pluck(.6, about(87), .992) * fade(.6, .11)), (0, .4, wood(.1, about(260), .016))), .12)


def bow_b():
    return room(mix((0, .8, click(.04, 700, 4000, .005)), (0, .5, wood(.06, about(640), .008)),
                    (.01, .8, air(.34, [1700, 3100, 2300, 1500], .28) * swell(.34, .07, 1.3))), .1)


def bow_c():
    return room(mix((0, 1, wood(.14, about(330), .02)), (0, .45, pluck(.2, about(165), .97) * fade(.2, .03)),
                    (.02, .2, air(.16, [1500, 900], .5) * swell(.16, .04, 1.5))), .1)


def crossing_a():
    return room(chord(.8, [440, 659.3], .992, .05), .25, .8)


def crossing_b():
    return room(mix((0, 1, bell(.8, 293.7, .12)), (0, .7, skin(.4, 147, .05))), .25, .8)


def crossing_c():
    return room(mix(*[(i * .045, 1 - .2 * i, ring(.5, [(f, 1, .07), (f * 2, .3, .04)], .004)) for i, f in enumerate((880, 1174.7, 1760))]), .3, .8)


def armour_a():
    return room(mix((0, 1, iron(.45, about(930), .06, 8)), (0, .9, click(.05, 1800, 8000, .005)), (.02, .5, iron(.3, about(1370), .035, 7))), .12)


def armour_b():
    plates = [(at, 1 - .16 * i, iron(.3, about(620 + 210 * (i % 3), .06), .035, 7)) for i, at in enumerate((0, .1, .17, .29, .36))]
    return room(mix(*plates, (0, .6, click(.05, 900, 5000, .008))), .14)


def armour_c():
    return room(mix((0, 1, wood(.16, about(290), .025)), (0, .9, scatter(.13, 12, crackle, 1.2)), (.02, .6, iron(.4, about(330), .05, 6))), .14)


def crash_a():
    rubble = scatter(.5, 20, lambda: click(.05, s.rng.uniform(250, 700), s.rng.uniform(1500, 3500), s.rng.uniform(.004, .012)), 1.6)
    return room(mix((0, 1, band(noise(.3), 130, 1500) * fade(.3, .035)), (0, .6, wood(.14, about(170), .025)), (.03, .8, rubble)), .15)


def crash_b():
    return room(mix((0, 1, wood(.35, about(140), .055)), (0, .6, wood(.2, about(310), .03)), (.03, .7, scatter(.28, 16, crackle, 1.5))), .18)


def crash_c():
    clatter = scatter(.4, 9, lambda: iron(.18, s.rng.uniform(600, 1700), .022, 6), 1.5)
    return room(mix((0, 1, iron(.4, about(300), .05)), (0, .8, wood(.2, about(180), .03)), (.04, .7, clatter)), .14)


def fall_a():
    return mix((0, .8, band(noise(.14), 180, 900) * fade(.14, .02, .006)), (0, 1, rustle(.24)))


def fall_b():
    return mix((0, 1, wood(.12, about(200), .02)), (.02, .45, iron(.14, about(1450), .016, 5)), (.07, .3, iron(.12, about(1900), .012, 5)))


def fall_c():
    return mix((0, 1, wood(.08, about(260), .012)), (0, .4, click(.04, 300, 1500, .006)))


def box_a():
    planks = scatter(.13, 6, lambda: wood(.08, s.rng.uniform(600, 1400), .011), 1.5)
    return room(mix((0, .9, click(.05, 900, 6000, .006)), (0, 1, wood(.1, about(480), .016)), (.01, .9, planks)), .08)


def box_b():
    return room(mix((0, .8, scatter(.3, 34, crackle, 1.5)), (0, .7, wood(.08, about(700), .01)), (.02, .5, rustle(.22, 14))), .08)


def box_c():
    debris = scatter(.5, 10, lambda: wood(.16, s.rng.uniform(200, 620), .025), 1.4)
    return room(mix((0, 1, wood(.3, about(155), .045)), (0, .6, scatter(.08, 9, crackle)), (.05, .8, debris)), .16)


def hurt_a():
    return room(mix((0, 1, band(noise(.16), 300, 2400) * fade(.16, .017)), (0, .7, wood(.12, about(240), .018))), .06)


def hurt_b():
    return room(mix((0, .8, iron(.25, about(780), .03, 8)), (0, .8, band(noise(.14), 250, 1500) * fade(.14, .02)), (0, .8, wood(.14, about(210), .024))), .1)


def hurt_c():
    t = s.clock(.45)
    sink = np.sin(2 * np.pi * np.cumsum(np.interp(t, [0, .45], [330, 165])) / s.RATE) * fade(.45, .09, .004)
    return room(mix((0, 1, wood(.14, about(190), .025)), (0, .6, band(noise(.1), 200, 1300) * fade(.1, .014)), (.01, .55, sink)), .1)


def dash_a():
    t = s.clock(.3)
    flap = .45 + .55 * np.abs(np.sin(2 * np.pi * 17 * t))
    return air(.3, [380, 800, 500], .8) * swell(.3, .08, 1.3) * flap


def dash_b():
    return mix((0, 1, band(noise(.1), 160, 900) * fade(.1, .016)), (0, .5, wood(.08, about(230), .012)), (.03, .4, air(.18, [700, 1100, 600], .6) * swell(.18, .06, 1.5)))


def dash_c():
    return air(.16, [1300, 3000, 1900], .42) * swell(.16, .07, 1.8)


def heal_a():
    return room(chord(.8, [293.7, 370, 440], .992, .08), .25, .8)


def heal_b():
    return room(ring(.9, [(587.3, 1, .13), (1174.7, .3, .08), (880, .4, .1)], .006), .3, .8)


def heal_c():
    drops = [(i * .07, 1 - .15 * i, ring(.25, [(f, 1, .04), (f * 2.7, .15, .015)], .003)) for i, f in enumerate((740, 880, 1174.7))]
    return room(mix(*drops), .25, .8)


def orders_a():
    return room(mix((0, 1, horn(.32, [(0, 220)], 1.4)), (.24, 1, horn(.5, [(0, 220)], 1.4))), .22, .9, 2600)


def orders_b():
    return room(mix(*[(at, g, skin(.4, 130, .06)) for at, g in ((0, .8), (.13, .7), (.26, 1))]), .18, .7)


def orders_c():
    return room(mix((0, 1, bell(.9, 698.5, .12)), (.16, .8, bell(.9, 698.5, .12))), .22, .9)


def charge_a():
    return room(mix((0, 1, horn(.95, [(0, 196), (.25, 293.7)], 1.5)), (.05, .5, steps())), .22, .9, 2600)


def steps():
    at, out = 0, []
    for i in range(9):
        out.append((at, .5 + .06 * i, mix((0, 1, wood(.1, about(170), .016)), (0, .6, click(.05, 200, 1400, .008)))))
        at += .17 - .012 * i
    return mix(*out)


def charge_b():
    return room(steps(), .12)


def charge_c():
    t = s.clock(.85)
    scrape = air(.85, [1500, 2100, 3900], .3) * (.6 + .4 * np.sign(np.sin(2 * np.pi * 46 * t))) * swell(.85, .74, 1.2)
    return room(mix((0, .8, scrape), (.72, 1, iron(.6, 1480, .08, 7))), .2, .8)


def strike_a():
    return room(mix((0, .9, air(.42, [3600, 1500, 500], .4) * swell(.42, .3, 1.8)), (.3, 1, band(noise(.35), 250, 2600) * fade(.35, .04)),
                    (.3, .5, ring(.5, [(1244.5, 1, .07), (1318.5, 1, .07), (1864.7, .5, .05)]))), .35, 1.1)


def strike_b():
    return room(mix((0, 1, bell(1.6, 155.6, .28)), (0, .8, bell(1.6, 164.8, .25)), (0, .8, wood(.25, 130, .05)), (0, .5, click(.12, 200, 1600, .02))), .35, 1.3)


def strike_c():
    whisper = air(1.0, [1300, 2500, 900, 1900], .3) * swell(1.0, .12, 1.5)
    return room(mix((0, 1, wood(.3, 120, .045)), (0, .9, band(noise(.25), 130, 1300) * fade(.25, .03)), (.06, .45, whisper)), .25, 1)


OPTIONS = {
    "spear": (spear_a, spear_b, spear_c), "bow": (bow_a, bow_b, bow_c), "crossing": (crossing_a, crossing_b, crossing_c),
    "armour-break": (armour_a, armour_b, armour_c), "wall-crash": (crash_a, crash_b, crash_c),
    "fall": (fall_a, fall_b, fall_c), "box-break": (box_a, box_b, box_c), "hurt": (hurt_a, hurt_b, hurt_c),
    "dash": (dash_a, dash_b, dash_c), "heal": (heal_a, heal_b, heal_c), "orders": (orders_a, orders_b, orders_c),
    "charge": (charge_a, charge_b, charge_c), "spirit-strike": (strike_a, strike_b, strike_c),
}


def make(name, letter):
    """One version, always the same."""
    s.rng = np.random.default_rng(zlib.crc32(f"{name}-{letter}".encode()))
    return s.finish(OPTIONS[name]["ABC".index(letter)]())
