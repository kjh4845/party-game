"""Build the first map's kit (MAP_P00_CONSTRUCTION_DROP, 2026-11-12): the roof, the tower crane and the two
kinds of obstacle, as chunky toy-set shapes (bevelled blocks, flat colours).

Blender -b -P build_p00_kit.py -- <kit.blend> <fbx-dir>

Everything is laid out in the game's coordinates (metres; x east, y up, z north; the roof's top is y = 0 and its
middle the origin) and turned into Blender's on the way in (U). One mesh per module, one material slot per colour;
the game gives the slots their materials by name (ConstructionDropGreybox), so the colours here are only for
looking at the .blend. Nothing here is collision: the game keeps its own boxes.

Besides the FBX files it writes P00Kit.json: for each module the material names in slot order, which is the
order of the mesh's parts in the game (the importer's own material names are not relied on), and the roads of
P00_Street, which the game keeps the town's blocks off.

Modules: P00_Roof (deck panels, hazard-striped edge band and grab lip in one stripe field, side panels, pad outline,
spawn marks),
P00_Crane (mast from the street, cab, jib over the roof, counter-jib, trolley, hook and load),
P00_BeamBundle (3.0 x 0.5 x 0.9 m) and P00_BagPallet (1.2 x 0.75 x 1.0 m).

The neighbours (2026-11-14, background only): P00_FrameEast (a concrete frame going up, with its own crane, hoist and
rubble chute), P00_RoofSouth (a finished block 9 m lower, its roof looked down on), P00_SignWest (a block with a
billboard on its roof), P00_TowerSouthWest (the tallest thing in view), each built where it stands, and the town's
blocks P00_Block16, P00_Block22 and P00_Block28 (16, 22 and 28 m square, the roof at the origin and 106 m of floors
below it: the game stands each with its roof at the height it wants and the street hides the rest). A finished
building's walls are the slot "Wall", which the game tints building by building. P00_Street is the roads 60 m down.
P00_Tower is the roof's own tower under the slab, drawn exactly on the game's collision box.

What moves (2026-11-14, ConstructionDropMotion): P00_FrameCraneTop (the frame's crane above its mast, pivot at the
origin), P00_HoistCage (the frame's hoist cage), P00_Car and P00_Van (nose to +z, the slot "Paint" tinted car by car).
P00Kit.json's "anchors" say where the first two stand.
"""
import json
import math
import sys
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix, Vector

# The roof: the whole of the lot between the four roads round it, less a walk (2026-11-15, the user after playing on
# 14 x 10 m: "구역 전체로 넓혀봐. 실제로 보니까 너무 좁아"). The game's Roof.
ROOF_X, ROOF_Z, SLAB = 23.0, 31.0, 1.5
BAND = 0.9
# The tower under the slab is set in this far from the slab's edge (the game's CoreInset): its faces are the faces of
# the box bodies slide down.
CORE_INSET = 0.5
# Hazard stripes, measured along an edge. One field for the whole roof (see stripes): 0.5 m puts a stripe's middle on
# every corner of the 14 x 10 m roof, so the two lips meeting at a corner show the same colour.
STRIPE = 0.5
STREET = -60.0
# Roads on the street: which axis each runs along, where it lies on the other, from and to along its own, how wide
# the carriageway is and how wide a walk each side keeps buildings off it. The game reads them from P00Kit.json.
# They lie round the roof: a walk off its east, west and south edges, and off the north edge a strip 6 m wide where
# the tower crane stands. The west one ends at the south one (the south block is in its way).
ROADS = (("z", ROOF_X / 2 + 7.0, -250.0, 250.0, 9.0, 2.5), ("z", -ROOF_X / 2 - 7.0, -ROOF_Z / 2 - 5.9, 250.0, 9.0, 2.5),
         ("x", -ROOF_Z / 2 - 5.9, -250.0, 250.0, 7.0, 2.4), ("x", ROOF_Z / 2 + 10.5, -250.0, 250.0, 9.0, 2.5))
# The tower crane's mast, north of the roof.
CRANE_Z = ROOF_Z / 2 + 1.6
SPAWNS = ((-4.5, -6.0), (4.5, 6.0), (-4.5, 6.0), (4.5, -6.0))

