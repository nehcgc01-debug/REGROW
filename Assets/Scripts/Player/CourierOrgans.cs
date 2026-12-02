using System.Collections.Generic;
using UnityEngine;

namespace Regrow
{
    // All anatomy is expressed in the posed body's coordinates. An equipped bud stays
    // at its joint even while the regrowth animation changes its parent's scale.
    internal sealed class CourierOrgans
    {
        readonly Transform body;
        readonly Transform[] roots;
        readonly CourierRig rig;
        readonly Anatomy[] sides = new Anatomy[2];
        readonly float[] opening = new float[4], opacity = { 1, 1, 1, 1 };

        static readonly Color32 vineInk = new Color32(41, 62, 46, 255);
        static readonly Color32 vine = new Color32(121, 169, 66, 255);
        static readonly Color32 newLeaf = new Color32(214, 236, 128, 255);
        static readonly Color32 waterInk = new Color32(26, 76, 101, 255);
        static readonly Color32 water = new Color32(65, 168, 180, 255);
        static readonly Color32 waterLight = new Color32(170, 244, 227, 255);
        static readonly Color32 amberInk = new Color32(86, 48, 35, 255);
        static readonly Color32 amber = new Color32(185, 111, 48, 255);
        static readonly Color32 amberLight = new Color32(254, 205, 107, 255);
        static readonly Color32 silkInk = new Color32(73, 65, 111, 255);
        static readonly Color32 silk = new Color32(150, 129, 200, 244);
        static readonly Color32 silkLight = new Color32(230, 217, 250, 250);

        public CourierOrgans(Transform body, Transform[] roots, CourierRig rig, Material ink)
        {
            this.body = body;
            this.roots = roots;
            this.rig = rig;
            for (int i = 0; i < 2; i++)
                sides[i] = new Anatomy(i == 0, roots, ink);
        }

        public void SetOpacity(int trait, float alpha) { opacity[trait] = alpha; }

        public void Reset()
        {
            System.Array.Clear(opening, 0, opening.Length);
            foreach (var side in sides) side.planted = false;
        }

        public void Animate(PlayerController player, int facing, float dt, float spread)
        {
            for (int i = 0; i < opening.Length; i++)
            {
                float target = player.ActiveForm == (TraitType)i ? 1 : 0;
                opening[i] = roots[i].gameObject.activeSelf
                    ? Mathf.MoveTowards(opening[i], target, dt > 0 ? dt * 6 : 1) : 0;
            }
            float wallX = player.transform.position.x;
            bool gripping = player.IsClimbing && FindWall(player, facing, out wallX);
            for (int i = 0; i < sides.Length; i++)
            {
                bool left = i == 0;
                var side = sides[i];
                Vector2 palm = rig.BodyPoint(left ? .263f : .744f, .265f);
                Vector2 elbow = rig.BodyPoint(left ? .308f : .700f, .35f);
                Vector2 shoulder = rig.BodyPoint(left ? .375f : .63f, left ? .478f : .48f);
                Vector2 back = rig.BodyPoint(left ? .445f : .591f, left ? .484f : .490f);
                Vector2 ankle = rig.BodyPoint(left ? .371f : .588f, .094f);
                float outward = facing * (left ? -1 : 1);
                float cycle = rig.Cycle + i * Mathf.PI;
                if (roots[0].gameObject.activeSelf)
                    DrawVine(side, palm, elbow, cycle, facing, gripping, wallX);
                else side.planted = false;
                if (roots[1].gameObject.activeSelf)
                {
                    DrawGill(side.gill, rig.BodyPoint(left ? .32f : .78f, .60f), outward, cycle);
                    DrawWeb(side.web, ankle, rig.BodyPoint(left ? .41f : .64f, .025f), facing, cycle);
                }
                if (roots[2].gameObject.activeSelf)
                {
                    DrawArmor(side.shoulder, shoulder, elbow, .27f, .122f, outward);
                    DrawArmor(side.bracer, palm, elbow, .20f, .085f, outward);
                    DrawArmor(side.greave, ankle, rig.BodyPoint(left ? .382f : .586f, .142f), .20f, .075f, outward);
                }
                if (roots[3].gameObject.activeSelf)
                    DrawSail(side.sail, back, palm, rig.BodyPoint(left ? .44f : .57f, .32f),
                        outward, cycle, spread, left);
            }
        }

