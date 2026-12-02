using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Regrow {
 // One bounded animation list for ambient art. No colliders, gameplay or postprocessing.
 public class StorybookAtmosphere:MonoBehaviour {
  public Image transformationVignette;
  public SpriteRenderer meadowLight;
  sealed class Drift {public Transform target;public Vector3 home;public SpriteRenderer renderer;public Color color;public float phase;public bool bubble;}
  readonly List<Drift> drifting=new List<Drift>();
  PlayerTraitVisuals creature;
  Camera sceneCamera;
  Sprite forest, witheredForest;
  readonly SpriteRenderer[] forestPanels = new SpriteRenderer[3];
  readonly SpriteRenderer[] witheredPanels = new SpriteRenderer[3];
  float warmth;
  void Start(){
   sceneCamera = Camera.main;
   if (!sceneCamera) return;
   forest = LoadPainting("FloodedForest");
   witheredForest = LoadPainting("WitheredForest");
   if (!forest) return;
   for (int i = 0; i < forestPanels.Length; i++) {
    forestPanels[i] = CreatePanel(forest, -15);
    if (witheredForest) witheredPanels[i] = CreatePanel(witheredForest, -14);
   }
  }
  Sprite LoadPainting(string path){
   var painting = Resources.Load<Texture2D>(path);
   if (!painting) return null;
   var sprite = Sprite.Create(painting, new Rect(0, 0, painting.width, painting.height),
    Vector2.one * .5f, painting.height, 0, SpriteMeshType.FullRect);
   sprite.name = path;
   return sprite;
  }
  SpriteRenderer CreatePanel(Sprite painting, int order){
   var panel = new GameObject(painting.name);
   panel.transform.SetParent(sceneCamera.transform, false);
   var renderer = panel.AddComponent<SpriteRenderer>();
   renderer.sprite = painting;
   renderer.sortingOrder = order;
   return renderer;
  }
  void UpdateTreeline(){
   if (!forest || !sceneCamera) return;
   Vector3 cameraPosition = sceneCamera.transform.position;
   float height = sceneCamera.orthographicSize * 3f;
   float width = height * forest.bounds.size.x;
   // Always cover ultrawide windows, including at the seam between two panels.
   width = Mathf.Max(width, sceneCamera.orthographicSize * sceneCamera.aspect * 2);
   float distance = cameraPosition.x * .23f;
   int center = Mathf.RoundToInt(distance / width);
   float verticalOffset = Mathf.Clamp((10 - cameraPosition.y) * .16f, -2.2f, 2.2f);
   Color green = new Color(.72f, .86f, .77f, .84f);
   Color water = new Color(.57f, .76f, .85f, .81f);
   Color sun = new Color(.98f, .92f, .74f, .86f);
   Color tint = Color.Lerp(green, water, Mathf.InverseLerp(54, 72, cameraPosition.x));
   float meadow = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(494, 527, cameraPosition.x));
   float dryness = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(268, 291, cameraPosition.x)) * (1 - meadow);
   tint = Color.Lerp(tint, sun, meadow);
   Color amber = new Color(.82f, .78f, .81f, dryness * .92f);
   for (int i = 0; i < forestPanels.Length; i++) {
    int index = center + i - 1;
    var panel = forestPanels[i];
    var position = new Vector3(index * width - distance, verticalOffset, 9);
    PlacePanel(panel, index, width, height, position, tint);
    if (witheredPanels[i]) {
     witheredPanels[i].enabled = dryness > 0;
     if (witheredPanels[i].enabled) PlacePanel(witheredPanels[i], index, width, height, position, amber);
    }
   }
  }
  static void PlacePanel(SpriteRenderer panel, int index, float width, float height, Vector3 position, Color tint){
   panel.flipX = (index & 1) != 0;
   panel.color = tint;
   panel.transform.localScale = new Vector3(width / panel.sprite.bounds.size.x, height, 1);
   panel.transform.localPosition = position;
  }
  void OnDestroy(){
   if (forest) Destroy(forest);
   if (witheredForest) Destroy(witheredForest);
  }
  public void Register(GameObject art,bool bubble=false){
   var renderer=art.GetComponent<SpriteRenderer>();
   drifting.Add(new Drift {target=art.transform,home=art.transform.position,renderer=renderer,color=renderer.color,phase=art.transform.position.x*.73f+art.transform.position.y,bubble=bubble});
  }
  void LateUpdate(){
   UpdateTreeline();
   var gm=GameManager.I;if(!gm||!gm.player)return;
   float x=gm.player.transform.position.x;
   foreach(var mote in drifting){
    if(!mote.target||Mathf.Abs(mote.home.x-x)>22)continue;
    float t=Time.time*.55f+mote.phase;
    mote.target.position=mote.home+new Vector3(Mathf.Sin(t)*.15f,mote.bubble?Mathf.Repeat(t*.35f,1.5f):Mathf.Sin(t*.7f)*.22f,0);
    var c=mote.color;c.a*=.72f+.28f*Mathf.Sin(t);mote.renderer.color=c;
   }
   if(!creature)creature=gm.player.GetComponent<PlayerTraitVisuals>();
   if(transformationVignette)transformationVignette.color=new Color(.73f,.98f,.79f,creature?creature.TransformationGlow:0);
   warmth=Mathf.MoveTowards(warmth,gm.Ended?1:0,Time.deltaTime*.35f);
   if(meadowLight)meadowLight.color=new Color(1,.83f,.48f,.06f+warmth*.16f);
  }
 }
}