COLOURS = {
    "Concrete": (0.52, 0.53, 0.54), "ConcreteDark": (0.30, 0.31, 0.33), "DeckPanel": (0.50, 0.51, 0.53),
    "StripeDark": (0.17, 0.18, 0.20), "PaintLine": (0.28, 0.30, 0.33),
    "HazardYellow": (0.95, 0.74, 0.10), "Bolt": (0.24, 0.26, 0.29), "CraneYellow": (0.93, 0.72, 0.10),
    "CraneDark": (0.20, 0.22, 0.25), "Glass": (0.22, 0.34, 0.46), "Counterweight": (0.42, 0.43, 0.45),
    "LoadSteel": (0.38, 0.44, 0.52), "BeamEnd": (0.70, 0.72, 0.74), "Timber": (0.62, 0.50, 0.36),
    "BagPaper": (0.70, 0.66, 0.58), "BagBand": (0.26, 0.36, 0.46), "Strap": (0.16, 0.17, 0.19),
    "Wall": (0.54, 0.57, 0.63), "WindowGlass": (0.24, 0.31, 0.42), "RoofCap": (0.36, 0.38, 0.41),
    "RoofUnit": (0.50, 0.53, 0.56), "Vent": (0.24, 0.26, 0.29), "Tank": (0.42, 0.50, 0.58), "Beacon": (0.80, 0.14, 0.12),
    "SignPanel": (0.24, 0.30, 0.38), "SignRim": (0.62, 0.66, 0.70), "SignMark": (0.74, 0.78, 0.82),
    "PadPaint": (0.66, 0.68, 0.70),
    "TowerWall": (0.33, 0.36, 0.40), "TowerGlass": (0.16, 0.21, 0.29),
    "Paint": (0.22, 0.38, 0.60), "CarGlass": (0.14, 0.18, 0.24), "Tyre": (0.10, 0.10, 0.11), "HeadLamp": (0.92, 0.88, 0.70),
    "TailLamp": (0.62, 0.12, 0.10), "VanBox": (0.74, 0.75, 0.74),
    "Asphalt": (0.19, 0.20, 0.23), "Kerb": (0.60, 0.62, 0.64), "RoadLine": (0.85, 0.70, 0.22), "Crossing": (0.78, 0.79, 0.80),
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

    def ring(self, centre, outer, thick, height, mat, corner=0.25, chamfer=0.1, plane="xz"):
        """A rectangular frame in one piece: outer (a, b) across, thick wide, height deep, its corners rounded and the
        two edges of its upper side chamfered. Plane xz lies flat (a along x, b along z, upper side up); plane zy stands
        (a along z, b up, upper side toward +x). Four boxes butted together showed their ends at every corner."""
        cx, cy, cz = centre
        place = (lambda a, b, c: (cx + a, cy + c, cz + b)) if plane == "xz" else (lambda a, b, c: (cx + c, cy + b, cz + a))
        lo, hi = -height / 2, height / 2
        bm, rows = bmesh.new(), []
        for inset, level in ((0.0, lo), (0.0, hi - chamfer), (chamfer, hi), (thick - chamfer, hi), (thick, hi - chamfer), (thick, lo)):
            outline = rounded(outer[0] - 2 * inset, outer[1] - 2 * inset, max(corner - inset, 0.02))
            rows.append([bm.verts.new(U(place(a, b, level))) for a, b in outline])
        n = len(rows[0])
        for r in range(len(rows)):
            near, far = rows[r], rows[(r + 1) % len(rows)]
            for i in range(n):
                bm.faces.new((near[i], near[(i + 1) % n], far[(i + 1) % n], far[i]))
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


def rounded(w, d, r, steps=3):
    """The outline of a w x d rectangle about the origin with its corners rounded to r, steps to a corner."""
    points = []
    for sx, sz, turn in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)):
        for i in range(steps + 1):
            a = math.radians(turn + 90 * i / steps)
            points.append((sx * (w / 2 - r) + r * math.cos(a), sz * (d / 2 - r) + r * math.sin(a)))
    return points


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


def side_panels(length):
    """The slab's side along an edge this long, in equal panels about 2 m wide: how wide each is, and where each one's
    middle is. The tower's posts stand under the joints between them."""
    n = max(1, round(length / 2.0))
    return length / n, [-length / 2 + (i + 0.5) * length / n for i in range(n)]


def roof():
    m = Module("P00_Roof")
    hx, hz, deck = ROOF_X / 2, ROOF_Z / 2, 0.03
    # The slab itself, seen in the joints between the panels.
    m.box((0, -(SLAB + deck) / 2, 0), (ROOF_X, SLAB - deck, ROOF_Z), "ConcreteDark")
    # Deck panels on a 2 m grid inside the edge band, joints on the odd metres.
    odd = lambda half: [v for v in range(-int(half), int(half) + 1) if v % 2 and abs(v) < half - BAND - 0.6]
    xs = [-(hx - BAND)] + odd(hx) + [hx - BAND]
    zs = [-(hz - BAND)] + odd(hz) + [hz - BAND]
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
    # A bolt every metre.
    for s in (-1, 1):
        for i in range(int(2 * hx)):
            m.cylinder((-hx + 0.5 + i, -lip / 2, s * (hz + proud + 0.006)), 0.028, 0.014, "Bolt", axis="z", sides=8)
        for i in range(int(2 * hz)):
            m.cylinder((s * (hx + proud + 0.006), -lip / 2, -hz + 0.5 + i), 0.028, 0.014, "Bolt", axis="x", sides=8)
    # Side panels under the lip, about 2 m wide with a joint between.
    top, bottom = -lip - 0.02, -SLAB + 0.02
    wide, middles = side_panels(ROOF_X)
    for s in (-1, 1):
        for a in middles:
            m.box((a, (top + bottom) / 2, s * (hz + 0.006)), (wide - 0.04, top - bottom, 0.012), "Concrete", 0.006, 1)
    wide, middles = side_panels(ROOF_Z)
    for s in (-1, 1):
        for a in middles:
            m.box((s * (hx + 0.006), (top + bottom) / 2, a), (0.012, top - bottom, wide - 0.04), "Concrete", 0.006, 1)
    return m.finish()


def crane():
    m = Module("P00_Crane")
    mz, half, jib = CRANE_Z, 0.9, 17.0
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
    root, tip, rise = mz - 1.3, mz - 27.5, 1.1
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
    m.beam(top, (0, jib + rise, mz - 13.5), 0.07, dark)
    m.beam(top, (0, jib + rise, mz - 22.5), 0.07, dark)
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


def add(a, b):
    return (a[0] + b[0], a[1] + b[1], a[2] + b[2])


def mul(a, k):
    return (a[0] * k, a[1] * k, a[2] * k)