        static bool FindWall(PlayerController p, float facing, out float x)
        {
            Vector2 origin = p.transform.position;
            Vector2 direction = Vector2.right * facing;
            var hit = Physics2D.Raycast(origin, direction, 1.0f, 1 << 6);
            if (hit.collider) { x = hit.point.x; return true; }
            // A freestanding climbable vine may have a trigger without a solid trunk.
            var bark = Physics2D.OverlapBox(origin, new Vector2(1.15f, .9f), 0, 1 << 7);
            x = bark ? bark.bounds.center.x : origin.x;
            return bark;
        }

        void DrawVine(Anatomy side, Vector2 palm, Vector2 elbow, float cycle, int facing, bool climbing, float wallX)
        {
            var art = side.palm;
            art.Begin(palm, opacity[0]);
            float t = opening[0];
            Vector2 alongArm = (palm - elbow).normalized;
            Vector2 seam = palm - alongArm * .09f;
            // The short leaf wraps over the cuff. Both the tip and base follow the wrist.
            art.Leaf(seam, palm + alongArm * (.045f + .05f * t), .036f, .018f * facing,
                vineInk, vine, newLeaf);
            float beat = Mathf.Sin(cycle);
            bool hold = climbing && beat > -.12f;
            Vector2 palmWorld = body.TransformPoint(palm);
            if (hold && (!side.planted || Mathf.Abs(wallX - side.hold.x) > .22f))
                side.hold = new Vector2(wallX - facing * .024f, palmWorld.y + .40f);
            side.planted = hold;
            if (t > .001f)
            {
                Vector2 reach = palm + new Vector2(facing * .40f, .10f + .19f * beat);
                if (climbing)
                {
                    Vector2 next = new Vector2(wallX - facing * .04f,
                        palmWorld.y + .28f + .25f * Mathf.Cos(cycle));
                    reach = body.InverseTransformPoint(hold ? side.hold : next);
                    if (!hold) reach.x = Mathf.Lerp(reach.x, palm.x, -.27f * Mathf.Min(0, beat));
                }
                Vector2 end = Vector2.Lerp(palm, reach, t);
                Vector2 start = palm - alongArm * .024f;
                Vector2 c1 = start + alongArm * (.12f * t);
                Vector2 c2 = end - new Vector2(facing * .12f, hold ? -.045f : .08f) * t;
                art.Stem(start, c1, c2, end, .035f, .013f, vineInk, vine, newLeaf);
                // A little paired leaf and forked adhesive tip grow along the working strand.
                Vector2 joint = Surface.Curve(start, c1, c2, end, .62f);
                art.Leaf(joint, joint + new Vector2(-facing * .084f, .10f) * t,
                    .032f * t, .016f * facing, vineInk, vine, newLeaf);
                Vector2 hook = end + new Vector2(-facing * .041f, -.060f) * t;
                art.Stem(end, end + Vector2.up * .025f * t, hook + Vector2.up * .025f * t,
                    hook, .016f * t, .005f * t, vineInk, vine, newLeaf);
            }
            art.Finish();
        }

