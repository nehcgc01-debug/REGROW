using System.Collections.Generic;
using UnityEngine;

namespace Regrow
{
    // All deformation is below the dedicated body child. Physics is only observed.
    public class PlayerTraitVisuals : MonoBehaviour
    {
        public Transform body;
        public GameObject[] features;
        public float Pulse;
        public int VisibleTraitMask { get; private set; }
        public float TransformationGlow => transforming ? Mathf.Sin(Mathf.Clamp01(transformAge / .92f) * Mathf.PI) : 0;

        TraitManager traits;
        PlayerController player;
        Rigidbody2D physicsBody;
        SpriteRenderer[] retiredRenderers;
        readonly Transform[] ownedRoots = new Transform[4];
        Transform moteRoot;
        SpriteRenderer shadow;
        CourierRig courierRig;
        SpriteRenderer glow;
        readonly Transform[] tendrils = new Transform[6];
        readonly Transform[] frills = new Transform[2];
        readonly Transform[] membranes = new Transform[2];
        readonly SpriteRenderer[][] traitRenderers = new SpriteRenderer[4][];
        readonly Color[][] traitColors = new Color[4][];
        readonly List<Mote> motes = new List<Mote>(24);
        readonly System.Random random = new System.Random(131);
        Vector3 bodyScale, bodyPosition, lastPosition;
        Quaternion bodyRotation;
        Vector2 lastVelocity;
        bool ready, lastGrounded, transforming, applied;
        int oldIndex = -1, newIndex = -1, lastDeaths, facing = 1;
        float squash, squashVelocity;
        float transformAge, glideOpen;

        sealed class Mote
        {
            public Transform transform;
            public SpriteRenderer renderer;
            public Vector2 velocity;
            public Color color;
            public float age, life, size, spin;
        }

        void Awake()
        {
            traits = GetComponent<TraitManager>();
            player = GetComponent<PlayerController>();
            physicsBody = GetComponent<Rigidbody2D>();
            if (!traits || !player || !physicsBody) { enabled = false; return; }
            // Never fall back to deforming the Rigidbody2D's transform.
            if (!body || body == transform || !body.IsChildOf(transform))
            {
                body = transform.Find("Breathing body");
                if (!body) body = Child(transform, "Breathing body");
            }
            bodyScale = body.localScale * 1.22f;
            bodyPosition = body.localPosition + Vector3.up * .10f;
            bodyRotation = body.localRotation;
            BuildPresentation();
            ready = true;
            traits.Changed += Refresh;
            Refresh();
            lastPosition = transform.position;
            lastGrounded = player.Grounded;
        }

        void OnEnable() { if (ready) ResetPresentation(); }
        void OnDisable() { if (ready) ResetPresentation(); }
        void OnDestroy()
        {
            if (traits) traits.Changed -= Refresh;
            if (moteRoot) Destroy(moteRoot.gameObject);
            courierRig?.Dispose();
        }

