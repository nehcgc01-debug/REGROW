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
  float warmth;
  public void Register(GameObject art,bool bubble=false){
   var renderer=art.GetComponent<SpriteRenderer>();
   drifting.Add(new Drift {target=art.transform,home=art.transform.position,renderer=renderer,color=renderer.color,phase=art.transform.position.x*.73f+art.transform.position.y,bubble=bubble});
  }
  void LateUpdate(){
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