STOREY = 3.2


def building(m, cx, cz, w, d, top, bays, pier, band, base=STREET, parapet=1.0, wall="Wall"):
    """A finished block from base up to top: a body of glass, a band of wall at every floor and piers of wall up its
    faces, which leave the windows between them; a pier at each corner, a parapet round a flat roof (its surface 5 cm
    over top).
    bays is how many windows wide the x faces and the z faces are."""
    height = top - base
    mid = base + height / 2
    m.box((cx, mid, cz), (w, height, d), "WindowGlass")
    y = top
    while y > base:
        lo = max(y - band, base)
        m.box((cx, (y + lo) / 2, cz), (w + 0.3, y - lo, d + 0.3), wall)
        y -= STOREY
    rise = height - 0.3
    for half, span, n, along in ((d / 2, w, bays[0], 0), (w / 2, d, bays[1], 1)):
        for i in range(1, n):
            a = -span / 2 + i * span / n
            for s in (-1, 1):
                if along == 0:
                    m.box((cx + a, base + rise / 2, cz + s * half), (pier, rise, 0.7), wall)
                else:
                    m.box((cx + s * half, base + rise / 2, cz + a), (0.7, rise, pier), wall)
    # A corner is a pier as proud as the others (it stood out past the parapet as a hooked ledge), the parapet one
    # ring with rounded corners that covers every pier's top (2026-11-14 review: "건물 모서리 마감 ... 튀어나와 있거나
    # 안맞거나").
    out, corner = 0.35, pier + 0.35
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.box((cx + sx * (w / 2 + out - corner / 2), base + rise / 2, cz + sz * (d / 2 + out - corner / 2)), (corner, rise, corner), wall, 0.12, 1)
    m.box((cx, top - 0.05, cz), (w + 0.2, 0.2, d + 0.2), "RoofCap")
    tall = parapet + 0.5
    m.ring((cx, top - 0.5 + tall / 2, cz), (w + 1.1, d + 1.1), 0.5, tall, wall)
    return top + 0.05


def roof_unit(m, x, y, z, sx=2.2, sz=1.8, h=1.4):
    """An air handler: a rounded box with a fan in its top."""
    m.box((x, y + h / 2, z), (sx, h, sz), "RoofUnit", 0.14, 2)
    m.cylinder((x, y + h + 0.03, z), min(sx, sz) * 0.36, 0.08, "Vent", sides=14)


def stair_head(m, x, y, z, sx, sz, h=3.0, door=(1, 0), wall="Wall"):
    """Where the stairs come out on a roof; door says which side it opens on (x, z)."""
    m.box((x, y + h / 2, z), (sx, h, sz), wall, 0.16, 2)
    m.box((x, y + h + 0.12, z), (sx + 0.5, 0.24, sz + 0.5), "RoofCap", 0.08, 1)
    if door[0]:
        m.box((x + door[0] * (sx / 2 + 0.02), y + 1.05, z), (0.08, 2.1, 1.1), "Vent")
    else:
        m.box((x, y + 1.05, z + door[1] * (sz / 2 + 0.02)), (1.1, 2.1, 0.08), "Vent")


def water_tank(m, x, y, z, radius=2.0, tall=2.6, legs=1.7):
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.box((x + sx * radius * 0.62, y + legs / 2, z + sz * radius * 0.62), (0.24, legs, 0.24), "Vent")
    m.box((x, y + legs, z), (radius * 1.7, 0.18, radius * 1.7), "Vent")
    m.cylinder((x, y + legs + 0.09 + tall / 2, z), radius, tall, "Tank", sides=20, bevel=0.14)
    m.cylinder((x, y + legs + 0.09 + tall + 0.1, z), radius * 0.55, 0.2, "Tank", sides=20, bevel=0.06)


def mast_antenna(m, x, y, z, tall, beacon=True):
    m.box((x, y + tall / 2, z), (0.3, tall, 0.3), "Vent")
    for h in (0.45, 0.65, 0.82):
        m.box((x, y + tall * h, z), (1.6 * (1.0 - h) + 0.5, 0.12, 0.12), "Vent")
    if beacon:
        m.box((x, y + tall + 0.25, z), (0.5, 0.5, 0.5), "Beacon", 0.1, 1)


# What turns on a crane's mast has its origin this far above the mast's top.
CRANE_PIVOT = 0.7


def crane_mast(m, base, height):
    """A tower crane's mast standing on base, up to its slewing ring. crane_top turns on it, CRANE_PIVOT above."""
    x, y, z = base
    yellow, dark, half = "CraneYellow", "CraneDark", 0.55
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.box((x + sx * half, y + height / 2, z + sz * half), (0.18, height, 0.18), yellow)
    h, bay, flip = 0.0, 2.2, False
    while h < height - 0.1:
        for s in (-1, 1):
            m.beam((x - half, y + h, z + s * half), (x + half, y + h, z + s * half), 0.1, yellow)
            m.beam((x + s * half, y + h, z - half), (x + s * half, y + h, z + half), 0.1, yellow)
            if h + bay <= height + 1e-6:
                a, b = (-half, half) if flip else (half, -half)
                m.beam((x + a, y + h, z + s * half), (x + b, y + h + bay, z + s * half), 0.08, yellow)
                m.beam((x + s * half, y + h, z + a), (x + s * half, y + h + bay, z + b), 0.08, yellow)
        h, flip = h + bay, not flip
    m.cylinder((x, y + height + 0.25, z), 1.0, 0.5, dark, sides=20, bevel=0.04)


