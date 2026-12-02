using UnityEngine;

namespace Regrow
{
    // Each painted costume shares this grid. The organs sample the same posed triangles.
    internal sealed class CourierRig
    {
        const int Columns = 32, Rows = 40;
        const float Height = 1.48f;
        static readonly int MainTex = Shader.PropertyToID("_MainTex");
        static readonly int Step = Shader.PropertyToID("_StepPose");
        static readonly int Limb = Shader.PropertyToID("_LimbPose");
        static readonly int Knees = Shader.PropertyToID("_KneePose");
        static readonly int Cloth = Shader.PropertyToID("_ClothPose");
        static readonly int Surface = Shader.PropertyToID("_SurfaceLight");

        readonly Sprite[] costumes = new Sprite[5];
        readonly MeshRenderer renderer;
        readonly Mesh mesh;
        readonly MaterialPropertyBlock paint = new MaterialPropertyBlock();
        readonly Binding[] bind = new Binding[(Rows + 1) * (Columns + 1)];
        readonly Vector3[] vertices = new Vector3[(Rows + 1) * (Columns + 1)];
        readonly Transform body;
        float aspect, angle, strideWeight, phase, impactAge, impactStrength, previousFall;
        bool wasAirborne;
        int current = -1;
        Vector4 limbs, cloth;
        Vector2 knees, elbows, light;

        public float Tilt { get; private set; }
        public float Lift { get; private set; }
        public float Landing { get; private set; }
        public float Cycle => phase;

        // The masks are computed once in rest-pose texture space. Joint rotations use
        // physical lengths, so a narrow texture does not turn arcs into ellipses.
        struct Binding
        {
            public Vector2 uv;
            public bool right;
            public float thigh, shin, sleeve, forearm, hem, hairTip, sprout, head, aboveBoot;

            public Binding(Vector2 uv)
            {
                this.uv = uv;
                right = uv.x >= .5f;
                float edge = Mathf.Abs(uv.x - .5f);
                thigh = (1 - Smooth(.182f, .274f, uv.y)) * (1 - Smooth(.167f, .265f, edge));
                shin = (1 - Smooth(.10f, .16f, uv.y)) * (1 - Smooth(.19f, .275f, edge));
                float armBand = Smooth(.157f, .222f, uv.y) * (1 - Smooth(.447f, .53f, uv.y));
                sleeve = Smooth(.075f, .195f, edge) * armBand;
                forearm = sleeve * (1 - Smooth(.285f, .386f, uv.y));
                hem = Smooth(.089f, .26f, edge) * Smooth(.163f, .23f, uv.y) * (1 - Smooth(.29f, .48f, uv.y));
                hairTip = Smooth(.17f, .37f, Mathf.Abs(uv.x - .53f)) *
                    Smooth(.493f, .56f, uv.y) * (1 - Smooth(.68f, .82f, uv.y));
                sprout = Smooth(.87f, .97f, uv.y);
                head = Smooth(.502f, .588f, uv.y);
                aboveBoot = Smooth(.055f, .31f, uv.y);
            }

            static float Smooth(float lo, float hi, float value)
            {
                float t = Mathf.Clamp01((value - lo) / (hi - lo));
                return t * t * (3 - 2 * t);
            }
        }

        // Cache the affine coefficients once per joint and frame.
        struct Joint
        {
            readonly Vector2 center;
            readonly float sin, cosineDelta;

            public Joint(float x, float y, float degrees, float artAspect)
            {
                center = new Vector2(x * artAspect, y);
                float rad = degrees * Mathf.Deg2Rad;
                sin = Mathf.Sin(rad);
                cosineDelta = Mathf.Cos(rad) - 1;
            }

            public Vector2 Turn(Vector2 p, float weight)
            {
                Vector2 d = p - center;
                return new Vector2(p.x + weight * (d.x * cosineDelta - d.y * sin),
                    p.y + weight * (d.y * cosineDelta + d.x * sin));
            }
        }

        public CourierRig(Transform puppet)
        {
            body = puppet.parent.parent;
            renderer = puppet.gameObject.AddComponent<MeshRenderer>();
            var material = Resources.Load<Material>("Warden/CourierInk");
            if (!material || !material.shader)
                throw new System.InvalidOperationException("CourierInk material or shader is unavailable");
            renderer.sharedMaterial = material;
            renderer.sortingOrder = 12;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            mesh = BuildMesh();
            puppet.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            string[] names = { "Seed", "Bark", "Tide", "Amber", "Wind" };
            for (int i = 0; i < names.Length; i++)
            {
                costumes[i] = Resources.Load<Sprite>("Warden/" + names[i]);
                if (!costumes[i]) throw new System.InvalidOperationException("Missing courier illustration " + names[i]);
            }
        }