        void BuildPresentation()
        {
            // Retire ALL previous art and roots, including roots with stale/aliased references.
            // Each adaptation now owns exactly one independent subtree.
            retiredRenderers = body.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var renderer in retiredRenderers)
                renderer.enabled = false;
            if (features != null) foreach (var previous in features)
                if (previous && previous.transform != body && previous.transform != transform &&
                    previous.transform.IsChildOf(transform)) previous.SetActive(false);
            foreach (string name in new[] { "Creature presentation", "Adaptations" })
            {
                var previous = body.Find(name);
                if (previous) { previous.gameObject.SetActive(false); Destroy(previous.gameObject); }
            }
            features = new GameObject[4];
            var adaptations = Child(body, "Adaptations");
            for (int i = 0; i < 4; i++)
            {
                ownedRoots[i] = Child(adaptations, ((TraitType)i).ToString());
                features[i] = ownedRoots[i].gameObject;
            }
            var skin = Child(body, "Creature presentation");
            Draw(skin, "Spirit aura", CreatureVisualArt.Part.Mote,
                new Vector2(0,.02f),new Vector2(1.14f,1.12f),new Color(.64f,.91f,.80f,.11f),5);
            courierRig = new CourierRig(Child(skin, "Seed courier"));
            ShowCostume(null);
            glow = Draw(skin, "Seed lantern", CreatureVisualArt.Part.Mote,
                new Vector2(.02f,.19f), new Vector2(.35f,.35f),
                new Color(1,.94f,.68f,.3f), 13);
            shadow = Draw(transform, "Foot shade", CreatureVisualArt.Part.Mote,
                Vector2.zero, Vector2.one, new Color(.03f,.09f,.11f,.8f), 6);
            for (int s=0;s<2;s++)
            {
                int side=s==0?-1:1;
                var roots=Child(features[0].transform,"Grown roots");
                for(int k=0;k<3;k++)
                    tendrils[s*3+k]=Draw(roots,"Root "+k,CreatureVisualArt.Part.Root,
                        new Vector2(side*(.30f+k*.025f),-.11f+k*.035f),
                        new Vector2(side*(.46f+k*.09f),.55f-k*.065f),
                        Color.white,9,side*(k*25-20)).transform;
                var gills=Child(features[1].transform,"Grown frills");
                frills[s]=Draw(gills,"Breathing frill",CreatureVisualArt.Part.Frill,
                    new Vector2(side*.37f,.28f),new Vector2(side*.46f,.48f),
                    Color.white,9,side*5).transform;
                var shell=Child(features[2].transform,"Hardened skin");
                for(int k=0;k<3;k++)
                    Draw(shell,"Bark plate "+k,CreatureVisualArt.Part.Plate,
                        new Vector2(side*(k==1?.36f:.32f),.06f-k*.125f),
                        new Vector2(side*.21f,.26f),Color.white,10,side*(16-k*12));
                var glide=Child(features[3].transform,"Grown membranes");
                membranes[s]=Draw(glide,"Petal membrane",CreatureVisualArt.Part.Membrane,
                    new Vector2(side*.23f,.12f),new Vector2(side*.36f,.52f),
                    Color.white,8,side*64).transform;
            }
            for(int i=0;i<4;i++)
            {
                var all=features[i].GetComponentsInChildren<SpriteRenderer>(true);
                var visible=new List<SpriteRenderer>();
                foreach(var renderer in all)if(renderer.enabled)visible.Add(renderer);
                traitRenderers[i]=visible.ToArray();
                traitColors[i]=new Color[visible.Count];
                for(int j=0;j<visible.Count;j++)traitColors[i][j]=visible[j].color;
            }
            moteRoot=new GameObject("Creature motes").transform;
            moteRoot.SetParent(transform.parent,true);
        }

        static Transform Child(Transform parent,string name)
        {
            var child=new GameObject(name).transform;
            child.SetParent(parent,false);
            return child;
        }
        static SpriteRenderer Draw(Transform parent,string name,CreatureVisualArt.Part part,
            Vector2 position,Vector2 scale,Color color,int order,float angle=0)
        {
            var child=Child(parent,name);
            child.localPosition=position;
            child.localScale=new Vector3(scale.x,scale.y,1);
            child.localRotation=Quaternion.Euler(0,0,angle);
            var renderer=child.gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite=CreatureVisualArt.Get(part);
            renderer.color=color;
            renderer.sortingOrder=order;
            return renderer;
        }

        public void Refresh()
        {
            if(!ready || !traits)return;
            // A restore/remove during growth must not keep an old animation alive.
            if(transforming && applied && (newIndex<0 || !traits.HasTrait((TraitType)newIndex)))
            {transforming=false;applied=false;oldIndex=newIndex=-1;}
            SynchronizeEquipment();
            for(int i=0;i<4;i++)
            {
                bool growing=transforming && i==newIndex && traits.HasTrait((TraitType)i);
                SetTrait(i,growing?.06f:1,growing?0:1);
            }
        }

