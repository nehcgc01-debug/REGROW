using System.Collections.Generic;
using UnityEngine;

namespace Regrow
{
    // Original creature artwork; roots, icons and soft lights also decorate the world.
    internal static class CreatureVisualArt
    {
        internal enum Part { Body, Leaf, Frill, Plate, Membrane, Root, Mote, Oval, Smile }
        static readonly Dictionary<Part, Sprite> cache = new Dictionary<Part, Sprite>();
        internal static readonly Color Pale = new Color(.86f, .96f, .87f);
        internal static readonly Color Roots = new Color(.57f, .86f, .57f);
        internal static readonly Color Gills = new Color(.27f, .81f, .79f);
        internal static readonly Color Shell = new Color(.89f, .64f, .32f);
        internal static readonly Color Glide = new Color(.76f, .68f, .95f);

        internal static Sprite Get(Part part)
        {
            if (cache.TryGetValue(part, out var sprite) && sprite) return sprite;
            const int size = 192;
            const float extent = 1.28f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "REGROW creature " + part,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave
            };
            var pixels = new Color32[size * size];
            Vector2[] contour = Contour(part);
            float pixelWidth = extent / size;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var p = new Vector2(((x + .5f) / size - .5f) * extent,
                    ((y + .5f) / size - .5f) * extent);
                pixels[y * size + x] = Paint(part, p, contour, pixelWidth);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Vector2 pivot = part == Part.Membrane ? new Vector2(.12f, .36f) :
                part == Part.Root ? new Vector2(.5f, .68f) : new Vector2(.5f, .5f);
            sprite = Sprite.Create(texture, new Rect(0, 0, size, size), pivot, size / extent,
                0, SpriteMeshType.FullRect);
            sprite.name = texture.name;
            sprite.hideFlags = HideFlags.DontSave;
            cache[part] = sprite;
            return sprite;
        }