        Mesh BuildMesh()
        {
            var uv = new Vector2[vertices.Length];
            var colors = new Color32[vertices.Length];
            var triangles = new int[Rows * Columns * 6];
            int index = 0;
            for (int y = 0; y <= Rows; y++)
            for (int x = 0; x <= Columns; x++)
            {
                int v = y * (Columns + 1) + x;
                uv[v] = new Vector2((float)x / Columns, (float)y / Rows);
                vertices[v] = uv[v] - Vector2.one * .5f;
                bind[v] = new Binding(uv[v]);
                colors[v] = new Color32(255, 255, 255, 255);
                if (x == Columns || y == Rows) continue;
                triangles[index++] = v;
                triangles[index++] = v + Columns + 1;
                triangles[index++] = v + 1;
                triangles[index++] = v + 1;
                triangles[index++] = v + Columns + 1;
                triangles[index++] = v + Columns + 2;
            }
            var grid = new Mesh { name = "Courier articulated grid", hideFlags = HideFlags.DontSave };
            grid.MarkDynamic();
            grid.vertices = vertices;
            grid.uv = uv;
            grid.colors32 = colors;
            grid.triangles = triangles;
            grid.bounds = new Bounds(Vector3.zero, new Vector3(2.6f, 1.75f, .1f));
            return grid;
        }

        public bool SetCostume(TraitType? form)
        {
            int next = form.HasValue ? (int)form.Value + 1 : 0;
            if (next == current) return false;
            current = next;
            var sprite = costumes[next];
            aspect = sprite.rect.width / sprite.rect.height;
            paint.SetTexture(MainTex, sprite.texture);
            renderer.transform.localPosition = new Vector3(0, -.49f + Height * .5f, 0);
            return true;
        }

        public void Reset()
        {
            phase = strideWeight = angle = Tilt = Lift = 0;
            impactAge = 1;
            impactStrength = Landing = previousFall = 0;
            wasAirborne = false;
            limbs = cloth = Vector4.zero;
            knees = elbows = light = Vector2.zero;
        }

        void Land(bool dryGround, bool inFlight, float vertical, float dt)
        {
            if (dryGround && wasAirborne && previousFall > 2.2f)
            {
                impactAge = 0;
                impactStrength = Mathf.Lerp(.66f, 1, Mathf.InverseLerp(2.2f, 10, previousFall));
            }
            impactAge += dt;
            Landing = dryGround ? impactStrength * Mathf.SmoothStep(0, 1, impactAge / .056f) *
                (1 - Mathf.SmoothStep(0, 1, (impactAge - .067f) / .18f)) : 0;
            // Contact may cancel vertical velocity one physics step before the
            // controller's ground probe reports the landing.
            previousFall = inFlight ? Mathf.Max(previousFall, -vertical) : 0;
            wasAirborne = inFlight;
        }