        void SynchronizeEquipment()
        {
            VisibleTraitMask=0;
            if(features==null || features.Length!=4)features=new GameObject[4];
            if(retiredRenderers!=null)foreach(var renderer in retiredRenderers)
                if(renderer)renderer.enabled=false;
            for(int i=0;i<4;i++)
            {
                // Ownership never depends on the mutable public Inspector reference array.
                if(!ownedRoots[i])continue;
                bool equipped=traits.HasTrait((TraitType)i);
                if(ownedRoots[i].gameObject.activeSelf!=equipped)ownedRoots[i].gameObject.SetActive(equipped);
                if(equipped)VisibleTraitMask|=1<<i;
                features[i]=ownedRoots[i].gameObject;
                if(traitRenderers[i]!=null)foreach(var renderer in traitRenderers[i])
                    if(renderer)renderer.enabled=equipped;
            }
        }

        // Called by the existing regrowth coroutine, without controlling its timing/state.
        public void BeginRegrowth(TraitDefinition oldTrait,TraitDefinition next)
        {
            if(!ready || !next)return;
            // Settle any earlier transition before beginning another; never construct art here.
            transforming=false;Refresh();
            transforming=true;applied=false;transformAge=0;
            oldIndex=oldTrait?(int)oldTrait.type:-1;newIndex=(int)next.type;
            Emit(4,CreatureVisualArt.Pale,.8f);
        }
        public void RegrowthApplied(bool changed)
        {
            if(!ready)return;
            if(!changed){ResetPresentation();return;}
            applied=true;transformAge=.28f;Pulse=.18f;
            SynchronizeEquipment();
            if(oldIndex>=0)Emit(5,TraitColor(oldIndex),1.2f,true);
            Emit(12,TraitColor(newIndex),1.4f);
        }

        void ResetPresentation()
        {
            transforming=false;applied=false;oldIndex=newIndex=-1;
            Pulse=squash=squashVelocity=0;
            body.localScale=bodyScale;body.localPosition=bodyPosition;body.localRotation=bodyRotation;
            lastVelocity=Vector2.zero;lastPosition=transform.position;lastGrounded=player.Grounded;
            glideOpen = 0;
            courierRig.Reset();
            ShowCostume(player.ActiveForm);
            courierRig.Animate(player, Vector2.zero, facing, 0, 0);
            PlaceShadow();
            Refresh();
            ClearMotes();
        }