        static Vector2[] Contour(Part part)
        {
            Vector2[] points;
            switch (part)
            {
                case Part.Body:
                    points = new[] { V(-.09f,.49f), V(.17f,.46f), V(.30f,.30f),
                        V(.31f,.07f), V(.42f,-.10f), V(.44f,-.29f), V(.29f,-.43f),
                        V(.03f,-.46f), V(-.25f,-.43f), V(-.41f,-.31f),
                        V(-.43f,-.12f), V(-.33f,.09f), V(-.27f,.32f) };
                    break;
                case Part.Frill:
                    points = new[] { V(-.48f,-.11f), V(-.24f,.21f), V(.02f,.42f),
                        V(.26f,.36f), V(.38f,.19f), V(.24f,.07f), V(.43f,-.12f),
                        V(.16f,-.33f), V(-.18f,-.28f) };
                    break;
                case Part.Plate:
                    points = new[] { V(-.15f,-.40f),V(-.29f,-.17f),V(-.25f,.21f),
                        V(.01f,.40f),V(.25f,.26f),V(.35f,-.07f),V(.20f,-.36f) };
                    break;
                case Part.Membrane:
                    points = new[] { V(-.49f,-.18f), V(-.34f,.15f), V(-.07f,.41f),
                        V(.23f,.49f), V(.48f,.34f), V(.38f,.08f), V(.46f,-.18f),
                        V(.17f,-.32f), V(-.09f,-.25f) };
                    break;
                default:
                    points = new[] { V(0,-.45f), V(-.17f,-.25f), V(-.22f,.05f),
                        V(-.12f,.31f), V(.03f,.48f), V(.20f,.20f), V(.19f,-.16f) };
                    break;
            }
            var smooth = new Vector2[points.Length * 5];
            for (int i = 0; i < points.Length; i++)
            for (int k = 0; k < 5; k++)
            {
                float t = k / 5f, t2 = t*t, t3 = t2*t;
                Vector2 a = points[(i+points.Length-1)%points.Length], b = points[i];
                Vector2 c = points[(i+1)%points.Length], d = points[(i+2)%points.Length];
                smooth[i*5+k] = .5f*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t2+(-a+3*b-3*c+d)*t3);
            }
            return smooth;
        }

        static Color Paint(Part part, Vector2 p, Vector2[] contour, float pixelWidth)
        {
            if (part == Part.Mote)
            {
                float glow = Mathf.Exp(-p.sqrMagnitude * 26);
                return new Color(1, 1, 1, Mathf.Clamp01(glow - .008f));
            }
            if (part == Part.Oval)
            {
                float d = p.magnitude - .49f;
                return new Color(1,1,1,Mathf.Clamp01(.5f-d/pixelWidth));
            }
            if (part == Part.Root || part == Part.Smile)
            {
                Vector2 a = part == Part.Root ? V(0,.23f) : V(-.25f,.10f);
                Vector2 b = part == Part.Root ? V(-.02f,-.10f) : V(-.16f,-.18f);
                Vector2 c = part == Part.Root ? V(.31f,-.08f) : V(.16f,-.18f);
                Vector2 d = part == Part.Root ? V(.28f,-.35f) : V(.25f,.10f);
                float distance = 10;
                Vector2 previous = a;
                for (int i=1;i<=20;i++)
                {
                    float t=i/20f, u=1-t;
                    Vector2 next=u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;
                    float width=part==Part.Root?Mathf.Lerp(.055f,.012f,t):.04f;
                    distance=Mathf.Min(distance,SegmentDistance(p,previous,next)-width);
                    previous=next;
                }
                Color tint=part==Part.Root?Color.Lerp(Roots,Pale,Mathf.InverseLerp(-.35f,.2f,p.y)):
                    new Color(.13f,.29f,.30f);
                tint.a=Mathf.Clamp01(.5f-distance/pixelWidth);
                return tint;
            }
            float signed = PolygonDistance(p, contour);
            float alpha = Mathf.Clamp01(.5f - signed / pixelWidth);
            if (alpha <= 0) return Color.clear;
            Color baseColor = part==Part.Body?Pale:part==Part.Frill?Gills:
                part==Part.Plate?Shell:part==Part.Membrane?Glide:Roots;
            Color shade = Color.Lerp(baseColor*.68f, baseColor,
                Mathf.Clamp01((p.y+.45f)/.9f));
            if(part==Part.Body)
            {
                shade=Color.Lerp(new Color(.47f,.68f,.72f),new Color(.98f,.99f,.86f),
                    Mathf.Clamp01((p.y+.49f)/.85f));
                float light=Mathf.Exp(-((p-V(-.14f,.25f)).sqrMagnitude)*33);
                shade=Color.Lerp(shade,Color.white,light*.48f);
                float core=Mathf.Exp(-((p-V(.01f,-.12f)).sqrMagnitude)*85);
                shade=Color.Lerp(shade,new Color(.78f,.97f,.62f),core*.65f);
            }
            else
            {
                float seam=SegmentDistance(p,part==Part.Membrane?V(-.47f,-.16f):V(0,-.38f),
                    part==Part.Membrane?V(.36f,.33f):V(0,.33f));
                shade=Color.Lerp(shade,Color.Lerp(baseColor,Color.white,.5f),
                    Mathf.Clamp01(1-seam/.018f)*.52f);
                if(part==Part.Membrane || part==Part.Frill)
                {
                    Vector2 root=part==Part.Membrane?V(-.47f,-.16f):V(-.42f,-.10f);
                    float vein=Mathf.Min(SegmentDistance(p,root,V(.14f,.34f)),SegmentDistance(p,root,V(.30f,-.18f)));
                    shade=Color.Lerp(shade,Color.Lerp(baseColor,Color.white,.6f),Mathf.Clamp01(1-vein/.011f)*.3f);
                }
            }
            Color outline = part==Part.Plate?new Color(.35f,.24f,.17f):
                part==Part.Membrane?new Color(.32f,.30f,.48f):new Color(.10f,.27f,.29f);
            float edge = Mathf.SmoothStep(0,1,Mathf.Clamp01((-signed-.012f)/.012f));
            shade=Color.Lerp(outline,shade,edge);
            shade.a=alpha*(part==Part.Frill?.9f:part==Part.Membrane?.91f:1);
            return shade;
        }

        static float PolygonDistance(Vector2 p, Vector2[] points)
        {
            bool inside=false;float distance=10;
            for(int i=0,j=points.Length-1;i<points.Length;j=i++)
            {
                Vector2 a=points[j],b=points[i];
                distance=Mathf.Min(distance,SegmentDistance(p,a,b));
                if((a.y>p.y)!=(b.y>p.y) && p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)
                    inside=!inside;
            }
            return inside?-distance:distance;
        }
        static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab=b-a;
            return (p-a-ab*Mathf.Clamp01(Vector2.Dot(p-a,ab)/Mathf.Max(.000001f,ab.sqrMagnitude))).magnitude;
        }
        static Vector2 V(float x,float y)=>new Vector2(x,y);
    }
}