        void DrawGill(Surface art, Vector2 ear, float outward, float cycle)
        {
            art.Begin(ear, opacity[1]);
            float t = opening[1];
            Vector2 crest = new Vector2(outward * (.065f + .28f * t),
                .04f + t * (.15f + .045f * Mathf.Cos(cycle)));
            Vector2 trailing = new Vector2(outward * (.07f + .28f * t), -.04f - .12f * t);
            art.Fan(ear, ear + crest, ear + Vector2.Lerp(crest, trailing, .35f) * .97f,
                ear + Vector2.Lerp(crest, trailing, .62f) * 1.10f, ear + trailing * .88f,
                ear + new Vector2(outward * .052f, -.09f - .07f * t), waterInk, water, waterLight);
            art.Finish();
        }

        void DrawWeb(Surface art, Vector2 ankle, Vector2 toe, int facing, float cycle)
        {
            art.Begin(ankle, opacity[1]);
            float t = opening[1];
            Vector2 sole = (toe - ankle).normalized;
            Vector2 heel = ankle + sole * .065f;
            // The web really spans the heel and toe; the flexible rear edge trails each kick.
            Vector2 reach = new Vector2(-facing * (.26f + .035f * Mathf.Sin(cycle)), -.14f) + sole * .12f;
            Vector2 across = Vector2.Perpendicular(reach).normalized;
            if (Vector2.Dot(across, sole) < 0) across = -across;
            float size = .10f + .90f*t;
            art.Fan(heel, heel + (reach*.68f - across*.105f)*size,
                heel + (reach*.94f - across*.083f)*size, heel + (reach + across*.019f)*size,
                heel + (reach*.62f + across*.12f)*size, Vector2.Lerp(heel,toe,size),
                waterInk, water, waterLight);
            art.Finish();
        }

        void DrawArmor(Surface art, Vector2 joint, Vector2 other, float length, float width, float outward)
        {
            art.Begin(joint, opacity[2]);
            float t = opening[2];
            Vector2 bone = (other - joint).normalized;
            Vector2 across = Vector2.Perpendicular(bone);
            if (across.x * outward < 0) across = -across;
            // Shingled facets sit along the current bone, pivoting with its entire length.
            Vector2 edge = joint + across * (.018f + .017f * t);
            float reach = Mathf.Lerp(.061f, length, t);
            float breadth = Mathf.Lerp(.023f, width, t);
            art.Leaf(edge - bone * reach * .19f, edge + bone * reach, breadth, outward * .012f,
                amberInk, amber, amberLight);
            if (t > .04f)
                art.Leaf(edge - bone * reach * .28f + across * breadth * .19f,
                    edge + bone * reach * .58f + across * breadth * .15f, breadth * .75f * t,
                    outward * .014f, amberInk, amber, amberLight);
            art.Finish();
        }

        void DrawSail(Surface art, Vector2 scapula, Vector2 wrist, Vector2 flank, float outward,
            float cycle, float spread, bool far)
        {
            art.Begin(scapula, opacity[3]);
            float t = opening[3];
            float sail = t * spread;
            Vector2 fold = new Vector2(outward * .072f, -.11f);
            if (t < .002f)
            {
                art.Leaf(scapula, scapula + fold, .031f, outward * .012f, silkInk, silk, silkLight);
            }
            else
            {
                // The leading strut goes through the wrist, then continues to the wingtip.
                // The trailing fabric is tethered to the ribs and widens as the arms open.
                Vector2 hand = Vector2.Lerp(scapula + fold * .38f, wrist, t);
                Vector2 corner = hand + new Vector2(outward * (.055f + .66f * sail),
                    .01f + .32f * sail + .025f * sail * Mathf.Sin(cycle));
                Vector2 seam = Vector2.Lerp(scapula + fold, flank, t);
                Vector2 billow = Vector2.Perpendicular(corner - scapula).normalized;
                if (billow.y > 0) billow = -billow;
                // Width perpendicular to the leading edge keeps both membranes readable
                // even when a high wrist and a low wrist make their spans oblique.
                Vector2 riblet = Vector2.Lerp(corner, seam, .23f) + billow * (.34f * sail);
                Vector2 scallop = Vector2.Lerp(corner, seam, .43f) + billow * (.25f * sail);
                Vector2 tail = Vector2.Lerp(corner, seam, .61f) + billow * (.53f * sail);
                Vector2 inner = Vector2.Lerp(corner, seam, .80f) + billow * (.24f * sail);
                Color32 fabric = far ? Color32.Lerp(silk, silkInk, .25f) : silk;
                Color32 skylight = Color32.Lerp(fabric, silkLight, far ? .48f : .72f);
                art.Fan(scapula, hand, corner, riblet, scallop, tail, silkInk, fabric, skylight, inner, seam);
                art.Stem(scapula, Vector2.Lerp(scapula, hand, .44f), hand, corner,
                    .023f, .006f, silkInk, fabric, skylight);
            }
            art.Finish();
        }