        void LateUpdate()
        {
            if(!ready || !body || !physicsBody || !player || !traits)return;
            // Equipment is authoritative even when paused or a callback is interrupted.
            SynchronizeEquipment();
            float dt=Time.deltaTime;
            if(dt<=0)return;
            var gm=GameManager.I;
            int deaths=gm?gm.Deaths:0;
            if(deaths!=lastDeaths || (transform.position-lastPosition).sqrMagnitude>4)
            {lastDeaths=deaths;ResetPresentation();}
            Vector2 velocity=physicsBody.linearVelocity;
            bool grounded=player.Grounded;
            float travel=Mathf.Clamp(velocity.x/Mathf.Max(1,player.speed),-1,1);
            float intent=player.MoveInput;
            if(!player.Locked)
            {
                if(grounded && !lastGrounded && lastVelocity.y<-2)
                {squash=Mathf.Clamp(-lastVelocity.y*.017f,.08f,.22f);Emit(3,CreatureVisualArt.Roots,.4f);}
                if(velocity.y>2 && lastVelocity.y<=2 && (lastGrounded || player.InWater))
                {squash=.09f;Emit(2,CreatureVisualArt.Pale,.35f);}
                if(grounded && Mathf.Abs(lastVelocity.x)>.6f && Mathf.Abs(velocity.x)<.3f)
                    squash=Mathf.Max(squash,.055f);
                if(Mathf.Abs(intent)>.1f && Mathf.Sign(intent)!=facing)
                {facing=intent<0?-1:1;squash=Mathf.Max(squash,.07f);}
            }
            squash=Mathf.SmoothDamp(squash,0,ref squashVelocity,.10f,10,dt);
            float breathing=Mathf.Sin(Time.time*2.6f)*.016f;
            float air=grounded || player.IsClimbing?0:Mathf.Clamp(velocity.y*.011f,-.09f,.13f);
            float run=Mathf.Abs(travel)*.045f;
            float regrow=0;
            if(transforming)
            {
                transformAge+=dt;
                regrow=!applied?Mathf.SmoothStep(0,.19f,transformAge/.28f):
                    Mathf.Sin(Mathf.Clamp01((transformAge-.28f)/.58f)*Mathf.PI)*.12f;
                if(!applied && oldIndex>=0)
                {
                    float t=Mathf.SmoothStep(0,1,transformAge/.28f);
                    SetTrait(oldIndex,Mathf.Lerp(1,.20f,t),1-t*.85f);
                }
                if(applied && newIndex>=0)
                {
                    float t=Mathf.Clamp01((transformAge-.28f)/.52f);
                    float growth=1-Mathf.Pow(1-t,3);
                    SetTrait(newIndex,Mathf.Lerp(.06f,1,growth)+Mathf.Sin(t*Mathf.PI)*.06f,growth);
                }
                if(transformAge>.92f || (!applied && transformAge>1.2f))
                {transforming=false;Refresh();}
            }
            float spread = WindSpread(velocity);
            ShowCostume(player.ActiveForm);
            courierRig.Animate(player, velocity, facing, dt, spread);
            float flatten=squash+regrow+Pulse*.12f;
            var shape=new Vector3(1+breathing+run-air+flatten,
                1-breathing-run+air-flatten*.8f,1);
            float blend=1-Mathf.Exp(-dt*18);
            body.localScale=Vector3.Lerp(body.localScale,Vector3.Scale(bodyScale,shape),blend);
            float footOffset=grounded?(shape.y-1)*.46f*bodyScale.y:0;
            float bob=grounded?Mathf.Sin(Time.time*2.1f)*.009f:0;
            body.localPosition=bodyPosition+Vector3.up*(bob+footOffset+courierRig.Lift);
            body.localRotation=bodyRotation*Quaternion.Euler(0,0,courierRig.Tilt);
            PlaceShadow();
            Color light=new Color(.85f,1,.65f,.32f+regrow*2+Pulse);
            glow.color=light;
            glow.transform.localScale=new Vector3(.29f,.31f,1)*(1+regrow*2);
            Pulse=Mathf.MoveTowards(Pulse,0,dt*.7f);
            AnimateTraits(spread,dt);
            AnimateMotes(dt);
            lastGrounded=grounded;lastVelocity=velocity;lastPosition=transform.position;
        }

        void AnimateTraits(float spread,float dt)
        {
            for(int i=0;i<tendrils.Length;i++)if(tendrils[i])
            {
                int side=i<3?-1:1,k=i%3;
                float grip=Mathf.Sin(Time.time*(player.IsClimbing?11:4)+k*1.1f);
                tendrils[i].localRotation=Quaternion.Euler(0,0,side*(k*25-20)+grip*(player.IsClimbing?8:2.5f));
            }
            for(int i=0;i<frills.Length;i++)if(frills[i])
            {
                int side=i==0?-1:1;
                float wave=Mathf.Sin(Time.time*(player.InWater?5:2.8f)+i*.3f);
                frills[i].localScale=new Vector3(side*.46f,.48f*(1+wave*.045f),1);
                frills[i].localRotation=Quaternion.Euler(0,0,side*(5+wave*(player.InWater?5:2)));
            }
            glideOpen=Mathf.Lerp(glideOpen,spread,1-Mathf.Exp(-dt*10));
            for(int i=0;i<membranes.Length;i++)if(membranes[i])
            {
                int side=i==0?-1:1;
                membranes[i].localScale=new Vector3(side*Mathf.Lerp(.36f,.92f,glideOpen),
                    Mathf.Lerp(.52f,.74f,glideOpen),1);
                membranes[i].localRotation=Quaternion.Euler(0,0,side*Mathf.Lerp(64,5+Mathf.Sin(Time.time*4)*2,glideOpen));
            }
        }