def crane_top(m, pivot, toward, reach=20.0, back=6.5):
    """What turns on a crane_mast, about pivot: machinery deck, cab, head and beacon, the jib reaching toward (x, z)
    with its trolley and hook, the counter-jib and its weight."""
    n = math.hypot(*toward)
    d, side = (toward[0] / n, 0.0, toward[1] / n), (-toward[1] / n, 0.0, toward[0] / n)
    yaw = math.degrees(math.atan2(d[2], d[0]))
    yellow, dark = "CraneYellow", "CraneDark"
    m.box(pivot, (2.4, 0.4, 1.7), yellow, 0.06, 1, yaw)
    cab = add(pivot, add(mul(d, 1.1), add(mul(side, 1.25), (0, -0.85, 0))))
    m.box(cab, (1.4, 1.5, 1.2), yellow, 0.14, 2, yaw)
    m.box(add(cab, add(mul(d, 0.71), (0, 0.15, 0))), (0.04, 0.75, 0.95), "Glass", 0.0, 1, yaw)
    head = add(pivot, (0, 4.4, 0))
    for s in (-1, 1):
        m.beam(add(pivot, mul(side, s * 0.6)), head, 0.18, yellow)
    m.box(head, (0.45, 0.3, 0.45), dark, 0.04, 1)
    m.box(add(head, (0, 0.5, 0)), (0.6, 0.6, 0.6), "Beacon", 0.1, 1)
    rise, crown = 1.0, reach - 2.0
    root, tip = add(pivot, mul(d, 1.0)), add(pivot, mul(d, reach))
    for s in (-1, 1):
        m.beam(add(root, mul(side, s * 0.5)), add(tip, mul(side, s * 0.5)), 0.16, yellow)
    crown_end = add(add(pivot, mul(d, crown)), (0, rise, 0))
    m.beam(add(root, (0, rise, 0)), crown_end, 0.16, yellow)
    m.beam(crown_end, tip, 0.14, yellow)
    t, bay = 1.0, 2.0
    while t + bay <= crown + 1e-6:
        p0, p1 = add(pivot, mul(d, t)), add(pivot, mul(d, t + bay))
        peak = add(add(pivot, mul(d, t + bay / 2)), (0, rise, 0))
        for s in (-1, 1):
            m.beam(add(p0, mul(side, s * 0.5)), peak, 0.08, yellow)
            m.beam(peak, add(p1, mul(side, s * 0.5)), 0.08, yellow)
        m.beam(add(p0, mul(side, -0.5)), add(p0, mul(side, 0.5)), 0.08, yellow)
        t += bay
    m.beam(head, add(add(pivot, mul(d, reach * 0.55)), (0, rise, 0)), 0.07, dark)
    end = add(pivot, mul(d, -back))
    for s in (-1, 1):
        m.beam(add(pivot, mul(side, s * 0.5)), add(end, mul(side, s * 0.5)), 0.18, yellow)
    m.box(add(add(pivot, mul(d, -back + 1.0)), (0, -0.75, 0)), (1.5, 1.4, 1.2), "Counterweight", 0.08, 2, yaw)
    m.beam(head, end, 0.07, dark)
    trolley = add(pivot, mul(d, reach * 0.62))
    m.box(add(trolley, (0, -0.2, 0)), (0.9, 0.25, 0.9), dark, 0.04, 1, yaw)
    m.box(add(trolley, (0, -3.3, 0)), (0.06, 6.0, 0.06), dark)
    m.box(add(trolley, (0, -6.5, 0)), (0.45, 0.55, 0.35), yellow, 0.07, 1, yaw)


# The finished blocks that stand as built: middle (x, z), width, top. South and west stand clear of the roads' walks.
SOUTH = (-4.0, -42.5, 28.0, -9.0)
WEST = (-42.0, 3.0, 30.0, 6.0)
SOUTH_WEST = (-74.0, -62.0, 20.0, 72.0)
# The frame to the east: middle (x, z), width, top, storey; where its crane stands, how tall the mast is and where
# the jib points at rest (x, z); where its hoist's rails run.
FRAME = (43.0, 2.0, 18.0, 21.6, 3.6)
FRAME_CRANE = ((FRAME[0] - 5.6, FRAME[3], FRAME[1] + 5.6), 10.5, (0.36, -0.93))
FRAME_HOIST = (FRAME[0] - 3.0, FRAME[1] - FRAME[2] / 2 - 0.9)


def anchors():
    """Where the game stands the kit's moving parts (P00Kit.json): the crane's top on its mast, turned to where its
    jib points at rest; the hoist's cage at the foot of its rails, with how far up it runs."""
    (x, y, z), mast, toward = FRAME_CRANE
    return [
        {"name": "FrameCrane", "x": x, "y": y + mast + CRANE_PIVOT, "z": z, "yaw": math.degrees(math.atan2(toward[0], toward[1])), "reach": 0.0},
        {"name": "FrameHoist", "x": FRAME_HOIST[0], "y": STREET + 0.3, "z": FRAME_HOIST[1] - 0.75, "yaw": 0.0, "reach": FRAME[3] + 0.1 - (STREET + 0.3)},
    ]