        public void Dispose() { foreach (var side in sides) side.Dispose(); }

        sealed class Anatomy
        {
            public readonly Surface palm, gill, web, shoulder, bracer, greave, sail;
            public bool planted;
            public Vector2 hold;
            public Anatomy(bool left, Transform[] roots, Material ink)
            {
                string label = left ? "Left " : "Right ";
                palm = new Surface(roots[0], label + "palm", 13, ink);
                gill = new Surface(roots[1], label + "gill", 11, ink);
                web = new Surface(roots[1], label + "web", 11, ink);
                shoulder = new Surface(roots[2], label + "shoulder plate", 13, ink);
                bracer = new Surface(roots[2], label + "bracer", 13, ink);
                greave = new Surface(roots[2], label + "greave", 13, ink);
                sail = new Surface(roots[3], label + "sail", left ? 10 : 11, ink);
            }
            public void Dispose()
            {
                palm.Dispose(); gill.Dispose(); web.Dispose(); shoulder.Dispose();
                bracer.Dispose(); greave.Dispose(); sail.Dispose();
            }
        }

        sealed class Surface
        {
            readonly Transform mount;
            readonly Mesh mesh;
            readonly List<Vector3> vertices = new List<Vector3>(256);
            readonly List<Color32> colors = new List<Color32>(256);
            readonly List<int> triangles = new List<int>(768);
            readonly Vector2[] fold = new Vector2[7];
            Vector2 origin;
            float opacity;

            public Surface(Transform parent, string name, int order, Material ink)
            {
                var go = new GameObject(name);
                mount = go.transform;
                mount.SetParent(parent, false);
                mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
                mesh.MarkDynamic();
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = ink;
                renderer.sortingOrder = order;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            }

            public void Begin(Vector2 joint, float visibility)
            {
                origin = joint;
                opacity = visibility;
                mount.localPosition = joint / Mathf.Max(.001f, mount.parent.localScale.x);
                vertices.Clear(); colors.Clear(); triangles.Clear();
            }

            int Vertex(Vector2 p, Color32 color)
            {
                color.a = (byte)Mathf.RoundToInt(color.a * opacity);
                colors.Add(color);
                vertices.Add(p - origin);
                return vertices.Count - 1;
            }

            void Triangle(int a, int b, int c)
            {
                triangles.Add(a); triangles.Add(b); triangles.Add(c);
            }

            public void Finish()
            {
                mesh.Clear();
                mesh.SetVertices(vertices);
                mesh.SetColors(colors);
                mesh.SetTriangles(triangles, 0, true);
            }