        float WindSpread(Vector2 velocity)
        {
            if (player.Locked || player.Grounded || velocity.y >= 0 || player.ActiveForm != TraitType.Glide)
                return 0;
            bool holding = player.TestInput ? player.TestHold : Input.GetKey(KeyCode.Space);
            return holding ? 1 : .48f;
        }

        void ShowCostume(TraitType? form)
        {
            if (courierRig.SetCostume(form) && ready && form.HasValue)
            {
                Pulse = .18f;
                Emit(6,TraitColor((int)form.Value),.9f);
            }
        }

        void PlaceShadow()
        {
            // Project the shadow onto the same ground layer used by the controller.
            // The interpolation of the visible player also drives the shadow's X.
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 3.25f, 1 << 6);
            shadow.enabled = hit.collider != null;
            if (!shadow.enabled) return;
            float proximity = 1 - Mathf.InverseLerp(.50f, 3.25f, hit.distance);
            float width = Mathf.Lerp(.54f, 1.05f, proximity);
            var bounds = hit.collider.bounds;
            float left = Mathf.Max(hit.point.x - width * .5f, bounds.min.x);
            float right = Mathf.Min(hit.point.x + width * .5f, bounds.max.x);
            shadow.transform.position = new Vector3((left + right) * .5f, hit.point.y + .012f, transform.position.z);
            shadow.transform.localScale = new Vector3(right - left, .12f + .04f * proximity, 1);
            shadow.color = new Color(.025f, .075f, .095f, proximity * .78f);
        }
        void SetTrait(int index,float scale,float alpha)
        {
            if(index<0 || index>=4 || !ownedRoots[index])return;
            if(!traits.HasTrait((TraitType)index))
            {ownedRoots[index].gameObject.SetActive(false);return;}
            ownedRoots[index].localScale=Vector3.one*scale;
            var renderers=traitRenderers[index];
            if(renderers==null)return;
            for(int i=0;i<renderers.Length;i++)if(renderers[i])
            {var c=traitColors[index][i];c.a*=alpha;renderers[i].color=c;}
        }
        static Color TraitColor(int index)=>index==0?CreatureVisualArt.Roots:
            index==1?CreatureVisualArt.Gills:index==2?CreatureVisualArt.Shell:CreatureVisualArt.Glide;

        void Emit(int count,Color color,float force,bool flakes=false)
        {
            if(!moteRoot)return;
            for(int i=0;i<count && motes.Count<24;i++)
            {
                float angle=(float)random.NextDouble()*Mathf.PI*2;
                var direction=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                float size=flakes?.085f:.065f;
                var renderer=Draw(moteRoot,"Living mote",flakes?CreatureVisualArt.Part.Leaf:
                    CreatureVisualArt.Part.Mote,Vector2.zero,Vector2.one*size,color,24);
                renderer.transform.position=transform.position+(Vector3)direction*.28f;
                motes.Add(new Mote {transform=renderer.transform,renderer=renderer,
                    velocity=direction*force+Vector2.up*.2f,color=color,life=.5f+(float)random.NextDouble()*.35f,
                    size=size,spin=((float)random.NextDouble()-.5f)*110});
            }
        }
        void AnimateMotes(float dt)
        {
            for(int i=motes.Count-1;i>=0;i--)
            {
                var mote=motes[i];mote.age+=dt;
                if(!mote.transform || mote.age>=mote.life)
                {if(mote.transform)Destroy(mote.transform.gameObject);motes.RemoveAt(i);continue;}
                float remaining=1-mote.age/mote.life;
                mote.velocity*=Mathf.Exp(-dt*2);
                mote.transform.position+=(Vector3)mote.velocity*dt;
                mote.transform.Rotate(0,0,mote.spin*dt);
                mote.transform.localScale=Vector3.one*mote.size*Mathf.Sqrt(remaining);
                var c=mote.color;c.a*=remaining;mote.renderer.color=c;
            }
        }
        void ClearMotes()
        {
            foreach(var mote in motes)if(mote.transform)Destroy(mote.transform.gameObject);
            motes.Clear();
        }
    }
}