def frame_east():
    """East, 27 m off the edge and 22 m taller: a bare concrete frame going up, with what a site has on it. Its crane's
    top (P00_FrameCraneTop) and its hoist's cage (P00_HoistCage) are models of their own: they move."""
    m = Module("P00_FrameEast")
    cx, cz, w, top, storey = FRAME
    floors, y = [], top
    while y > STREET + 2:
        floors.append(y)
        m.box((cx, y - 0.2, cz), (w, 0.4, w), "Concrete", 0.07, 1)
        y -= storey
    height, grid = top - STREET, (-8.4, -2.8, 2.8, 8.4)
    for i in grid:
        for j in grid:
            if abs(i) > 3 or abs(j) > 3:
                m.box((cx + i, STREET + height / 2, cz + j), (0.7, height, 0.7), "Concrete")
    # The lift and stair core runs a floor ahead of the slabs.
    m.box((cx, STREET + (height + 3.0) / 2, cz), (5.2, height + 3.0, 5.2), "ConcreteDark", 0.1, 1)
    # Top deck: column starters, a table of formwork for the next slab, pallets.
    for i in grid:
        for j in grid:
            if abs(i) > 3 or abs(j) > 3:
                m.box((cx + i, top + 0.7, cz + j), (0.6, 1.4, 0.6), "Concrete")
                for a, b in ((-0.2, -0.2), (0.2, -0.2), (-0.2, 0.2), (0.2, 0.2)):
                    m.box((cx + i + a, top + 1.9, cz + j + b), (0.09, 1.2, 0.09), "Vent")
    m.box((cx + 4.2, top + 2.6, cz - 4.6), (8.0, 0.22, 6.4), "Timber", 0.04, 1)
    for a in (-3.4, 0.0, 3.4):
        for b in (-2.6, 2.6):
            m.box((cx + 4.2 + a, top + 1.25, cz - 4.6 + b), (0.14, 2.5, 0.14), "Vent")
    for a, b in ((-5.6, -5.4), (-6.2, 1.2)):
        m.box((cx + a, top + 0.07, cz + b), (1.3, 0.14, 1.1), "Timber")
        m.box((cx + a, top + 0.5, cz + b), (1.15, 0.72, 0.95), "BagPaper", 0.12, 2)
    # Guard rails round the five floors still open, on posts at the corners and between (the rails hung in the
    # air and crossed at the corners with nothing there).
    edge = w / 2 - 0.12
    for y in floors[:5]:
        for s in (-1, 1):
            for h in (0.55, 1.1):
                m.box((cx, y + h, cz + s * edge), (2 * edge, 0.09, 0.09), "HazardYellow")
                m.box((cx + s * edge, y + h, cz), (0.09, 0.09, 2 * edge), "HazardYellow")
            for a in (-edge, grid[1], grid[2], edge):
                m.box((cx + a, y + 0.6, cz + s * edge), (0.12, 1.2, 0.12), "HazardYellow")
            for a in grid[1:3]:
                m.box((cx + s * edge, y + 0.6, cz + a), (0.12, 1.2, 0.12), "HazardYellow")
    # Rubble chute down the face toward the roof: a string of buckets.
    chute_x, chute_z, y = cx - w / 2 - 0.75, cz - 5.6, top - storey + 0.6
    while y > STREET + 6:
        m.cylinder((chute_x, y, chute_z), 0.5, 1.15, "CraneYellow", sides=12, bevel=0.05)
        m.cylinder((chute_x, y - 0.68, chute_z), 0.4, 0.3, "CraneDark", sides=12)
        y -= 1.5
    # Its mouth: a hopper over the first bucket, on a bracket off the slab (it was a loose plate).
    m.box((chute_x, top - storey + 1.55, chute_z), (1.35, 0.7, 1.35), "CraneYellow", 0.1, 1)
    m.box((chute_x + 0.5, top - storey + 0.06, chute_z), (1.0, 0.12, 1.0), "CraneDark")
    # Builder's hoist up the south face: two rails and rungs (the cage is P00_HoistCage).
    hoist_x, hoist_z, y = FRAME_HOIST[0], FRAME_HOIST[1], STREET
    for s in (-1, 1):
        m.box((hoist_x + s * 0.8, STREET + (height + 2.5) / 2, hoist_z), (0.16, height + 2.5, 0.16), "Vent")
    while y < top + 2.4:
        m.box((hoist_x, y, hoist_z), (1.6, 0.1, 0.1), "Vent")
        y += 1.8
    crane_mast(m, FRAME_CRANE[0], FRAME_CRANE[1])
    return m.finish()


def frame_crane_top():
    """The frame's crane above its mast, the pivot at the origin and the jib along +z: the game turns it."""
    m = Module("P00_FrameCraneTop")
    crane_top(m, (0.0, 0.0, 0.0), (0.0, 1.0))
    return m.finish()


def hoist_cage():
    """The frame's hoist cage, its floor at the origin and its window to -z (outward): the game runs it up and down."""
    m = Module("P00_HoistCage")
    m.box((0, 1.25, 0), (1.9, 2.5, 1.4), "CraneYellow", 0.1, 2)
    m.box((0, 1.4, -0.72), (1.3, 1.1, 0.05), "Glass")
    return m.finish()


def car():
    """A car, its wheels on the origin's level and its nose to +z: a painted body, a glass cabin, a painted roof. The
    cabin is one rounded block of glass, so no window stands out of a rounded corner."""
    m = Module("P00_Car")
    m.box((0, 0.66, 0), (1.8, 0.72, 4.3), "Paint", 0.2, 2)
    m.box((0, 1.24, -0.3), (1.6, 0.56, 2.3), "CarGlass", 0.2, 2)
    m.box((0, 1.5, -0.3), (1.44, 0.1, 1.9), "Paint", 0.04, 1)
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.cylinder((sx * 0.8, 0.36, sz * 1.35), 0.36, 0.3, "Tyre", axis="x", sides=12)
        m.box((sx * 0.58, 0.74, 2.14), (0.4, 0.18, 0.06), "HeadLamp")
        m.box((sx * 0.58, 0.74, -2.14), (0.4, 0.18, 0.06), "TailLamp")
    return m.finish()


