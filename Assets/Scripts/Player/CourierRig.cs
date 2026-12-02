using UnityEngine;

namespace Regrow
{
    // The five illustrations share one silhouette rig. Only the rendered sprite is posed.
    internal sealed class CourierRig
    {
        static readonly int Step = Shader.PropertyToID("_StepPose");
        static readonly int Limb = Shader.PropertyToID("_LimbPose");
        static readonly int Knees = Shader.PropertyToID("_KneePose");
        static readonly int Cloth = Shader.PropertyToID("_ClothPose");
        static readonly int ArtSize = Shader.PropertyToID("_ArtSize");
        static readonly int Surface = Shader.PropertyToID("_SurfaceLight");

        readonly Sprite[] costumes = new Sprite[5];
        readonly MeshRenderer renderer;
        readonly Mesh mesh;
        Vector3 costumeScale;

        readonly MaterialPropertyBlock pose = new MaterialPropertyBlock();
        Vector4 limbs, cloth;
        Vector2 knees, light;
        int current = -1;
        float phase, strideWeight, angle;

        public float Tilt { get; private set; }
        public float Lift { get; private set; }

        public CourierRig(Transform puppet)
        {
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

        // A single grid belongs to this character. The original costume textures
        // and imported sprite geometry can stay immutable in both Editor and Player.
        static Mesh BuildMesh()
        {
            const int columns = 32, rows = 40;
            var positions = new Vector3[(rows + 1) * (columns + 1)];
            var uvs = new Vector2[positions.Length];
            var colors = new Color32[positions.Length];
            var triangles = new int[rows * columns * 6];
            int index = 0;
            for (int y = 0; y <= rows; y++)
            for (int x = 0; x <= columns; x++)
            {
                int v = y * (columns + 1) + x;
                var uv = new Vector2((float)x / columns, (float)y / rows);
                positions[v] = new Vector3(uv.x - .5f, uv.y - .5f, 0);
                uvs[v] = uv;
                colors[v] = new Color32(255,255,255,255);
                if (x == columns || y == rows) continue;
                triangles[index++] = v;
                triangles[index++] = v + columns + 1;
                triangles[index++] = v + 1;
                triangles[index++] = v + 1;
                triangles[index++] = v + columns + 1;
                triangles[index++] = v + columns + 2;
            }
            var grid = new Mesh
            {
                name = "Courier articulated grid",
                hideFlags = HideFlags.DontSave,
                vertices = positions,
                uv = uvs,
                colors32 = colors,
                triangles = triangles,
                bounds = new Bounds(Vector3.zero, new Vector3(1.75f, 1.45f, .1f))
            };
            grid.UploadMeshData(true);
            return grid;
        }

        public bool SetCostume(TraitType? form)
        {
            int next = form.HasValue ? (int)form.Value + 1 : 0;
            if (next == current) return false;
            current = next;
            var sprite = costumes[next];
            const float height = 1.48f;
            float aspect = sprite.rect.width / sprite.rect.height;
            costumeScale = new Vector3(height * aspect, height, 1);
            pose.SetTexture("_MainTex", sprite.texture);
            pose.SetVector(ArtSize, new Vector4(aspect, 1, 0, 0));
            renderer.transform.localPosition = new Vector3(0, -.49f + height * .5f, 0);
            return true;
        }

        public void Reset()
        {
            phase = strideWeight = angle = Tilt = Lift = 0;
            limbs = cloth = Vector4.zero;
            knees = light = Vector2.zero;
        }

        public void Animate(PlayerController player, Vector2 velocity, int facing, float dt, float wingSpread)
        {
            renderer.transform.localScale = new Vector3(costumeScale.x * facing, costumeScale.y, 1);
            bool moving = !player.Locked;
            bool climb = moving && player.IsClimbing;
            bool swim = moving && player.ActiveForm == TraitType.Gills;
            bool sail = wingSpread > 0;
            float speed = moving ? Mathf.Clamp01(Mathf.Abs(velocity.x) / player.speed) : 0;
            float run = player.Grounded && !swim && !climb ? speed : 0;
            float blend = dt > 0 ? 1 - Mathf.Exp(-dt * 14) : 1;
            strideWeight = Mathf.Lerp(strideWeight, run, blend);
            float cadence = climb ? 8.5f : swim ? 4.5f + speed * 3 : sail ? 3.7f :
                player.Grounded ? Mathf.Lerp(2.3f, 18, run) : 2.8f;
            phase = Mathf.Repeat(phase + dt * cadence, Mathf.PI * 2);
            float beat = Mathf.Sin(phase), cross = Mathf.Cos(phase);
            float wake = Mathf.Sin(phase - .8f);
            Vector4 target;
            Vector2 kneeTarget;
            float lean, lift = 0;

            if (climb)
            {
                // Opposite hand and knee rise towards the next bark hold.
                target = new Vector4(22 + 22 * beat, 22 - 22 * beat, -12 - 32 * beat, 25 - 27 * beat);
                kneeTarget = new Vector2(-26 - 21 * beat, -26 + 21 * beat);
                lean = -10 + 5 * cross;
                lift = .027f * cross;
            }
            else if (swim)
            {
                // Tip the torso into the current. Flutter kicks and a slower arm stroke read separately.
                float kick = Mathf.Sin(phase * 2);
                target = new Vector4(11 + 21 * kick, 11 - 21 * kick, -20 - 20 * beat, 27 - 20 * beat);
                kneeTarget = new Vector2(-23 - 16 * kick, -23 + 16 * kick);
                lean = -Mathf.Lerp(17, 57, speed) + Mathf.Clamp(velocity.y * 1.8f, -9, 14) + 3 * beat;
                lift = .025f * cross;
            }
            else if (sail)
            {
                target = new Vector4(13 + 3 * beat, -12 - 6 * beat,
                    -28 - 16 * wingSpread - 3 * cross, 22 + 19 * wingSpread + 3 * cross);
                kneeTarget = new Vector2(-16, -32);
                lean = -20 - 9 * wingSpread + 3 * cross;
                lift = .018f * beat;
            }
            else if (moving && !player.Grounded)
            {
                float rising = Mathf.InverseLerp(-5, 5, velocity.y);
                target = new Vector4(Mathf.Lerp(5, 46, rising), Mathf.Lerp(-7, -18, rising),
                    Mathf.Lerp(-30, -12, rising), Mathf.Lerp(33, 43, rising));
                kneeTarget = new Vector2(Mathf.Lerp(-9, -42, rising), Mathf.Lerp(-11, -29, rising));
                lean = Mathf.Lerp(3, -13, rising) * (.4f + .6f * speed);
            }
            else
            {
                target = new Vector4(beat * 35, -beat * 35, -beat * 21, beat * 21) * strideWeight;
                target.z += -2 + 2 * beat;
                target.w += 2 - 2 * beat;
                kneeTarget = new Vector2(-Mathf.Max(0, -cross), -Mathf.Max(0, cross)) * (32 * strideWeight);
                lean = -8 * strideWeight + beat * 1.8f;
                lift = (.015f + .045f * Mathf.Abs(beat)) * strideWeight;
            }

            limbs = Vector4.Lerp(limbs, target, blend);
            knees = Vector2.Lerp(knees, kneeTarget, blend);
            angle = Mathf.Lerp(angle, lean, blend);
            Tilt = angle * facing;
            Lift = Mathf.Lerp(Lift, lift, blend);
            // The collar stays pinned. Hair tips, sprout and cloak hems catch up after the body.
            float drag = speed * .73f + (sail ? .42f : 0);
            float fall = Mathf.Clamp(-velocity.y / 9, -.65f, 1);
            var clothTarget = new Vector4(-drag + wake * .16f, fall + wake * .18f,
                -angle * .18f + cross * (climb || swim ? 2.5f : 1.7f), wake * strideWeight);
            cloth = Vector4.Lerp(cloth, clothTarget, dt > 0 ? 1 - Mathf.Exp(-7 * dt) : 1);
            light = Vector2.Lerp(light, new Vector2(swim ? 1 : 0, sail ? 1 : 0), blend);
            pose.SetVector(Step, new Vector4(beat, cross, strideWeight, phase));
            pose.SetVector(Limb, limbs * Mathf.Deg2Rad);
            pose.SetVector(Knees, new Vector4(knees.x * Mathf.Deg2Rad, knees.y * Mathf.Deg2Rad, 0, 0));
            pose.SetVector(Cloth, new Vector4(cloth.x, cloth.y, cloth.z * Mathf.Deg2Rad, cloth.w));
            pose.SetVector(Surface, new Vector4(light.x, light.y, facing, 0));
            renderer.SetPropertyBlock(pose);
        }

        public void Dispose()
        {
            if (mesh) Object.Destroy(mesh);
        }
    }
}