        public void Animate(PlayerController player, Vector2 velocity, int facing, float dt, float wingSpread)
        {
            if (aspect <= 0) return;
            renderer.transform.localScale = new Vector3(Height * aspect * facing, Height, 1);
            bool awake = !player.Locked;
            bool climb = awake && player.IsClimbing;
            bool swim = awake && player.ActiveForm == TraitType.Gills;
            bool sail = awake && wingSpread > 0;
            bool dryGround = awake && !swim && !climb && player.Grounded && velocity.y < 1.5f;
            bool flight = awake && !swim && !climb && !sail && !dryGround;
            bool armor = dryGround && player.ActiveForm == TraitType.Shell;
            float speed = awake ? Mathf.Clamp01(Mathf.Abs(velocity.x) / player.speed) : 0;
            float blend = dt > 0 ? 1 - Mathf.Exp(-dt * 20) : 1;
            strideWeight = Mathf.Lerp(strideWeight, dryGround ? speed : 0, blend);
            float cadence = climb ? 14 : swim ? 4.5f + speed * 3.4f : sail ? 3.8f :
                dryGround ? Mathf.Lerp(2.4f, armor ? 12 : 17, speed) : 3;
            phase = Mathf.Repeat(phase + dt * cadence, Mathf.PI * 2);
            float beat = Mathf.Sin(phase), cross = Mathf.Cos(phase);
            Land(dryGround, flight, velocity.y, dt);

            Vector4 target = Vector4.zero;
            Vector2 bend = Vector2.zero, forearms = Vector2.zero;
            float lean = 0, lift = 0, head = 0;
            if (climb)
            {
                // Hands alternate high reach and loaded low pull. The opposite boot
                // drives into the wall while the growing palm tendril bears the load.
                float reach = .5f + .5f * beat;
                target = new Vector4(75 - 61 * reach, 14 + 65 * reach, 22 + 62 * reach, 85 - 60 * reach);
                bend = new Vector2(-39 - 32 * (1 - reach), -39 - 32 * reach);
                forearms = new Vector2(28 + 26 * reach, 52 - 26 * reach);
                lean = 4 + 5 * cross;
                head = -8;
            }
            else if (swim)
            {
                float kick = Mathf.Sin(phase * 2);
                target = new Vector4(7 + 48 * kick, 7 - 48 * kick, -19 - 34 * beat, 25 - 40 * beat);
                bend = new Vector2(-16 - 21 * Mathf.Max(0, -kick), -16 - 21 * Mathf.Max(0, kick));
                forearms = new Vector2(-7 - 18 * cross, 7 - 18 * cross);
                lean = -Mathf.Lerp(28, 71, speed) + Mathf.Clamp(velocity.y * 1.55f, -10, 15);
                head = 13;
            }
            else if (sail)
            {
                target = new Vector4(-14, 8, -58 - 14 * wingSpread, 58 + 14 * wingSpread);
                bend = new Vector2(-44, -19);
                forearms = new Vector2(-16, 16);
                lean = -24 - 8 * wingSpread + 2 * cross;
                head = 6;
            }
            else if (flight)
            {
                // Contrasting silhouettes: a split stride with tucked rear boot on the
                // way up; one long probing leg and open balancing arms on descent.
                float rising = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-1.5f, 3.6f, velocity.y));
                target = Vector4.Lerp(new Vector4(-27, 10, -40, 33),
                    new Vector4(-37, 88, -31, 65), rising);
                bend = Vector2.Lerp(new Vector2(-49, 2), new Vector2(-22, -38), rising);
                forearms = Vector2.Lerp(new Vector2(-10, 9), new Vector2(-12, 42), rising);
                lean = Mathf.Lerp(8, -18, rising);
                head = Mathf.Lerp(-3, 8, rising);
            }
            else if (armor)
            {
                target = new Vector4(28 + 21 * beat * speed, 20 - 21 * beat * speed, 14, 43);
                bend = new Vector2(-51 - 13 * cross * speed, -44 + 13 * cross * speed);
                forearms = new Vector2(46, 55);
                lean = -18 - 2 * Mathf.Abs(beat) * speed;
                head = -6;
            }
            else
            {
                target = new Vector4(-43 * beat, 43 * beat, 28 * beat, -28 * beat) * strideWeight;
                bend = new Vector2(-Mathf.Max(0, cross), -Mathf.Max(0, -cross)) * (44 * strideWeight);
                forearms = new Vector2(10 + 13 * cross, 14 - 13 * cross) * strideWeight;
                lean = -7 * strideWeight + 1.1f * beat;
                head = 2 * strideWeight;
            }
            if (Landing > 0)
            {
                target = Vector4.Lerp(target, new Vector4(51, 65, 4, 21), Landing);
                bend = Vector2.Lerp(bend, new Vector2(-96, -111), Landing);
                forearms = Vector2.Lerp(forearms, new Vector2(16, -4), Landing);
                lean = Mathf.Lerp(lean, -16, Landing);
                head = Mathf.Lerp(head, 9, Landing);
            }
            float response = Landing > .1f ? 1 - Mathf.Exp(-dt * 45) : blend;
            limbs = Vector4.Lerp(limbs, target, response);
            knees = Vector2.Lerp(knees, bend, response);
            elbows = Vector2.Lerp(elbows, forearms, response);
            angle = Mathf.Lerp(angle, lean, blend);
            Tilt = angle * facing;
            float wake = Mathf.Sin(phase - .8f);
            float drag = speed * .73f + (sail ? .42f : 0);
            var clothTarget = new Vector4(-drag + wake * .16f, Mathf.Clamp(-velocity.y / 9, -.65f, 1) + wake * .18f,
                head - angle * .14f + cross * (climb || swim ? 2 : 1.4f), wake * strideWeight);
            cloth = Vector4.Lerp(cloth, clothTarget, dt > 0 ? 1 - Mathf.Exp(-9 * dt) : 1);
            Deform(beat, cross);
            if (dryGround)
            {
                // Plant the lowest sole after flexion. Bending two knees visibly lowers
                // the pelvis rather than lifting both boots off the landing surface.
                Vector2 left = BodyPoint(.385f, .014f), right = BodyPoint(.621f, .014f);
                float sin = Mathf.Sin(Tilt * Mathf.Deg2Rad), cos = Mathf.Cos(Tilt * Mathf.Deg2Rad);
                float lowest = Mathf.Min(left.y * cos + left.x * sin, right.y * cos + right.x * sin);
                lift = Mathf.Clamp((-.47f - lowest) * body.localScale.y, -.32f, .13f);
            }
            Lift = lift;
            light = Vector2.Lerp(light, new Vector2(swim ? 1 : 0, sail ? 1 : 0), blend);
            paint.SetVector(Step, new Vector4(beat, cross, strideWeight, phase));
            paint.SetVector(Limb, limbs * Mathf.Deg2Rad);
            paint.SetVector(Knees, new Vector4(knees.x, knees.y, 0, 0) * Mathf.Deg2Rad);
            paint.SetVector(Cloth, new Vector4(cloth.x, cloth.y, cloth.z * Mathf.Deg2Rad, cloth.w));
            paint.SetVector(Surface, new Vector4(light.x, light.y, facing, 0));
            renderer.SetPropertyBlock(paint);
        }

        void Deform(float beat, float cross)
        {
            var leftHip = new Joint(.417f, .23f, limbs.x, aspect);
            var rightHip = new Joint(.566f, .23f, limbs.y, aspect);
            var leftKnee = new Joint(.373f, .138f, knees.x, aspect);
            var rightKnee = new Joint(.591f, .138f, knees.y, aspect);
            var leftShoulder = new Joint(.383f, .476f, limbs.z, aspect);
            var rightShoulder = new Joint(.627f, .476f, limbs.w, aspect);
            var leftElbow = new Joint(.302f, .36f, elbows.x, aspect);
            var rightElbow = new Joint(.705f, .36f, elbows.y, aspect);
            var head = new Joint(.535f, .529f, cloth.z, aspect);
            for (int i = 0; i < bind.Length; i++)
            {
                var b = bind[i];
                var p = new Vector2(b.uv.x * aspect, b.uv.y);
                p = (b.right ? rightKnee : leftKnee).Turn(p, b.shin);
                p = (b.right ? rightHip : leftHip).Turn(p, b.thigh);
                p = (b.right ? rightElbow : leftElbow).Turn(p, b.forearm);
                p = (b.right ? rightShoulder : leftShoulder).Turn(p, b.sleeve);
                p.x += aspect * (b.hem * (.027f * cloth.x + .008f * cloth.w) +
                    (b.hairTip + b.sprout) * .045f * cloth.x);
                p.y += b.hem * (.024f * cloth.y + .005f * cross * (b.right ? 1 : -1)) +
                    b.hairTip * (.02f * cloth.y + .004f * beat);
                p = head.Turn(p, b.head);
                // The soles support the character. As the knees fold, the hips and
                // shoulders sink together; the head retains its painted proportions.
                p.y -= Landing * .125f * b.aboveBoot;
                vertices[i] = new Vector3(p.x / aspect - .5f, p.y - .5f, 0);
            }
            mesh.SetVertices(vertices, 0, vertices.Length, UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        }

        // Barycentric lookup on the exact same diagonal used in BuildMesh. This also
        // works between grid vertices, where evaluating a continuous curve could drift.
        public Vector2 BodyPoint(float u, float v)
        {
            float x = Mathf.Clamp01(u) * Columns, y = Mathf.Clamp01(v) * Rows;
            int col = Mathf.Min(Mathf.FloorToInt(x), Columns - 1);
            int row = Mathf.Min(Mathf.FloorToInt(y), Rows - 1);
            int i = row * (Columns + 1) + col;
            float dx = x - col, dy = y - row;
            Vector3 p;
            if (dx + dy <= 1)
                p = vertices[i] + dx * (vertices[i + 1] - vertices[i]) + dy * (vertices[i + Columns + 1] - vertices[i]);
            else
            {
                int opposite = i + Columns + 2;
                p = vertices[opposite] + (1 - dx) * (vertices[opposite - 1] - vertices[opposite]) +
                    (1 - dy) * (vertices[i + 1] - vertices[opposite]);
            }
            return body.InverseTransformPoint(renderer.transform.TransformPoint(p));
        }

        public void Dispose()
        {
            if (mesh) Object.Destroy(mesh);
        }
    }
}