def van():
    """A box van, its wheels on the origin's level and its nose to +z: a painted cab with a glass band, a pale box."""
    m = Module("P00_Van")
    m.box((0, 1.2, 1.9), (2.0, 1.7, 1.8), "Paint", 0.22, 2)
    m.box((0, 1.62, 2.1), (1.84, 0.62, 1.44), "CarGlass", 0.12, 1)
    m.box((0, 1.55, -0.9), (2.1, 2.5, 3.7), "VanBox", 0.12, 1)
    for sx in (-1, 1):
        for sz in (1.75, -1.7):
            m.cylinder((sx * 0.9, 0.42, sz), 0.42, 0.32, "Tyre", axis="x", sides=12)
        m.box((sx * 0.66, 0.7, 2.8), (0.4, 0.2, 0.06), "HeadLamp")
        m.box((sx * 0.72, 0.7, -2.75), (0.4, 0.2, 0.06), "TailLamp")
    return m.finish()


def roof_south():
    """South, 13 m off the edge and 9 m lower: a finished roof to look down on."""
    m = Module("P00_RoofSouth")
    cx, cz, w, top = SOUTH
    y = building(m, cx, cz, w, w, top, (7, 7), 1.0, 1.3)
    water_tank(m, cx - 8.0, y, cz + 7.5)
    stair_head(m, cx + 8.5, y, cz - 7.5, 5.0, 4.0, door=(-1, 0))
    for i in range(3):
        roof_unit(m, cx + 3.0 + i * 3.3, y, cz + 9.0)
    # Pipes from the units to a riser by the stair head.
    m.box((cx + 6.965, y + 0.25, cz + 6.9), (8.13, 0.26, 0.26), "Vent")
    m.box((cx + 10.9, y + 0.25, cz + 0.665), (0.26, 0.26, 12.73), "Vent")
    for i in range(3):
        m.box((cx + 3.0 + i * 3.3, y + 0.25, cz + 7.5), (0.26, 0.26, 1.2), "Vent")
    m.box((cx + 10.9, y + 0.9, cz - 5.6), (0.5, 1.8, 0.5), "RoofUnit", 0.08, 1)
    # A landing pad: a dark disc, a pale ring and an H.
    px, pz = cx - 3.0, cz - 5.0
    m.cylinder((px, y + 0.01, pz), 5.2, 0.02, "PadPaint", sides=40)
    m.cylinder((px, y + 0.02, pz), 4.7, 0.04, "Vent", sides=40)
    for s in (-1, 1):
        m.box((px + s * 1.1, y + 0.05, pz), (0.55, 0.02, 3.4), "PadPaint")
    m.box((px, y + 0.05, pz), (2.2, 0.02, 0.55), "PadPaint")
    # Skylights along the west side.
    for i in range(3):
        m.box((cx - 10.0, y + 0.3, cz - 9.0 + i * 4.2), (2.6, 0.6, 3.0), "RoofUnit", 0.1, 1)
        m.box((cx - 10.0, y + 0.62, cz - 9.0 + i * 4.2), (2.1, 0.06, 2.5), "Glass")
    return m.finish()


def sign_west():
    """West, 15 m off the edge and 6 m taller: a block with a billboard on its roof, facing the roof."""
    m = Module("P00_SignWest")
    cx, cz, w, top = WEST
    y = building(m, cx, cz, w, w, top, (6, 6), 1.3, 1.5)
    sx, width, tall, clear = cx + 13.0, 18.0, 6.0, 3.0
    mid = y + clear + tall / 2
    for i in range(-2, 3):
        z = cz + i * 4.0
        m.box((sx - 0.55, y + (clear + tall) / 2, z), (0.45, clear + tall, 0.45), "Vent", 0.05, 1)
        m.beam((sx - 0.55, y + clear + tall * 0.72, z), (sx - 6.0, y + 0.2, z), 0.28, "Vent")
        m.box((sx - 6.0, y + 0.15, z), (0.9, 0.3, 0.9), "RoofUnit", 0.06, 1)
    for h in (clear + 0.9, clear + tall - 0.9):
        m.box((sx - 0.26, y + h, cz), (0.2, 0.32, width - 0.4), "Vent")
    m.box((sx, mid, cz), (0.3, tall, width), "SignPanel", 0.05, 1)
    m.ring((sx + 0.06, mid, cz), (width + 0.9, tall + 0.9), 0.5, 0.5, "SignRim", 0.3, 0.1, "zy")
    # No words: three bars rising and a line under them.
    for j, bar in enumerate((1.5, 2.5, 3.5)):
        m.box((sx + 0.17, y + clear + 1.6 + bar / 2, cz - 2.6 + j * 2.6), (0.08, bar, 1.7), "SignMark", 0.03, 1)
    m.box((sx + 0.17, y + clear + 1.05, cz), (0.08, 0.4, 9.6), "SignMark", 0.03, 1)
    # Walkway under the board and lamps over it.
    m.box((sx + 0.9, y + clear - 0.35, cz), (1.3, 0.12, width), "Vent")
    m.box((sx + 1.5, y + clear + 0.6, cz), (0.07, 0.07, width), "Vent")
    for i in range(-4, 5, 2):
        z = cz + i * 2.0
        m.box((sx + 1.5, y + clear + 0.15, z), (0.07, 0.95, 0.07), "Vent")
        m.beam((sx + 0.1, y + clear + tall + 0.3, z), (sx + 1.9, y + clear + tall + 0.9, z), 0.12, "Vent")
        m.box((sx + 1.95, y + clear + tall + 0.82, z), (0.45, 0.2, 1.1), "RoofUnit", 0.05, 1)
    stair_head(m, cx - 6.0, y, cz + 8.0, 5.0, 4.0, door=(1, 0))
    for i in range(4):
        roof_unit(m, cx - 9.0 + i * 3.3, y, cz - 9.0)
    water_tank(m, cx + 3.0, y, cz + 9.5, 1.8, 2.3)
    return m.finish()