            public static Vector2 Curve(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
            {
                float u = 1 - t;
                return u*u*u*a + 3*u*u*t*b + 3*u*t*t*c + t*t*t*d;
            }

            public void Stem(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float baseWidth,
                float tipWidth, Color32 edge, Color32 fill, Color32 light)
            {
                int last = -1;
                for (int i = 0; i <= 10; i++)
                {
                    float t = i / 10f, u = 1 - t;
                    Vector2 p = Curve(a,b,c,d,t);
                    Vector2 n = Vector2.Perpendicular(u*u*(b-a) + 2*u*t*(c-b) + t*t*(d-c)).normalized;
                    float w = Mathf.Lerp(baseWidth, tipWidth, t);
                    int row = Vertex(p - n*w, edge);
                    Vertex(p - n*w*.44f, fill);
                    Vertex(p + n*w*.24f, light);
                    Vertex(p + n*w, edge);
                    if (last >= 0) JoinRows(last, row, 4);
                    last = row;
                }
            }

            public void Leaf(Vector2 a, Vector2 tip, float width, float bend,
                Color32 edge, Color32 shade, Color32 light)
            {
                Vector2 normal = Vector2.Perpendicular(tip - a).normalized;
                int last = -1;
                for (int i = 0; i <= 8; i++)
                {
                    float t = i / 8f;
                    float belly = Mathf.Sin(Mathf.PI * t);
                    Vector2 center = Vector2.Lerp(a, tip, t) + normal * (bend * belly);
                    float w = width * belly * (1.23f - .48f*t);
                    int row = Vertex(center - normal*w, edge);
                    Vertex(center - normal*w*.73f, shade);
                    Vertex(center + normal*w*.10f, light);
                    Vertex(center + normal*w*.70f, shade);
                    Vertex(center + normal*w, edge);
                    if (last >= 0) JoinRows(last, row, 5);
                    last = row;
                }
            }

            void JoinRows(int last, int row, int count)
            {
                for (int j = 1; j < count; j++)
                {
                    Triangle(last+j-1, row+j-1, row+j);
                    Triangle(last+j-1, row+j, last+j);
                }
            }

            public void Fan(Vector2 root, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Vector2 e,
                Color32 edge, Color32 shade, Color32 light, Vector2? f = null, Vector2? g = null)
            {
                fold[0] = a; fold[1] = b; fold[2] = c; fold[3] = d; fold[4] = e;
                int count = 5;
                if (f.HasValue && g.HasValue) { fold[5] = f.Value; fold[6] = g.Value; count = 7; }
                int baseVertex = Vertex(root, shade);
                int previous = -1;
                for (int i = 0; i < count - 1; i++)
                {
                    // Curved lobes meet the supporting rays in a crisp tip. The last
                    // three percent of the surface is its ink edge, the rest transmits light.
                    Vector2 left = fold[i], right = fold[i+1];
                    Vector2 before = i == 0 ? root : fold[i-1];
                    Vector2 after = i+2 < count ? fold[i+2] : root;
                    Vector2 c1 = left + .11f*(right-before), c2 = right - .11f*(after-left);
                    for (int j = i == 0 ? 0 : 1; j <= 4; j++)
                    {
                        float t = j*.25f;
                        Vector2 point = Curve(left, c1, c2, right, t);
                        float brightness = (i & 1) == 0 ? 1-t : t;
                        Color32 wash = Color32.Lerp(shade, light, .22f + .65f*brightness);
                        int row = Vertex(Vector2.Lerp(root, point, .65f), wash);
                        Vertex(Vector2.Lerp(root, point, .965f), Color32.Lerp(wash, light, .22f));
                        Vertex(point, edge);
                        if (previous >= 0)
                        {
                            Triangle(baseVertex, previous, row);
                            JoinRows(previous, row, 3);
                        }
                        previous = row;
                    }
                }
                // Distinct radial bones give each flexible bay a direction at game scale.
                Color32 vein = Color32.Lerp(shade, edge, .23f);
                Color32 litVein = Color32.Lerp(shade, light, .34f);
                for (int i = 0; i < count; i += 2)
                {
                    Vector2 point = fold[i];
                    var middle = Vector2.Lerp(root, point, .58f);
                    Stem(root, middle, middle, point, .013f, .0035f, vein, shade, litVein);
                }
            }

            public void Dispose() { if (mesh) Object.Destroy(mesh); }
        }
    }
}
