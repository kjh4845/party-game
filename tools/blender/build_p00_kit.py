"""Build the first map's kit (MAP_P00_CONSTRUCTION_DROP, 2026-11-12): the roof, the tower crane and the two
kinds of obstacle, as chunky toy-set shapes (bevelled blocks, flat colours).

Blender -b -P build_p00_kit.py -- <kit.blend> <fbx-dir>

Everything is laid out in the game's coordinates (metres; x east, y up, z north; the roof's top is y = 0 and its
middle the origin) and turned into Blender's on the way in (U). One mesh per module, one material slot per colour;
the game gives the slots their materials by name (ConstructionDropGreybox), so the colours here are only for
looking at the .blend. Nothing here is collision: the game keeps its own boxes.

Besides the FBX files it writes P00Kit.json: for each module the material names in slot order, which is the
order of the mesh's parts in the game (the importer's own material names are not relied on).

Modules: P00_Roof (deck panels, hazard-striped edge band and grab lip in one stripe field, side panels, pad outline,
spawn marks),
P00_Crane (mast from the street, cab, jib over the roof, counter-jib, trolley, hook and load),
P00_BeamBundle (3.0 x 0.5 x 0.9 m) and P00_BagPallet (1.2 x 0.75 x 1.0 m).
"""
import json
import math
import sys
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix, Vector

ROOF_X, ROOF_Z, SLAB = 14.0, 10.0, 1.5
BAND = 0.9
# Hazard stripes, measured along an edge. One field for the whole roof (see stripes): 0.5 m puts a stripe's middle on
# every corner of the 14 x 10 m roof, so the two lips meeting at a corner show the same colour.
STRIPE = 0.5
STREET = -60.0
SPAWNS = ((-3.5, -2.0), (3.5, 2.0), (-3.5, 2.0), (3.5, -2.0))

COLOURS = {
    "Concrete": (0.52, 0.53, 0.54), "ConcreteDark": (0.30, 0.31, 0.33), "DeckPanel": (0.50, 0.51, 0.53),
    "StripeDark": (0.17, 0.18, 0.20), "PaintLine": (0.28, 0.30, 0.33),
    "HazardYellow": (0.95, 0.74, 0.10), "Bolt": (0.24, 0.26, 0.29), "CraneYellow": (0.93, 0.72, 0.10),
    "CraneDark": (0.20, 0.22, 0.25), "Glass": (0.22, 0.34, 0.46), "Counterweight": (0.42, 0.43, 0.45),
    "LoadSteel": (0.38, 0.44, 0.52), "BeamEnd": (0.70, 0.72, 0.74), "Timber": (0.62, 0.50, 0.36),
    "BagPaper": (0.70, 0.66, 0.58), "BagBand": (0.26, 0.36, 0.46), "Strap": (0.16, 0.17, 0.19),
}


def U(p):
    """Game coordinates to Blender's (the FBX round trip turns Blender x, y into game -x, -z)."""
    return Vector((-p[0], -p[2], p[1]))


def material(name):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
        m.diffuse_color = (*COLOURS[name], 1.0)
        m.use_nodes = True
        bsdf = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        bsdf.inputs["Base Color"].default_value = (*COLOURS[name], 1.0)
        bsdf.inputs["Roughness"].default_value = 0.85
    return m