def tower_south_west():
    """South-west: the tallest thing in view, stepping in twice to a mast."""
    m = Module("P00_TowerSouthWest")
    cx, cz = SOUTH_WEST[0], SOUTH_WEST[1]
    y = building(m, cx, cz, 20.0, 20.0, 54.4, (8, 8), 0.7, 0.8)
    y = building(m, cx, cz, 14.0, 14.0, 64.0, (6, 6), 0.7, 0.8, base=y - 0.05)
    y = building(m, cx, cz, 8.0, 8.0, 70.4, (3, 3), 0.7, 0.8, base=y - 0.05)
    m.box((cx, y + 0.6, cz), (2.4, 1.2, 2.4), "RoofUnit", 0.14, 2)
    mast_antenna(m, cx, y + 1.2, cz, 12.0)
    return m.finish()


def block(width, bays, pier, band, dress):
    """A block of the town: width square, the roof at the origin, 106 m of floors under it."""
    m = Module(f"P00_Block{width}")
    y = building(m, 0.0, 0.0, float(width), float(width), 0.0, (bays, bays), pier, band, base=-33 * STOREY - 0.4)
    dress(m, y)
    return m.finish()


def dress_16(m, y):
    stair_head(m, -3.5, y, 3.5, 4.0, 3.4, door=(1, 0))
    water_tank(m, 3.6, y, -3.2, 1.7, 2.3)
    roof_unit(m, 3.6, y, 4.2)


def dress_22(m, y):
    stair_head(m, 5.5, y, -5.5, 5.0, 4.0, door=(-1, 0))
    for i in range(3):
        roof_unit(m, -6.6 + i * 3.3, y, 6.5)
    mast_antenna(m, -6.5, y, -6.0, 7.0, beacon=False)
    m.box((-1.5, y + 0.3, -5.5), (3.0, 0.6, 3.4), "RoofUnit", 0.1, 1)
    m.box((-1.5, y + 0.62, -5.5), (2.5, 0.06, 2.9), "Glass")


def dress_28(m, y):
    stair_head(m, -8.5, y, 8.0, 5.0, 4.0, door=(0, -1))
    for i in range(4):
        roof_unit(m, 1.0 + i * 3.3, y, 9.5)
    water_tank(m, 8.5, y, -8.0, 2.1, 2.6)
    # A plant room across the middle.
    m.box((-1.0, y + 1.3, -1.5), (11.0, 2.6, 6.0), "RoofUnit", 0.2, 2)
    m.box((-1.0, y + 2.7, -1.5), (11.6, 0.24, 6.6), "RoofCap", 0.08, 1)
    for i in range(3):
        m.cylinder((-4.4 + i * 3.4, y + 3.15, -1.5), 0.9, 0.7, "Vent", sides=14, bevel=0.06)


def tower():
    """The roof's own tower, from under the slab to the street (2026-11-14: "우리 건물부터 교체하고 저번 건물처럼
    튀어나온다거나 하는 이슈 없게"). Its wall is one flat plane on each side, exactly the game's collision box
    (CORE_INSET in from the slab's edge all round): a band at every floor, a solid pier at each corner and posts between, all
    flush with one another, and the glass set back behind them. Nothing stands proud of the plane, so nothing looks
    like a ledge or a hold and a body sliding down it touches what it is seen to touch. The posts stand under the
    joints of the slab's side panels; the outermost joint each way is the inner edge of the corner pier.

    The uprights run the whole height through the bands rather than stopping at each: where they share the plane they
    are the same material facing the same way, and no seam is left for the glass to show through."""
    m = Module("P00_Tower")
    w, d = ROOF_X - 2 * CORE_INSET, ROOF_Z - 2 * CORE_INSET
    top, storey, band, deep, back, post = -SLAB, 3.6, 0.9, 0.3, 0.12, 0.3
    height, mid = top - STREET, (top + STREET) / 2
    m.box((0, mid, 0), (w - 2 * back, height, d - 2 * back), "TowerGlass")
    y = top
    while y > STREET + 1e-6:
        lo = max(y - band, STREET)
        m.box((0, (y + lo) / 2, 0), (w, y - lo, d), "TowerWall")
        y -= storey

    def joints(length, half):
        """Joints of the slab's side panels along an edge, as distances from the middle (0 if one is there), at least
        1 m short of the corner of a face this half-long."""
        wide, middles = side_panels(length)
        return sorted({round(abs(a + side * wide / 2), 4) for a in middles for side in (-1, 1) if abs(a + side * wide / 2) <= half - 1.0})

    jx, jz = joints(ROOF_X, w / 2), joints(ROOF_Z, d / 2)
    px, pz = w / 2 - jx[-1] + post / 2, d / 2 - jz[-1] + post / 2
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.box((sx * (w / 2 - px / 2), mid, sz * (d / 2 - pz / 2)), (px, height, pz), "TowerWall")
    for s in (-1, 1):
        for j in jx[:-1]:
            for side in ((-1, 1) if j else (1,)):
                m.box((side * j, mid, s * (d / 2 - deep / 2)), (post, height, deep), "TowerWall")
        for j in jz[:-1]:
            for side in ((-1, 1) if j else (1,)):
                m.box((s * (w / 2 - deep / 2), mid, side * j), (deep, height, post), "TowerWall")
    return m.finish()


