using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace Regrow {
 // One deterministic level, shared by the playable scene and the editor bake command.
 public static class LevelFactory {
  public static Sprite Disc,Leaf,Square; public static TraitDefinition[] Definitions;
  static Transform root;static Font font;static StorybookAtmosphere atmosphere;
  static readonly Color mint=new Color(.65f,.96f,.75f), teal=new Color(.22f,.73f,.66f), gold=new Color(.94f,.73f,.41f), ink=new Color(.035f,.075f,.095f);
  public static void Create(){
   Random.InitState(1927);Physics2D.gravity=new Vector2(0,-9.81f);font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
   MakeArt();MakeTraits();root=new GameObject("REGROW • Living world").transform;atmosphere=root.gameObject.AddComponent<StorybookAtmosphere>();
   var gmObject=new GameObject("Game Manager");gmObject.SetActive(false);var gm=gmObject.AddComponent<GameManager>();
   gm.player=CreatePlayer();CreateCamera(gm.player);CreateUI(gm);
   RegionOne();RegionTwo();RegionThree(gm);
   gmObject.SetActive(true);
  }
  public static void MakeArt(){if(Disc)return;Disc=Shape("Soft circle",0);Leaf=Shape("Leaf",1);Square=Shape("Solid",2);}
  static Sprite Shape(string name,int shape){var t=new Texture2D(64,64,TextureFormat.RGBA32,false);t.name=name;t.filterMode=FilterMode.Bilinear;for(int y=0;y<64;y++)for(int x=0;x<64;x++){float u=(x-31.5f)/31.5f,v=(y-31.5f)/31.5f;float d=shape==0?Mathf.Sqrt(u*u+v*v):shape==1?Mathf.Abs(u)+v*v:0;float a=shape==2?1:Mathf.Clamp01((1-d)*20);t.SetPixel(x,y,new Color(1,1,1,a));}t.Apply();return Sprite.Create(t,new Rect(0,0,64,64),new Vector2(.5f,.5f),64);}
  public static void MakeTraits(){if(Definitions!=null&&Definitions.Length==4&&Definitions[0])return;Definitions=new TraitDefinition[4];string[] names={"Clinger","Gills","Shell","Glide Membrane"};string[] descriptions={"Living bark awakens your vine form.\nHold toward the wall or hold Space to climb.","Tidewater awakens your fin form.\nSwim faster and tap Space to rise.","Amber thorns awaken your shell form.\nStride safely and quickly through the brambles.","Wind silk awakens your wing form.\nJump into the current and hold Space to glide."};Color[] colors={mint,teal,gold,new Color(.83f,.73f,1)};for(int i=0;i<4;i++){var t=ScriptableObject.CreateInstance<TraitDefinition>();t.name=names[i];t.id=((TraitType)i).ToString().ToLowerInvariant();t.type=(TraitType)i;t.displayName=names[i];t.description=descriptions[i];t.color=colors[i];t.icon=i==2?Disc:Leaf;Definitions[i]=t;}}
  static GameObject Obj(string name,Vector2 pos){var go=new GameObject(name);go.transform.SetParent(root);go.transform.position=pos;return go;}
  public static GameObject Art(string name,Vector2 pos,Vector2 scale,Color color,Sprite sprite=null,int order=0,Transform parent=null){var go=Obj(name,pos);if(parent)go.transform.SetParent(parent,true);go.transform.localScale=new Vector3(scale.x,scale.y,1);var s=go.AddComponent<SpriteRenderer>();s.sprite=sprite?sprite:Square;s.color=color;s.sortingOrder=order;return go;}
  static GameObject Box(string name,Vector2 pos,Vector2 size,int layer,bool trigger=false){var go=Obj(name,pos);go.layer=layer;var c=go.AddComponent<BoxCollider2D>();c.size=size;c.isTrigger=trigger;return go;}
  static void Ground(float from,float to,float top){
   float center=(from+to)/2;bool withered=center>=286&&center<495;
   var go=Box("Rootstone",new Vector2(center,top-3),new Vector2(to-from,6),6);
   Color soil=withered?new Color(.27f,.20f,.23f):new Color(.15f,.30f,.29f);
   Color rim=withered?new Color(.52f,.40f,.32f):new Color(.39f,.60f,.47f);
   Art("Rootstone gradient",go.transform.position,new Vector2(to-from,6),soil,StorybookArt.Get(StorybookArt.Shape.Gradient),parent:go.transform);
   Art("Living edge",new Vector2(center,top-.08f),new Vector2(to-from,.16f),rim,parent:go.transform);
   // Keep the original random sequence and every original collider unchanged.
   for(float x=from+.4f;x<to;x+=Random.Range(1.4f,3.6f))Plant(new Vector2(x,top),Random.Range(.3f,.8f),withered?new Color(.48f,.35f,.30f):new Color(.27f,.48f,.39f));
   for(float x=from+.5f;x<to-.25f;x+=2.8f){
    Art("Scalloped moss",new Vector2(x,top-.10f),new Vector2(.90f,.27f),rim,Disc,1,go.transform);
    Art("Trailing root",new Vector2(x,top-.6f),new Vector2(.45f,1.4f),soil*1.25f,CreatureVisualArt.Get(CreatureVisualArt.Part.Root),1,go.transform);
    if(((int)(x*10))%3==0)Mushroom(new Vector2(x+.15f,top),withered?new Color(.63f,.44f,.44f):new Color(.55f,.75f,.67f),go.transform);
   }
  }
  static Transform Plant(Vector2 p,float h,Color c,bool blossom=false){
   var plant=Obj("Plant",p).transform;
   Art("Stem",p+Vector2.up*h*.5f,new Vector2(.065f,h),c,order:2,parent:plant);
   Art("Leaf",p+new Vector2(.18f,h*.65f),new Vector2(.5f,.17f),c,Leaf,2,plant).transform.rotation=Quaternion.Euler(0,0,25);
   Art("Leaf",p+new Vector2(-.14f,h*.4f),new Vector2(.4f,.15f),c,Leaf,2,plant).transform.rotation=Quaternion.Euler(0,0,-25);
   if(blossom){
    var flowerColor=((int)(p.x*5))%2==0?new Color(.98f,.76f,.65f):new Color(.82f,.76f,.98f);
    Art("Returning blossom",p+Vector2.up*h,new Vector2(.65f,.65f),flowerColor,StorybookArt.Get(StorybookArt.Shape.Flower),4,plant);
    Art("Golden pollen",p+Vector2.up*h,Vector2.one*.16f,new Color(1,.93f,.58f),Disc,5,plant);
    Art("Flower light",p+Vector2.up*h,Vector2.one*1.8f,new Color(.95f,.87f,.58f,.16f),CreatureVisualArt.Get(CreatureVisualArt.Part.Mote),1,plant);
   }
   return plant;
  }
  static void Mushroom(Vector2 p,Color color,Transform parent){
   Art("Mushroom stem",p+Vector2.up*.12f,new Vector2(.07f,.24f),color,order:2,parent:parent);
   Art("Mushroom cap",p+Vector2.up*.24f,new Vector2(.40f,.29f),color,StorybookArt.Get(StorybookArt.Shape.Mushroom),3,parent);
  }
  static void Sign(string words, Vector2 pos, float size = .24f, Color? color = null){
   var go=Obj(words,pos);
   var label=go.AddComponent<TextMesh>();
   label.font=font; label.text=words; label.fontSize=48; label.characterSize=size*.5f;
   label.anchor=TextAnchor.MiddleCenter; label.alignment=TextAlignment.Center; label.color=color??mint;
   var renderer=go.GetComponent<MeshRenderer>();
   renderer.sharedMaterial=font.material; renderer.sortingOrder=5;
   float width=renderer.bounds.size.x;
   if(width>6.8f)go.transform.localScale=Vector3.one*(6.8f/width);
  }
  static void JumpSeeds(float x, float ground){
   for(int i=0;i<5;i++){
    float t=i*.25f;
    Vector2 p=new Vector2(x-1+t*2,ground+.7f+Mathf.Sin(t*Mathf.PI)*.65f);
    Art("Jump trail pollen",p,Vector2.one*.12f,new Color(1,.89f,.58f,.85f),Disc,3);
   }
  }
  static void WindSilk(){
   var current=Box("Wind silk",new Vector2(505,11),new Vector2(30,30),WindCurrent.Layer,true);
   current.AddComponent<WindCurrent>();
   var silk=new Color(.82f,.72f,.99f,.70f);
   for(int i=0;i<8;i++){
    float x=490.5f+i*3.9f;
    float y=Mathf.Lerp(15.0f,1.8f,i/7f)+Mathf.Sin(i*.8f)*.35f;
    for(int j=0;j<6;j++){
     float t=j/5f;
     var p=new Vector2(x+t*1.65f,y+Mathf.Sin(t*Mathf.PI)*.24f);
     var ribbon=Art("Wind silk ribbon",p,new Vector2(.55f,.065f),silk,Leaf,2);
     ribbon.transform.rotation=Quaternion.Euler(0,0,Mathf.Cos(t*Mathf.PI)*22);
    }
    Art("Wind seed",new Vector2(x+.22f,y+.33f),new Vector2(.20f,.12f),silk,Disc,2);
   }
  }
  static void Backdrop(float from,float to,Color color){
   Art("Deep atmosphere",new Vector2((from+to)/2,12),new Vector2(to-from,65),color*2.2f,StorybookArt.Get(StorybookArt.Shape.Gradient),-20);
   for(float x=from;x<to;x+=7){
    Art("Distant roots",new Vector2(x,5),new Vector2(Random.Range(1,3),Random.Range(14,35)),new Color(color.r+.025f,color.g+.045f,color.b+.04f),Leaf,-15);
    for(int i=0;i<4;i++)atmosphere.Register(Art("Drifting light",new Vector2(x+Random.Range(0f,7f),Random.Range(-1f,25f)),Vector2.one*Random.Range(.12f,.25f),new Color(.70f,.92f,.77f,.46f),CreatureVisualArt.Get(CreatureVisualArt.Part.Mote),-9));
   }
   bool dry=from>=286&&from<495;
   Color foliage=dry?new Color(.38f,.27f,.32f,.7f):new Color(.10f,.29f,.28f,.65f);
   for(float x=from+3;x<to;x+=11){
    float y=from<62?7:19;
    Art("Far canopy",new Vector2(x,y+8),new Vector2(14,7),foliage,Leaf,-17).transform.rotation=Quaternion.Euler(0,0,Mathf.Sin(x)*15);
    Art("Twisting silhouette",new Vector2(x,y-1),new Vector2(5,16),foliage,CreatureVisualArt.Get(CreatureVisualArt.Part.Root),-13).transform.rotation=Quaternion.Euler(0,0,Mathf.Sin(x*.3f)*25);
    Art("Gentle mist",new Vector2(x,y),new Vector2(18,8),new Color(dry?.65f:.34f,dry?.43f:.74f,dry?.51f:.70f,.08f),CreatureVisualArt.Get(CreatureVisualArt.Part.Mote),-10);
   }
  }
  static PlayerController CreatePlayer(){
   var go=Obj("Player",new Vector2(2,.7f));go.SetActive(false);go.layer=10;
   var rb=go.AddComponent<Rigidbody2D>();rb.gravityScale=3;rb.freezeRotation=true;rb.interpolation=RigidbodyInterpolation2D.Interpolate;rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;var mat=new PhysicsMaterial2D("Frictionless"){friction=0,bounciness=0};rb.sharedMaterial=mat;
   var capsule=go.AddComponent<CapsuleCollider2D>();capsule.size=new Vector2(.8f,1);go.AddComponent<TraitManager>();var p=go.AddComponent<PlayerController>();
   var body=new GameObject("Breathing body").transform;body.SetParent(go.transform,false);
   Art("Organism",go.transform.position,new Vector2(.95f,1.03f),mint,Disc,10,body);
   Art("Heart",(Vector2)go.transform.position+new Vector2(-.12f,-.13f),new Vector2(.36f,.4f),new Color(.38f,.75f,.51f),Disc,11,body);
   for(int i=0;i<2;i++)Art("Eye",(Vector2)go.transform.position+new Vector2(.02f+i*.26f,.15f),new Vector2(.08f,.12f),ink,Disc,15,body);
   var visuals=go.AddComponent<PlayerTraitVisuals>();visuals.body=body;visuals.features=new GameObject[4];
   for(int t=0;t<4;t++){var feature=new GameObject(((TraitType)t).ToString());feature.transform.SetParent(body,false);visuals.features[t]=feature;for(int side=-1;side<=1;side+=2){if(t==0){for(int k=0;k<3;k++)Art("Tendril",(Vector2)go.transform.position+new Vector2(side*(.42f+k*.035f),-.26f+k*.2f),new Vector2(.35f,.07f),mint,Leaf,9,feature.transform).transform.rotation=Quaternion.Euler(0,0,side*(25-k*20));}if(t==1)Art("Fin",(Vector2)go.transform.position+new Vector2(side*.48f,-.12f),new Vector2(.4f,.5f),teal,Leaf,12,feature.transform);if(t==2){for(int k=0;k<3;k++)Art("Plate",(Vector2)go.transform.position+new Vector2(side*.32f,-.3f+k*.27f),new Vector2(.32f,.27f),gold,Disc,13,feature.transform);}if(t==3)Art("Membrane",(Vector2)go.transform.position+new Vector2(side*.72f,.28f),new Vector2(1.2f,.45f),Definitions[3].color,Leaf,9,feature.transform).transform.rotation=Quaternion.Euler(0,0,side*20);}}
   go.SetActive(true);return p;
  }
  static void CreateCamera(PlayerController player){var go=Obj("Main Camera",new Vector2(7,3));go.tag="MainCamera";go.transform.position=new Vector3(7,3,-10);var camera=go.AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=6.5f;camera.backgroundColor=ink;camera.clearFlags=CameraClearFlags.SolidColor;go.AddComponent<AudioListener>();go.AddComponent<CameraFollow>().target=player.transform;}
  static void Node(float x,float y,int index,string hint){
   var go=Obj("RegrowthNode • "+Definitions[index].displayName,new Vector2(x,y));var n=go.AddComponent<RegrowthNode>();n.trait=Definitions[index];n.guidance=hint;
   Art("Living stalk",new Vector2(x,y-.1f),new Vector2(.25f,1.4f),teal,CreatureVisualArt.Get(CreatureVisualArt.Part.Root),3,go.transform);
   Art("Flower stem",new Vector2(x,y+.12f),new Vector2(.12f,.96f),teal,Leaf,3,go.transform);
   n.flower=Art("Regrowth flower",new Vector2(x,y+.6f),Vector2.one*1.35f,Definitions[index].color,StorybookArt.Get(StorybookArt.Shape.Flower),4,go.transform).transform;
   Art("Seed heart",new Vector2(x,y+.6f),Vector2.one*.38f,new Color(.94f,1,.85f),Disc,5,n.flower);
   Art("Adaptation sigil",new Vector2(x,y+.6f),Vector2.one*.36f,Color.white,StorybookArt.TraitIcon(n.trait.type),6,n.flower);
   Art("Soft regrowth glow",new Vector2(x,y+.6f),Vector2.one*3.6f,new Color(n.trait.color.r,n.trait.color.g,n.trait.color.b,.30f),CreatureVisualArt.Get(CreatureVisualArt.Part.Mote),2,go.transform);
   for(int i=0;i<3;i++)atmosphere.Register(Art("Seedlight",new Vector2(x-.55f+i*.55f,y+1.3f+i*.12f),Vector2.one*.10f,new Color(.96f,1,.74f,.7f),CreatureVisualArt.Get(CreatureVisualArt.Part.Mote),7,go.transform));
   Sign(n.trait.displayName,new Vector2(x,y+2.3f),.20f,n.trait.color);
  }
  static void Check(float x,float y){var go=Box("Checkpoint",new Vector2(x,y),new Vector2(1.5f,3),11,true);var c=go.AddComponent<Checkpoint>();c.spawn=new Vector2(x,y);Art("Root memory",new Vector2(x,y-.4f),new Vector2(.4f,.4f),mint,Disc,3);}
  static void RegionOne(){
   Backdrop(-15,62,new Color(.04f,.11f,.13f));Ground(-8,7,0);Ground(8.5f,16,0);Ground(17.5f,30,0);Ground(30,62,14);
   // One tall wall: climb by holding right against its living surface.
   var wall=Box("Climbable living wall",new Vector2(29.35f,7),new Vector2(.6f,14),7,true);wall.AddComponent<ClimbableSurface>();
   Box("Wall collision",new Vector2(30.2f,7),new Vector2(.4f,14),6);
   for(float y=.3f;y<14;y+=.55f)Art("Adhesive ridges",new Vector2(29.85f,y),new Vector2(.3f,.14f),mint,Leaf,2);
   Node(24,.7f,0,"Take Clinger, then touch the bright green bark on your right.");Check(36,14.7f);
   Node(54,14.7f,1,"The blue water ahead is deep. Your second adaptation fits beside Clinger.");
   Sign("REGROW",new Vector2(3.5f,3.6f),.32f);
   JumpSeeds(7.7f,0);JumpSeeds(16.7f,0);
   for(float y=.6f;y<14;y+=2.4f){
    var grain=Art("Bark grain",new Vector2(30.3f,y),new Vector2(.50f,2.6f),new Color(.48f,.75f,.50f),CreatureVisualArt.Get(CreatureVisualArt.Part.Root),1);
    grain.transform.rotation=Quaternion.Euler(0,0,5);
   }
   Sign("Living bark\nHold right to climb",new Vector2(26.8f,6.5f),.22f);
  }
  static void RegionTwo(){
   Backdrop(62,286,new Color(.025f,.10f,.16f));Ground(62,232,8);Ground(232,239,10);Ground(239,246,12);Ground(246,286,14);
   TideChannel(62,140);
   TideChannel(145.8f,153.75f);
   TideChannel(158.25f,250);
   for(float x=68;x<230;x+=14){Plant(new Vector2(x,8),Random.Range(2,4),new Color(.14f,.52f,.53f));for(int j=0;j<4;j++)atmosphere.Register(Art("Rising bubbles",new Vector2(x+j*.7f,10+j*1.2f),Vector2.one*.18f,new Color(.67f,.95f,.93f,.48f),StorybookArt.Get(StorybookArt.Shape.Bubble),5),true);}
   for(float x=86;x<223;x+=23){Ground(x,x+3,9.4f);Ground(x+3,x+6,10.8f);}
   WillowWeir();
   Check(164,8.7f);
   Check(263,14.7f);Node(274,14.7f,2,"Shell opens the thorn path. Either old adaptation can be released.\nKeep Clinger if you want to explore the high vine trail.");
   for(float x=72;x<245;x+=13){
    if(x>=140 && x<=158.25f)continue;
    Art("Floating leaf",new Vector2(x,18.03f),new Vector2(1.05f,.20f),new Color(.36f,.70f,.58f),Leaf,6);
    Art("Underwater light",new Vector2(x,9.2f),Vector2.one*3,new Color(.28f,.90f,.84f,.17f),CreatureVisualArt.Get(CreatureVisualArt.Part.Mote),3);
   }
   Sign("Tidewater",new Vector2(64,19.2f),.26f,teal);
   Sign("Tap Space to swim",new Vector2(83,12.1f),.21f);
   Sign("Swim up the steps",new Vector2(230,12),.21f);
  }
  static void TideChannel(float from,float to){
   float width=to-from;
   Vector2 center=new Vector2((from+to)*.5f,13);
   var water=Box("Deep water",center,new Vector2(width,10),8,true);
   water.AddComponent<WaterZone>();
   Art("Flood",center,new Vector2(width,10),new Color(.13f,.53f,.60f,.34f),StorybookArt.Get(StorybookArt.Shape.Gradient),4);
   Art("Surface",new Vector2(center.x,18),new Vector2(width,.08f),new Color(.45f,.87f,.79f,.65f),order:5);
  }
  static void WillowWeir(){
   // The two end trunks meet the riverbed. The middle perch leaves a single
   // connected catch pool, so either missed jump leads back to the same vine.
   var bark=WillowBark();
   WeirPerch(140,145.8f,22,8,bark);
   WeirPerch(147.65f,151.85f,22.45f,21.82f,StorybookArt.Get(StorybookArt.Shape.Gradient));
   WeirPerch(153.75f,158.25f,22.75f,8,bark);
   WeirVine(140,-1,13,22);
   WeirVine(145.8f,1,13,22);
   JumpSeeds(146.725f,22);
   JumpSeeds(152.8f,22.45f);
   Check(142.6f,22.7f);
   Sign("Swim up to the vine",new Vector2(136.1f,13.25f),.21f);
   Sign("Willow Weir",new Vector2(142.6f,24.2f),.24f,gold);
   Sign("Retry vine  <",new Vector2(149.15f,16.5f),.19f);

   // Stagger silhouettes and isolate the gold landing edges against the mist.
   var rootSprite=CreatureVisualArt.Get(CreatureVisualArt.Part.Root);
   var glowSprite=CreatureVisualArt.Get(CreatureVisualArt.Part.Mote);
   for(int i=0;i<4;i++){
    var arch=Art("Distant willow",new Vector2(136+i*7.7f,19.8f),new Vector2(6.8f,14),new Color(.19f,.38f,.37f,.74f),rootSprite,-12);
    arch.transform.rotation=Quaternion.Euler(0,0,(i%2==0?1:-1)*25f);
   }
   Art("Water reflected light",new Vector2(149.7f,19),new Vector2(11,8),new Color(.42f,.93f,.86f,.23f),glowSprite,-8);
   for(int i=0;i<3;i++){
    var rootTip=Art("Hanging willow roots",new Vector2(148.2f+i*1.25f,21.45f),new Vector2(.42f,.97f),new Color(.31f,.47f,.35f),rootSprite,2);
    rootTip.transform.rotation=Quaternion.Euler(0,0,12-i*12);
   }
   for(int i=0;i<3;i++){
    var pos=new Vector2(159.1f+i*.45f,18.15f+i*.13f);
    Art("Dive ripples",pos,new Vector2(.65f,.09f),new Color(.74f,1,.93f,.79f),Leaf,6);
   }
  }
  static Sprite willowBark;
  static Sprite WillowBark(){
   if(willowBark)return willowBark;
   const int width=144,height=288;
   var pixels=new Color32[width*height];
   var shadow=new Color(.18f,.16f,.21f);
   var wood=new Color(.44f,.29f,.25f);
   var amber=new Color(.65f,.45f,.32f);
   for(int y=0;y<height;y++){
    float v=(y+.5f)/height;
    for(int x=0;x<width;x++){
     float u=(x+.5f)/width;
     // Grain bends around a knot near the crown, where the camera sees the bark up close.
     float dx=(u-.37f)/.116f,dy=(v-.865f)/.058f;
     float knot=Mathf.Sqrt(dx*dx+dy*dy);
     float curve=u*10.5f+Mathf.Sin(v*17+u*8)*.18f+Mathf.Sin(v*9-u*13)*.23f;
     curve+=dx*.85f*Mathf.Exp(-.47f*knot*knot);
     float band=Mathf.Sin(curve*Mathf.PI*2f);
     float groove=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.71f,.97f,band));
     float flank=Mathf.Pow(Mathf.Clamp01(1-Mathf.Abs(u-.40f)*1.55f),.70f);
     float light=flank*(.25f+.75f*v);
     Color shade=Color.Lerp(shadow,wood,.17f+light*.80f);
     shade=Color.Lerp(shade,amber,light*Mathf.Clamp01(-band)*.45f);
     shade=Color.Lerp(shade,shadow,groove*.75f);
     if(knot<1.55f){
      float ring=.5f+.5f*Mathf.Cos(knot*13f);
      Color knotColor=Color.Lerp(shadow,amber,.13f+ring*.54f);
      shade=Color.Lerp(shade,knotColor,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.7f,1.55f,knot)));
     }
     pixels[y*width+x]=shade;
    }
   }
   var texture=new Texture2D(width,height,TextureFormat.RGBA32,false){name="Willow bark",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave};
   texture.SetPixels32(pixels);
   texture.Apply(false,true);
   willowBark=Sprite.Create(texture,new Rect(0,0,width,height),Vector2.one*.5f,width);
   willowBark.name="Willow bark";
   return willowBark;
  }
  static void WeirPerch(float from,float to,float top,float bottom,Sprite face){
   float width=to-from;
   float height=top-bottom;
   Vector2 center=new Vector2((from+to)*.5f,(top+bottom)*.5f);
   var trunk=Box("Willow crossing",center,new Vector2(width,height),6);
   var gradient=StorybookArt.Get(StorybookArt.Shape.Gradient);
   var panel=Art("Deep bark",center,new Vector2(width/face.bounds.size.x,height/face.bounds.size.y),
    height>1?Color.white:new Color(.44f,.30f,.24f),face,4,trunk.transform);
   panel.GetComponent<SpriteRenderer>().flipX=from>150;
   Art("Ochre cut edge",new Vector2(center.x,top-.18f),new Vector2(width,.31f),new Color(.78f,.57f,.36f),gradient,6,trunk.transform);
   Art("Willow moss",new Vector2(center.x,top-.035f),new Vector2(width,.09f),new Color(.89f,.94f,.64f),order:7,parent:trunk.transform);
   for(float x=from+.40f;x<to-.25f;x+=.79f){
    float droop=.16f+.12f*Mathf.Sin(x*5);
    Art("Willow lichen",new Vector2(x,top-.11f),new Vector2(.76f,droop+.08f),new Color(.52f,.68f,.42f),Leaf,7,trunk.transform);
    var fern=Art("Fern tip",new Vector2(x+.12f,top+.04f),new Vector2(.23f,.08f),new Color(.80f,.86f,.54f),Leaf,7,trunk.transform);
    fern.transform.rotation=Quaternion.Euler(0,0,38);
   }
  }
  static void WeirVine(float face,int side,float bottom,float top){
   float height=top-bottom;
   Vector2 center=new Vector2(face+side*.11f,(top+bottom)*.5f);
   var vine=Box("Willow climbing vine",center,new Vector2(.26f,height),7,true);
   vine.AddComponent<ClimbableSurface>();
   Art("Vine stem",center,new Vector2(.12f,height),new Color(.28f,.73f,.52f),order:6,parent:vine.transform);
   for(float y=bottom+.18f;y<top;y+=.72f){
    var leaf=Art("Climbing leaves",new Vector2(face+side*.18f,y),new Vector2(.53f,.22f),mint,Leaf,7,vine.transform);
    leaf.transform.rotation=Quaternion.Euler(0,0,side*32);
   }
  }
  static void RegionThree(GameManager gm){
   Backdrop(286,495,new Color(.14f,.10f,.12f));Backdrop(495,555,new Color(.10f,.19f,.16f));Ground(286,495,14);
   // Tall thorn volume cannot be bypassed with an ordinary jump.
   var hazard=Box("Thorn field",new Vector2(377,16),new Vector2(172,4),9,true);hazard.AddComponent<Hazard>();
   for(float x=291;x<463;x+=.9f){Art("Thorn",new Vector2(x,14.4f),new Vector2(.55f,.85f),gold,Leaf,3).transform.rotation=Quaternion.Euler(0,0,Random.Range(-25,25));if(((int)x)%4==0)Art("Thorn canopy",new Vector2(x,17.3f),new Vector2(.25f,2),new Color(.6f,.38f,.26f),Leaf,1);}
   for(float x=305;x<451;x+=19)Ground(x,x+3,15.25f);
   // A short optional detour. Thin colliders leave the original Shell route clear below.
   var vine=Box("Optional living vine",new Vector2(332.8f,17),new Vector2(.7f,6.8f),7,true);vine.AddComponent<ClimbableSurface>();
   Art("Living vine stem",new Vector2(332.8f,17),new Vector2(.10f,6.8f),mint,order:3);
   Art("Canopy vine",new Vector2(332.8f,17),new Vector2(.65f,6.8f),mint,CreatureVisualArt.Get(CreatureVisualArt.Part.Root),3);
   for(float y=14.2f;y<20.3f;y+=.65f)Art("Clinging leaves",new Vector2(332.8f,y),new Vector2(.55f,.23f),mint,Leaf,4).transform.rotation=Quaternion.Euler(0,0,(int)(y*10)%2==0?25:-25);
   CanopyPlatform(334,339,20);CanopyPlatform(340.5f,346,21);CanopyPlatform(348,354,20.5f);
   Sign("Climb the vine\nor follow the thorns",new Vector2(329,18.8f),.18f,mint);
   for(float x=298;x<460;x+=10){
    Art("Twisted bramble",new Vector2(x,15.7f),new Vector2(1.8f,3.1f),new Color(.60f,.40f,.32f,.72f),CreatureVisualArt.Get(CreatureVisualArt.Part.Root),2);
    Art("Withered flower",new Vector2(x+1,14.7f),Vector2.one*.35f,new Color(.65f,.47f,.53f),StorybookArt.Get(StorybookArt.Shape.Flower),3);
   }
   Check(374,14.7f);
   Check(471,14.7f);Node(480,14.7f,3,"The flood and thorns are behind you. Release either old adaptation.\nRun to the edge, jump, then hold Space as you fall.");
   Sign("Amber thorns",new Vector2(291,17),.24f,gold);
   WindSilk();
   Sign("Wind silk\nJump at the lip, hold Space",new Vector2(492,17.5f),.20f,Definitions[3].color);
   Ground(519,550,0);Check(522,.7f);var ending=Box("Ending meadow",new Vector2(531,1),new Vector2(3,4),11,true);ending.AddComponent<EndingTrigger>();
   atmosphere.meadowLight=Art("Returning sunlight",new Vector2(534,5),new Vector2(35,20),new Color(1,.83f,.48f,.06f),CreatureVisualArt.Get(CreatureVisualArt.Part.Mote),-8).GetComponent<SpriteRenderer>();
   Sign("The meadow wakes",new Vector2(532,4),.24f);
   var plants=new List<Transform>();for(int i=0;i<16;i++){var p=Plant(new Vector2(525+i*1.2f,0),Random.Range(.8f,2.3f),i%2==0?mint:teal,true);p.gameObject.SetActive(false);plants.Add(p);}gm.endingPlants=plants.ToArray();
   Box("World left boundary",new Vector2(-8,10),new Vector2(1,50),6);Box("World right boundary",new Vector2(551,10),new Vector2(1,50),6);
  }
  static void CanopyPlatform(float from,float to,float top){
   var go=Box("Optional canopy perch",new Vector2((from+to)/2,top-.15f),new Vector2(to-from,.3f),6);
   Art("Living branch",go.transform.position,new Vector2(to-from,.35f),new Color(.37f,.49f,.35f),Leaf,2,go.transform);
   for(float x=from+.4f;x<to;x+=1.2f){
    Art("Perch moss",new Vector2(x,top-.10f),new Vector2(1.1f,.28f),mint,Leaf,3,go.transform);
    Mushroom(new Vector2(x,top),new Color(.84f,.73f,.94f),go.transform);
   }
  }
  static RectTransform Rect(string name,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size){var go=new GameObject(name,typeof(RectTransform));var r=go.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=anchor;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;}
  static Text Label(string name,Transform parent,string words,Vector2 pos,Vector2 size,int fontSize,Color color,TextAnchor alignment=TextAnchor.MiddleCenter){var r=Rect(name,parent,new Vector2(.5f,.5f),pos,size);var t=r.gameObject.AddComponent<Text>();t.font=font;t.text=words;t.fontSize=fontSize;t.color=color;t.alignment=alignment;t.raycastTarget=false;return t;}
  static Image Panel(string name,Transform parent,Vector2 pos,Vector2 size,Color color){var r=Rect(name,parent,new Vector2(.5f,.5f),pos,size);var i=r.gameObject.AddComponent<Image>();i.sprite=StorybookArt.Get(StorybookArt.Shape.Panel);i.type=Image.Type.Sliced;i.color=color;return i;}
  static Image Icon(string name,Transform parent,Vector2 pos,float size){var image=Panel(name,parent,pos,Vector2.one*size,Color.white);image.type=Image.Type.Simple;image.preserveAspect=true;image.raycastTarget=false;return image;}
  static void Ornament(Transform parent,Vector2 pos){
   for(int side=-1;side<=1;side+=2){var leaf=Icon("Leaf ornament",parent,pos+Vector2.right*side*15,38);leaf.sprite=Leaf;leaf.color=new Color(.49f,.76f,.59f,.60f);leaf.transform.localRotation=Quaternion.Euler(0,0,side*35);}
  }
  static Button Button(string name,Transform parent,string words,Vector2 pos,Vector2 size){var image=Panel(name,parent,pos,size,new Color(.13f,.25f,.25f));var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;var colors=button.colors;colors.highlightedColor=mint;colors.pressedColor=teal;button.colors=colors;Label("Label",image.transform,words,Vector2.zero,size,17,mint);return button;}
  static void CreateUI(GameManager gm){
   var canvasGO=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvasGO.SetActive(false);var canvas=canvasGO.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scaler=canvasGO.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
   var events=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
   var hud=canvasGO.AddComponent<TraitHUD>();gm.hud=hud;
   var top=Panel("Header",canvasGO.transform,new Vector2(0,305),new Vector2(1232,86),new Color(.045f,.11f,.12f,.88f));
   var frame=Panel("Warden portrait frame",top.transform,new Vector2(-555,0),new Vector2(96,82),new Color(.15f,.24f,.23f,.96f));
   frame.raycastTarget=false;
   hud.portrait=Rect("Warden portrait",frame.transform,Vector2.one*.5f,Vector2.zero,new Vector2(84,80)).gameObject.AddComponent<RawImage>();
   hud.portrait.raycastTarget=false;
   Label("Brand",top.transform,"REGROW",new Vector2(-420,0),new Vector2(144,55),26,mint);
   hud.region=Label("Region",top.transform,"",new Vector2(-105,13),new Vector2(435,32),20,new Color(.81f,.88f,.80f));
   hud.form=Label("Material form",top.transform,"",new Vector2(-105,-16),new Vector2(450,25),17,mint);
   hud.slots=Label("Trait slots",top.transform,"",new Vector2(458,0),new Vector2(280,65),17,mint);
   hud.icons=new[]{Icon("First adaptation",top.transform,new Vector2(263,0),38),Icon("Second adaptation",top.transform,new Vector2(307,0),38)};
   var footer=Panel("Controls placard",canvasGO.transform,new Vector2(0,-328),new Vector2(1040,38),new Color(.045f,.10f,.12f,.72f));footer.raycastTarget=false;
   hud.controls=Label("Controls",footer.transform,"A / D  Move     Space  Jump / swim / glide     E  Regrow     Esc  Pause",Vector2.zero,new Vector2(1000,34),15,new Color(.75f,.86f,.79f));
   hud.notice=Label("Notice",canvasGO.transform,"",new Vector2(0,-280),new Vector2(1140,45),18,mint);
   var ui=canvasGO.AddComponent<RegrowthUI>();gm.ui=ui;
   ui.promptBackdrop=Panel("Regrowth invitation",canvasGO.transform,new Vector2(0,-215),new Vector2(580,74),new Color(.045f,.11f,.12f,.87f));ui.promptBackdrop.raycastTarget=false;ui.promptBackdrop.enabled=false;
   ui.promptText=Label("Interaction",ui.promptBackdrop.transform,"",Vector2.zero,new Vector2(548,68),20,mint);
   var modal=Panel("Regrowth panel",canvasGO.transform,Vector2.zero,new Vector2(840,540),new Color(.045f,.11f,.12f,.98f));ui.panel=modal.gameObject;
   Ornament(modal.transform,new Vector2(-345,211));Ornament(modal.transform,new Vector2(345,211));
   Label("Eyebrow",modal.transform,"A seed of possibility",new Vector2(0,220),new Vector2(560,32),17,teal);
   ui.newIcon=Icon("New adaptation icon",modal.transform,new Vector2(-270,151),57);
   ui.title=Label("Trait name",modal.transform,"",new Vector2(25,151),new Vector2(530,60),36,mint);
   ui.description=Label("Description",modal.transform,"",new Vector2(0,48),new Vector2(736,136),19,mint);
   ui.choiceText=Label("Choice",modal.transform,"",new Vector2(0,-69),new Vector2(750,60),17,gold);
   ui.grow=Button("Regrow",modal.transform,"Let it grow",new Vector2(0,-151),new Vector2(430,52));ui.first=Button("Sacrifice first",modal.transform,"",new Vector2(-192,-151),new Vector2(368,52));ui.second=Button("Sacrifice second",modal.transform,"",new Vector2(192,-151),new Vector2(368,52));ui.close=Button("Close",modal.transform,"Not yet  /  Esc",new Vector2(0,-227),new Vector2(230,38));
   ui.firstIcon=Icon("Release icon",ui.first.transform,new Vector2(-151,0),30);ui.secondIcon=Icon("Release icon",ui.second.transform,new Vector2(-151,0),30);
   foreach(var choice in new[]{ui.first,ui.second}){var label=choice.GetComponentInChildren<Text>();label.rectTransform.anchoredPosition=new Vector2(18,0);label.rectTransform.sizeDelta=new Vector2(296,48);label.fontSize=16;}
   var end=canvasGO.AddComponent<EndScreen>();gm.end=end;var endPanel=Panel("End and pause",canvasGO.transform,Vector2.zero,new Vector2(950,460),new Color(.025f,.06f,.075f,.99f));end.panel=endPanel.gameObject;end.heading=Label("Title",endPanel.transform,"REGROWTH",new Vector2(0,121),new Vector2(850,80),58,mint);end.subtitle=Label("Meaning",endPanel.transform,"",new Vector2(0,32),new Vector2(850,70),21,mint);end.restart=Button("Restart",endPanel.transform,"RESTART",new Vector2(-147,-71),new Vector2(260,50));end.quit=Button("Quit",endPanel.transform,"QUIT",new Vector2(147,-71),new Vector2(260,50));end.resume=Button("Resume",endPanel.transform,"RESUME",new Vector2(0,-147),new Vector2(260,45));
   Ornament(endPanel.transform,new Vector2(-395,145));Ornament(endPanel.transform,new Vector2(395,145));
   atmosphere.transformationVignette=Panel("Gentle regrowth light",canvasGO.transform,Vector2.zero,Vector2.zero,Color.clear);var vignette=atmosphere.transformationVignette;
   vignette.sprite=StorybookArt.Get(StorybookArt.Shape.Vignette);vignette.type=Image.Type.Simple;vignette.raycastTarget=false;vignette.rectTransform.anchorMin=Vector2.zero;vignette.rectTransform.anchorMax=Vector2.one;vignette.rectTransform.offsetMin=vignette.rectTransform.offsetMax=Vector2.zero;
   gm.flash=Panel("Respawn flash",canvasGO.transform,Vector2.zero,new Vector2(4000,3000),Color.clear);gm.flash.raycastTarget=false;
   // These are disabled before the first frame; Awake connects buttons when first shown.
   ui.panel.SetActive(false);end.panel.SetActive(false);canvasGO.SetActive(true);
  }
 }
}