class Module:
    """Pieces gathered into one mesh. Each piece may be bevelled before it is joined."""

    def __init__(self, name):
        self.name, self.pieces = name, []

    def _add(self, bm, mat, bevel, segments):
        mesh = bpy.data.meshes.new(self.name + "_piece")
        bm.to_mesh(mesh)
        bm.free()
        obj = bpy.data.objects.new(self.name + "_piece", mesh)
        bpy.context.scene.collection.objects.link(obj)
        mesh.materials.append(material(mat))
        if bevel > 0:
            mod = obj.modifiers.new("Bevel", "BEVEL")
            mod.width, mod.segments, mod.limit_method, mod.angle_limit = bevel, segments, "ANGLE", math.radians(40)
        self.pieces.append(obj)
        return obj

    def box(self, centre, size, mat, bevel=0.0, segments=2, yaw=0.0):
        """A block size (x, y, z) in game axes, centred, turned yaw degrees about the vertical."""
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1.0)
        bmesh.ops.scale(bm, vec=(size[0], size[2], size[1]), verts=bm.verts)
        if yaw:
            bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=Matrix.Rotation(math.radians(yaw), 3, "Z"), verts=bm.verts)
        bmesh.ops.translate(bm, vec=U(centre), verts=bm.verts)
        return self._add(bm, mat, bevel, segments)

    def beam(self, a, b, thickness, mat, bevel=0.0):
        """A square bar from a to b."""
        a, b = U(a), U(b)
        bm = bmesh.new()
        bmesh.ops.create_cube(bm, size=1.0)
        bmesh.ops.scale(bm, vec=(thickness, thickness, (b - a).length), verts=bm.verts)
        bmesh.ops.transform(bm, matrix=Matrix.Translation((a + b) * 0.5) @ (b - a).to_track_quat("Z", "Y").to_matrix().to_4x4(), verts=bm.verts)
        return self._add(bm, mat, bevel, 1)

    def cylinder(self, centre, radius, length, mat, axis="y", sides=20, bevel=0.0):
        """A cylinder along a game axis."""
        bm = bmesh.new()
        bmesh.ops.create_cone(bm, cap_ends=True, segments=sides, radius1=radius, radius2=radius, depth=length)
        turn = {"y": Matrix.Identity(3), "x": Matrix.Rotation(math.radians(90), 3, "Y"), "z": Matrix.Rotation(math.radians(90), 3, "X")}[axis]
        bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=turn, verts=bm.verts)
        bmesh.ops.translate(bm, vec=U(centre), verts=bm.verts)
        return self._add(bm, mat, bevel, 2)

    def slab(self, outline, top, thickness, mat):
        """A flat piece: outline is its top face as (x, z) points, seen from above."""
        bm = bmesh.new()
        up = [bm.verts.new(U((x, top, z))) for x, z in outline]
        down = [bm.verts.new(U((x, top - thickness, z))) for x, z in outline]
        n = len(outline)
        faces = [bm.faces.new(up), bm.faces.new(list(reversed(down)))]
        faces += [bm.faces.new((up[(i + 1) % n], up[i], down[i], down[(i + 1) % n])) for i in range(n)]
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        return self._add(bm, mat, 0.0, 1)

    def prism(self, face, depth, mat):
        """A flat-sided piece: one face as game points in order, pushed out by depth."""
        bm = bmesh.new()
        near = [bm.verts.new(U(p)) for p in face]
        far = [bm.verts.new(U((p[0] + depth[0], p[1] + depth[1], p[2] + depth[2]))) for p in face]
        n = len(face)
        bm.faces.new(near)
        bm.faces.new(list(reversed(far)))
        for i in range(n):
            bm.faces.new((near[(i + 1) % n], near[i], far[i], far[(i + 1) % n]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        return self._add(bm, mat, 0.0, 1)

    def i_beam(self, centre, length, depth, width, mat, along="x", web=0.05, flange=0.05, end=None):
        """An I-section: two flanges and a web, lying along x or z; end caps in another colour if asked."""
        size = (lambda l, h, w: (l, h, w)) if along == "x" else (lambda l, h, w: (w, h, l))
        x, y, z = centre
        self.box((x, y + depth / 2 - flange / 2, z), size(length, flange, width), mat, 0.012)
        self.box((x, y - depth / 2 + flange / 2, z), size(length, flange, width), mat, 0.012)
        self.box(centre, size(length, depth - 2 * flange, web), mat)
        if end:
            for s in (-1, 1):
                p = (x + s * (length / 2 + 0.004), y, z) if along == "x" else (x, y, z + s * (length / 2 + 0.004))
                self.box(p, size(0.008, depth, width), end)

    def finish(self):
        bpy.ops.object.select_all(action="DESELECT")
        for obj in self.pieces:
            obj.select_set(True)
        bpy.context.view_layer.objects.active = self.pieces[0]
        bpy.ops.object.convert(target="MESH")
        bpy.ops.object.join()
        obj = bpy.context.view_layer.objects.active
        obj.name = obj.data.name = self.name
        # Flat faces stay flat, bevels shade round.
        obj.data.shade_smooth()
        obj.data.set_sharp_from_angle(angle=math.radians(38))
        mod = obj.modifiers.new("Normals", "WEIGHTED_NORMAL")
        mod.keep_sharp, mod.weight = True, 100
        bpy.ops.object.modifier_apply(modifier=mod.name)
        return obj


def clip(poly, lo, hi, axis):
    """Keep the part of a convex outline between lo and hi along x (0) or z (1), or of axis(point) if it is a function."""
    f = axis if callable(axis) else (lambda p: p[axis])
    for bound, keep in ((lo, lambda v: v >= lo - 1e-9), (hi, lambda v: v <= hi + 1e-9)):
        out = []
        for i, p in enumerate(poly):
            q = poly[(i + 1) % len(poly)]
            if keep(f(p)):
                out.append(p)
            if keep(f(p)) != keep(f(q)):
                t = (bound - f(p)) / (f(q) - f(p))
                out.append((p[0] + t * (q[0] - p[0]), p[1] + t * (q[1] - p[1])))
        poly = out
        if len(poly) < 3:
            return []
    area = sum(poly[i][0] * poly[(i + 1) % len(poly)][1] - poly[(i + 1) % len(poly)][0] * poly[i][1] for i in range(len(poly)))
    return poly if abs(area) > 1e-8 else []


def stripes(lo, hi):
    """The hazard stripes whose field value c = x - z falls in lo..hi: (k, from, to) with yellow for even k.

    The roof has one field of stripes, at 45 degrees and STRIPE wide along an edge, with a yellow one through the
    middle (so a half turn of the roof gives the same picture). The floor band is the part of it inside the band's
    frame, corners included, and the lip continues it folded down over the edge."""
    k = math.floor(lo / STRIPE + 0.5)
    while (k - 0.5) * STRIPE < hi:
        yield k, (k - 0.5) * STRIPE, (k + 0.5) * STRIPE
        k += 1


def roof():
    m = Module("P00_Roof")
    hx, hz, deck = ROOF_X / 2, ROOF_Z / 2, 0.03
    # The slab itself, seen in the joints between the panels.
    m.box((0, -(SLAB + deck) / 2, 0), (ROOF_X, SLAB - deck, ROOF_Z), "ConcreteDark")
    # Deck panels on a 2 m grid inside the edge band.
    xs = [-(hx - BAND)] + [x for x in range(-5, 6, 2)] + [hx - BAND]
    zs = [-(hz - BAND)] + [z for z in range(-3, 4, 2)] + [hz - BAND]
    gap = 0.025
    for i in range(len(xs) - 1):
        for j in range(len(zs) - 1):
            w, d = xs[i + 1] - xs[i] - gap, zs[j + 1] - zs[j] - gap
            m.box(((xs[i] + xs[i + 1]) / 2, -deck / 2, (zs[j] + zs[j + 1]) / 2), (w, deck, d), "DeckPanel", 0.008, 1)
    # The edge band: yellow and black hazard stripes (white and black until the lip went to hazard colours, 2026-11-12:
    # "맵 가장자리 부분도 바꾸는거 어때"). Four strips cut from the one field, the north and south ones running into
    # the corners, so nothing lies on top of anything else there (2026-11-14 review: "꼭지부분에서 띠가 겹치는 부분 ...
    # 안겹치게"; each corner was a dark square with a yellow one laid on it).
    field = lambda p: p[0] - p[1]
    inner_z = hz - BAND
    strips = [[(-hx, s * inner_z), (hx, s * inner_z), (hx, s * hz), (-hx, s * hz)] for s in (-1, 1)]
    strips += [[(s * (hx - BAND), -inner_z), (s * hx, -inner_z), (s * hx, inner_z), (s * (hx - BAND), inner_z)] for s in (-1, 1)]
    for strip in strips:
        for k, lo, hi in stripes(min(map(field, strip)), max(map(field, strip))):
            poly = clip(strip, lo, hi, field)
            if poly:
                m.slab(poly, 0.0, deck, "HazardYellow" if k % 2 == 0 else "StripeDark")
    # Where the crane's load will come down (MAP doc 2.2): outline only.
    px, pz, line = 1.45, 1.25, 0.08
    for s in (-1, 1):
        m.box((0, 0.001, s * pz / 2), (px + line, 0.004, line), "PaintLine")
        m.box((s * px / 2, 0.001, 0), (line, 0.004, pz - line), "PaintLine")
    for x, z in SPAWNS:
        m.cylinder((x, 0.001, z), 0.28, 0.004, "PaintLine", sides=28)
    # The lip hands hold: a steel channel round the top of the slab's sides, bolted on and painted in yellow and black
    # hazard stripes (2026-11-12 review: "노란색에 검은색 줄로 위험표시 ... 저 형광색이 아니라"; it was plain teal).
    # Its stripes are the floor band's, carried over the edge (2026-11-14 review: "위에 있는 띠랑 외벽에 붙어있는 띠랑
    # 위치를 같게"; they were 0.2 m stripes of their own): a point d below the edge takes the colour the field has d
    # beyond the edge, so each stripe meets its own at the edge and keeps its slant down the face.
    lip, proud = 0.16, 0.025
    for s in (-1, 1):
        for along, half_long, half_short in ((0, hx + proud, hz), (1, hz, hx)):
            # Along x on the wall z = s * hz: x = c + s * (hz + d). Along z on the wall x = s * hx: z = s * (hx + d) - c.
            ends = (-half_long - s * half_short - lip, half_long - s * half_short + lip) if along == 0 else (s * half_short - half_long - lip, s * half_short + half_long + lip)
            for k, lo, hi in stripes(*ends):
                a0, a1 = (lo + s * half_short, hi + s * half_short) if along == 0 else (s * half_short - hi, s * half_short - lo)
                poly = clip([(a0 + s * lip, -lip), (a1 + s * lip, -lip), (a1, 0.0), (a0, 0.0)], -half_long, half_long, 0)
                if poly:
                    face = [(a, y, s * half_short) if along == 0 else (s * half_short, y, a) for a, y in poly]
                    m.prism(face, (0, 0, s * proud) if along == 0 else (s * proud, 0, 0), "HazardYellow" if k % 2 == 0 else "StripeDark")
    for s in (-1, 1):
        for i in range(-6, 7):
            m.cylinder((i + 0.5 if i < 6 else 6.5, -lip / 2, s * (hz + proud + 0.006)), 0.028, 0.014, "Bolt", axis="z", sides=8)
        for i in range(-4, 5):
            m.cylinder((s * (hx + proud + 0.006), -lip / 2, i + 0.5 if i < 4 else 4.5), 0.028, 0.014, "Bolt", axis="x", sides=8)
    # Side panels under the lip, 2 m wide with a joint between.
    top, bottom = -lip - 0.02, -SLAB + 0.02
    for s in (-1, 1):
        for i in range(7):
            m.box((-6 + 2 * i, (top + bottom) / 2, s * (hz + 0.006)), (1.96, top - bottom, 0.012), "Concrete", 0.006, 1)
        for i in range(5):
            m.box((s * (hx + 0.006), (top + bottom) / 2, -4 + 2 * i), (0.012, top - bottom, 1.96), "Concrete", 0.006, 1)
    return m.finish()


def crane():
    m = Module("P00_Crane")
    mz, half, jib = 9.5, 0.9, 17.0
    yellow, dark = "CraneYellow", "CraneDark"
    # Mast: four posts from the street, a ring every bay, a brace across each face above the haze.
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.box((sx * half, (jib - 0.6 + STREET) / 2, mz + sz * half), (0.2, jib - 0.6 - STREET, 0.2), yellow)
    y, bay = jib - 0.9, 3.0
    while y > STREET:
        tall = y > -30
        for s in (-1, 1):
            m.beam((-half, y, mz + s * half), (half, y, mz + s * half), 0.12, yellow)
            m.beam((s * half, y, mz - half), (s * half, y, mz + half), 0.12, yellow)
        if tall and y - bay > STREET:
            flip = int(round((jib - y) / bay)) % 2 == 0
            for s in (-1, 1):
                a, b = (-half, half) if flip else (half, -half)
                m.beam((a, y, mz + s * half), (b, y - bay, mz + s * half), 0.09, yellow)
                m.beam((s * half, y, mz + a), (s * half, y - bay, mz + b), 0.09, yellow)
        y -= bay if tall else 2 * bay
    # Slewing ring, turntable and cab.
    m.cylinder((0, jib - 0.35, mz), 1.45, 0.5, dark, sides=28, bevel=0.04)
    m.box((0, jib + 0.15, mz), (2.6, 0.5, 2.6), yellow, 0.06)
    m.box((1.75, jib - 0.55, mz - 0.5), (1.3, 1.5, 1.7), yellow, 0.14, 3)
    m.box((1.75, jib - 0.35, mz - 1.36), (1.0, 0.8, 0.04), "Glass", 0.02, 1)
    m.box((2.41, jib - 0.35, mz - 0.6), (0.04, 0.8, 1.1), "Glass", 0.02, 1)
    # Cat head: an A-frame the tie rods hang from.
    top = (0, jib + 5.6, mz)
    for s in (-1, 1):
        m.beam((s * 0.7, jib + 0.4, mz), top, 0.2, yellow)
    m.box(top, (0.5, 0.4, 0.5), dark, 0.05)
    # Jib over the roof: two bottom chords, a top chord, struts between and ties across.
    root, tip, rise = mz - 1.3, -18.0, 1.1
    for s in (-1, 1):
        m.beam((s * 0.55, jib, root), (s * 0.55, jib, tip), 0.18, yellow, 0.02)
    m.beam((0, jib + rise, root), (0, jib + rise, tip + 2.2), 0.18, yellow, 0.02)
    m.beam((0, jib + rise, tip + 2.2), (0, jib, tip), 0.16, yellow)
    z, bay = root, 2.2
    while z - bay > tip + 2.2 - 1e-6:
        for s in (-1, 1):
            m.beam((s * 0.55, jib, z), (0, jib + rise, z - bay / 2), 0.09, yellow)
            m.beam((0, jib + rise, z - bay / 2), (s * 0.55, jib, z - bay), 0.09, yellow)
        m.beam((-0.55, jib, z), (0.55, jib, z), 0.08, yellow)
        z -= bay
    m.beam((-0.55, jib, z), (0.55, jib, z), 0.08, yellow)
    m.beam(top, (0, jib + rise, -4.0), 0.07, dark)
    m.beam(top, (0, jib + rise, -13.0), 0.07, dark)
    # Counter-jib and its weights.
    m.box((0, jib, mz + 4.8), (1.5, 0.26, 7.2), yellow, 0.05)
    for i in range(3):
        m.box((0, jib - 1.0, mz + 6.3 + i * 0.85), (1.3, 1.7, 0.75), "Counterweight", 0.07, 2)
    m.beam(top, (0, jib + 0.2, mz + 8.2), 0.07, dark)
    # Trolley, hoist, hook block, spreader and the load over the pad.
    m.box((0, jib - 0.24, 0), (1.3, 0.3, 1.0), dark, 0.05)
    for s in (-1, 1):
        m.box((s * 0.14, (jib - 0.4 + 8.25) / 2, 0), (0.05, jib - 0.4 - 8.25, 0.05), dark)
    m.box((0, 7.95, 0), (0.6, 0.7, 0.36), yellow, 0.07, 2)
    m.cylinder((0, 8.05, 0), 0.22, 0.4, dark, axis="z", sides=16)
    m.box((0, 7.42, 0), (3.0, 0.16, 0.16), dark, 0.03)
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.beam((sx * 1.35, 7.36, 0), (sx * 1.35, 6.92, sz * 0.42), 0.035, dark)
    for z in (-0.36, 0.0, 0.36):
        m.i_beam((0, 6.76, z), 3.3, 0.3, 0.3, "LoadSteel", end="BeamEnd")
    for x in (-1.0, 1.0):
        m.box((x, 6.555, 0), (0.12, 0.09, 1.2), "Timber", 0.012, 1)
        m.box((x * 1.25, 6.925, 0), (0.07, 0.014, 1.06), "Strap")
    return m.finish()


def beam_bundle():
    """3.0 x 0.5 x 0.9 m, standing on the floor at the origin, long side along x."""
    m = Module("P00_BeamBundle")
    for x in (-1.1, 0.0, 1.1):
        m.box((x, 0.05, 0), (0.12, 0.1, 0.9), "Timber", 0.012, 1)
    for z in (-0.3, 0.0, 0.3):
        m.i_beam((0, 0.2, z), 3.0, 0.2, 0.26, "LoadSteel", end="BeamEnd")
    for z in (-0.15, 0.15):
        m.i_beam((0, 0.4, z), 3.0, 0.2, 0.26, "LoadSteel", end="BeamEnd")
    for x in (-0.8, 0.8):
        m.box((x, 0.503, 0), (0.07, 0.012, 0.6), "Strap")
        for s in (-1, 1):
            m.box((x, 0.3, s * 0.44), (0.07, 0.42, 0.012), "Strap")
    return m.finish()


def bag_pallet():
    """1.2 x 0.75 x 1.0 m, standing on the floor at the origin: a pallet and three layers of bags."""
    m = Module("P00_BagPallet")
    for z in (-0.44, 0.0, 0.44):
        m.box((0, 0.045, z), (1.2, 0.09, 0.1), "Timber", 0.01, 1)
    for i in range(5):
        m.box((-0.52 + i * 0.26, 0.115, 0), (0.14, 0.05, 1.0), "Timber", 0.01, 1)
    for layer in range(3):
        y = 0.14 + 0.1 + layer * 0.2
        for sx in (-1, 1):
            for sz in (-1, 1):
                # Laid a little askew, layer by layer.
                yaw = (3.0 if (layer + (sx > 0) + (sz > 0)) % 2 == 0 else -3.0)
                m.box((sx * 0.295, y, sz * 0.245), (0.57, 0.2, 0.47), "BagPaper", 0.075, 3, yaw)
                m.box((sx * 0.295, y, sz * 0.245), (0.16, 0.204, 0.474), "BagBand", 0.075, 3, yaw)
    return m.finish()


def main():
    argv = sys.argv[sys.argv.index("--") + 1:]
    blend, fbx_dir = Path(argv[0]), Path(argv[1])
    bpy.ops.wm.read_factory_settings(use_empty=True)
    built = [roof(), crane(), beam_bundle(), bag_pallet()]
    index = []
    blend.parent.mkdir(parents=True, exist_ok=True)
    fbx_dir.mkdir(parents=True, exist_ok=True)
    for obj in built:
        bpy.ops.object.select_all(action="DESELECT")
        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj
        bpy.ops.export_scene.fbx(filepath=str(fbx_dir / (obj.name + ".fbx")), use_selection=True, object_types={"MESH"},
                                 apply_scale_options="FBX_SCALE_UNITS", bake_space_transform=True, axis_forward="-Z", axis_up="Y",
                                 mesh_smooth_type="OFF", use_mesh_modifiers=True, add_leaf_bones=False, bake_anim=False)
        mesh = obj.data
        used = sorted({p.material_index for p in mesh.polygons})
        index.append({"name": obj.name, "slots": [mesh.materials[i].name for i in used]})
        lo = [min(v.co[i] for v in mesh.vertices) for i in range(3)]
        hi = [max(v.co[i] for v in mesh.vertices) for i in range(3)]
        print(f"KIT {obj.name}: {len(mesh.polygons)} faces, {len(mesh.materials)} materials, game bounds x {-hi[0]:.2f}..{-lo[0]:.2f} y {lo[2]:.2f}..{hi[2]:.2f} z {-hi[1]:.2f}..{-lo[1]:.2f}")
    (fbx_dir / "P00Kit.json").write_text(json.dumps({"models": index}, indent=1) + "\n")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))


main()