def street():
    """The roads 60 m under the roof, roughly (2026-11-14: a winner's camera looks down there while the round ends):
    carriageways, a kerb line each side, a dashed middle line, striped crossings where two meet. Flat boxes on the
    street's level; the ground between them is the game's."""
    m = Module("P00_Street")

    def lay(along, a0, a1, b0, b1, height, mat):
        b0, b1 = min(b0, b1), max(b0, b1)
        if along == "x":
            m.box(((a0 + a1) / 2, STREET + height / 2, (b0 + b1) / 2), (a1 - a0, height, b1 - b0), mat)
        else:
            m.box(((b0 + b1) / 2, STREET + height / 2, (a0 + a1) / 2), (b1 - b0, height, a1 - a0), mat)

    for along, at, lo, hi, width, walk in ROADS:
        lay(along, lo, hi, at - width / 2, at + width / 2, 0.05, "Asphalt")
        meets = [r for r in ROADS if r[0] != along and lo <= r[1] <= hi and r[2] <= at <= r[3]]
        for s in (-1, 1):
            edge, start = at + s * width / 2, lo
            for g0, g1 in sorted((r[1] - r[4] / 2, r[1] + r[4] / 2) for r in meets if r[2] < edge < r[3]) + [(hi, hi)]:
                if g0 > start:
                    lay(along, start, g0, edge, edge + s * 0.35, 0.2, "Kerb")
                start = max(start, g1)
        clear = [(r[1] - r[4] / 2 - 4.2, r[1] + r[4] / 2 + 4.2) for r in meets]
        a = math.ceil(lo / 6.0) * 6.0
        while a + 3.0 <= hi:
            if not any(g0 < a + 3.0 and a < g1 for g0, g1 in clear):
                lay(along, a, a + 3.0, at - 0.11, at + 0.11, 0.12, "RoadLine")
            a += 6.0
        bars = int(width)
        for r in meets:
            for s in (-1, 1):
                c = r[1] + s * (r[4] / 2 + 2.2)
                if lo < c - 1.5 and c + 1.5 < hi:
                    for i in range(bars):
                        b = at - width / 2 + (i + 0.5) * width / bars
                        lay(along, c - 1.4, c + 1.4, b - 0.26, b + 0.26, 0.12, "Crossing")
    # The strip north of the tower, where its crane stands: a concrete pad inside a hoarding, site cabins, a few stacks.
    z0, z1, half = ROOF_Z / 2 + 0.4, ROOF_Z / 2 + 5.6, ROOF_X / 2 + 2.0
    m.box((0, STREET + 0.06, (z0 + z1) / 2), (2 * half, 0.12, z1 - z0), "Concrete")
    m.box((0, STREET + 1.1, z1 + 0.06), (2 * half + 0.24, 2.2, 0.12), "SignPanel")
    for sx in (-1, 1):
        m.box((sx * (half + 0.06), STREET + 1.1, (z0 + z1) / 2), (0.12, 2.2, z1 - z0), "SignPanel")
    m.box((-7.5, STREET + 1.42, z0 + 2.9), (6.0, 2.6, 2.5), "VanBox", 0.12, 1)
    m.box((-7.5, STREET + 4.06, z0 + 2.9), (6.0, 2.6, 2.5), "RoofUnit", 0.12, 1)
    m.box((7.2, STREET + 1.42, z0 + 3.1), (6.0, 2.6, 2.5), "RoofUnit", 0.12, 1)
    m.box((3.4, STREET + 0.52, z0 + 1.6), (3.0, 0.8, 1.0), "LoadSteel", 0.04, 1)
    m.box((-2.6, STREET + 0.62, z0 + 4.1), (1.3, 1.0, 1.1), "BagPaper", 0.1, 1)
    return m.finish()


def main():
    argv = sys.argv[sys.argv.index("--") + 1:]
    blend, fbx_dir = Path(argv[0]), Path(argv[1])
    bpy.ops.wm.read_factory_settings(use_empty=True)
    built = [roof(), crane(), beam_bundle(), bag_pallet(), frame_east(), roof_south(), sign_west(), tower_south_west(),
             block(16, 6, 0.6, 0.7, dress_16), block(22, 6, 1.0, 1.3, dress_22), block(28, 4, 1.5, 1.5, dress_28), street(), tower(), frame_crane_top(), hoist_cage(), car(), van()]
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
    roads = [{"alongX": along == "x", "at": at, "start": lo, "end": hi, "width": width, "half": width / 2 + walk} for along, at, lo, hi, width, walk in ROADS]
    (fbx_dir / "P00Kit.json").write_text(json.dumps({"models": index, "roads": roads, "anchors": anchors()}, indent=1) + "\n")
    bpy.ops.wm.save_as_mainfile(filepath=str(blend))


main()
