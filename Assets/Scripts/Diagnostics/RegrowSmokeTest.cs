#if UNITY_EDITOR
using System.Collections;
using UnityEngine;
namespace Regrow {
 // Opt-in diagnostic, never attached to the shipped scene or included in builds.
 public class RegrowSmokeTest:MonoBehaviour {
  int passed;PlayerController p;TraitManager traits;GameManager gm;
  void Check(bool condition,string message){if(!condition){Debug.LogError("REGROW TEST FAILED: "+message);StopAllCoroutines();throw new System.Exception(message);}passed++;Debug.Log("REGROW PASS: "+message);}
  void CheckVisualState(string context){
   var visuals=p.GetComponent<PlayerTraitVisuals>();int expected=0;
   for(int i=0;i<4;i++){
    bool equipped=traits.HasTrait((TraitType)i);if(equipped)expected|=1<<i;
    Check(visuals.features[i].activeSelf==equipped,context+": "+(TraitType)i+" visibility");
    Check(visuals.features[i].transform.IsChildOf(visuals.body),context+": owned visual subtree");
    for(int j=0;j<i;j++)Check(visuals.features[i]!=visuals.features[j],context+": independent roots");
   }
   Check(visuals.VisibleTraitMask==expected,context+": equipped mask");
   var skin=visuals.body.Find("Creature presentation");var adaptations=visuals.body.Find("Adaptations");
   Check(adaptations.childCount==4,context+": no accumulated trait roots");
   foreach(var renderer in visuals.body.GetComponentsInChildren<SpriteRenderer>(true))
    if(!renderer.transform.IsChildOf(skin)&&!renderer.transform.IsChildOf(adaptations))Check(!renderer.enabled,context+": legacy art disabled");
  }
  IEnumerator CheckPresentation(TraitDefinition[] defs){
   var visuals=p.GetComponent<PlayerTraitVisuals>();var capsule=p.GetComponent<CapsuleCollider2D>();
   Vector2 colliderSize=capsule.size;Vector3 physicsScale=p.transform.localScale;
   p.Teleport(new Vector2(24,.7f));traits.Restore(new[]{defs[0],defs[1]});yield return null;CheckVisualState("Two traits");
   int rendererCount=visuals.body.GetComponentsInChildren<SpriteRenderer>(true).Length;
   for(int cycle=0;cycle<3;cycle++){
    var previous=cycle%2==0?defs[0]:defs[2];var next=cycle%2==0?defs[2]:defs[0];
    visuals.BeginRegrowth(previous,next);yield return new WaitForSeconds(.15f);
    Check(visuals.features[(int)previous.type].transform.localScale.x<.95f,"Sacrifice shrinks before replacement");
    traits.ReplaceTrait(previous,next);visuals.RegrowthApplied(true);CheckVisualState("Repeated regrowth");
    yield return new WaitForSeconds(.15f);float growing=visuals.features[(int)next.type].transform.localScale.x;
    Check(growing>.06f&&growing<1,"New adaptation grows in");
    yield return new WaitForSeconds(.7f);CheckVisualState("Settled regrowth");
   }
   Check(visuals.body.GetComponentsInChildren<SpriteRenderer>(true).Length==rendererCount,"Repeated growth does not accumulate art");
   // Corrupt a public alias to reproduce a stale Inspector reference, then refresh.
   visuals.features[1]=visuals.features[2];visuals.Refresh();CheckVisualState("Stale alias repaired");
   traits.Restore(new[]{defs[0],defs[1]});visuals.BeginRegrowth(defs[0],defs[2]);traits.ReplaceTrait(defs[0],defs[2]);visuals.RegrowthApplied(true);
   traits.Restore(new[]{defs[0],defs[1]});p.Teleport(new Vector2(2,.7f));yield return null;CheckVisualState("Interrupted restore");
   p.gameObject.SetActive(false);p.gameObject.SetActive(true);yield return null;CheckVisualState("Reenabled creature");
   traits.Restore(new TraitDefinition[0]);yield return null;CheckVisualState("Fresh body");
   Check(capsule.size==colliderSize&&p.transform.localScale==physicsScale,"Visual enlargement leaves collider and physics scale unchanged");
  }
  IEnumerator CheckWillowWeir(TraitDefinition[] defs){
   traits.Restore(new[]{defs[0],defs[1]});
   p.Teleport(new Vector2(139.6f,14));
   p.TestMove=1;
   float deadline=Time.time+4;
   while(gm.CheckpointPosition.x<141 && Time.time<deadline)yield return null;
   p.TestMove=0;
   Check(Vector2.Distance(gm.CheckpointPosition,new Vector2(142.6f,22.7f))<.1f,"Climbing the willow reaches its dry checkpoint");
   p.Teleport(new Vector2(149.7f,23.1f));
   yield return new WaitForSeconds(.25f);
   Check(p.Grounded&&!p.InWater&&!p.ActiveForm.HasValue,"Center willow perch supports a dry jump");
   p.Teleport(new Vector2(149,17.6f));
   int deaths=gm.Deaths;
   Check(p.ActiveForm==TraitType.Gills,"Missed jump returns to swim form in the catch pool");
   p.TestMove=-1;
   deadline=Time.time+4;
   while((p.Body.position.x>145.4f || p.Body.position.y<22.45f) && Time.time<deadline)yield return null;
   p.TestMove=0;
   Check(p.Body.position.x<=145.4f && p.Body.position.y>=22.45f && gm.Deaths==deaths,"Pool return vine climbs back onto the first bank without a death");
   p.Teleport(new Vector2(159,17));
   Check(p.ActiveForm==TraitType.Gills,"Diving off the last bank restores swim form");
   traits.Restore(new TraitDefinition[0]);
  }
  IEnumerator CheckCanopy(TraitDefinition[] defs){
   traits.Restore(new[]{defs[0],defs[2]});p.Teleport(new Vector2(332.8f,14.7f));p.TestMove=0;p.TestHold=true;
   yield return new WaitForSeconds(1.35f);Check(p.transform.position.y>20,"Clinger reaches optional canopy height");
   p.TestHold=false;p.Teleport(new Vector2(335,20.6f));yield return new WaitForSeconds(.25f);Check(p.Grounded,"Optional canopy perch supports the player");
   traits.Restore(new[]{defs[2]});p.Teleport(new Vector2(330,14.7f));int deaths=gm.Deaths;p.TestMove=1;
   yield return new WaitForSeconds(2);Check(p.transform.position.x>336&&gm.Deaths==deaths,"Original Shell path stays clear beneath canopy");
   p.TestMove=0;p.Teleport(new Vector2(274,14.7f));traits.Restore(new TraitDefinition[0]);
  }
  IEnumerator Start(){
   yield return null;gm=GameManager.I;p=gm.player;traits=p.Traits;p.TestInput=true;var defs=LevelFactory.Definitions;
   if(defs==null){defs=new TraitDefinition[4];foreach(var n in FindObjectsByType<RegrowthNode>(FindObjectsSortMode.None))defs[(int)n.trait.type]=n.trait;}
   CheckMaterialForms(defs);
   yield return CheckPresentation(defs);
   traits.Restore(new TraitDefinition[0]);p.Teleport(new Vector2(2,.6f));yield return new WaitForSeconds(.3f);Check(p.Grounded,"Ground detection");float x=p.transform.position.x;p.TestMove=1;yield return new WaitForSeconds(.3f);Check(p.transform.position.x>x+.4f,"Right movement");p.TestMove=-1;yield return new WaitForSeconds(.4f);Check(p.Body.linearVelocity.x<0,"Left movement");p.TestMove=0;p.TestJump=true;yield return new WaitForSeconds(.15f);Check(p.Body.linearVelocity.y>0,"Jump impulse");p.TestJump=true;yield return new WaitForSeconds(.15f);Check(p.Body.linearVelocity.y<10,"No infinite air jump");
   p.Teleport(new Vector2(29.55f,4));p.TestMove=1;yield return new WaitForSeconds(.1f);Check(!p.IsClimbing,"No climb without roots");traits.AddTrait(defs[0]);yield return new WaitForSeconds(.1f);Check(p.IsClimbing&&p.Body.linearVelocity.y>0,"Clinger climbs");traits.RemoveTrait(defs[0]);yield return new WaitForSeconds(.1f);Check(!p.IsClimbing,"Removed Clinger stops");p.TestMove=0;
   p.Teleport(new Vector2(54,14.7f));gm.SetCheckpoint(p.transform.position);int deaths=gm.Deaths;p.Teleport(new Vector2(75,12));yield return new WaitForSeconds(.8f);Check(gm.Deaths>deaths&&p.transform.position.x<60,"Water respawns without Gills");traits.AddTrait(defs[1]);p.Teleport(new Vector2(75,12));deaths=gm.Deaths;yield return new WaitForSeconds(.5f);Check(gm.Deaths==deaths&&p.InWater,"Gills survives water");traits.RemoveTrait(defs[1]);yield return new WaitForSeconds(.8f);Check(gm.Deaths>deaths,"Removing Gills restores danger");
   yield return CheckWillowWeir(defs);
   p.Teleport(new Vector2(274,14.7f));gm.SetCheckpoint(p.transform.position);deaths=gm.Deaths;p.Teleport(new Vector2(296,14.7f));yield return new WaitForSeconds(.6f);Check(gm.Deaths>deaths,"Thorns reset without Shell");traits.AddTrait(defs[2]);p.Teleport(new Vector2(296,14.7f));deaths=gm.Deaths;yield return new WaitForSeconds(.3f);Check(gm.Deaths==deaths,"Shell protects");traits.RemoveTrait(defs[2]);yield return new WaitForSeconds(.6f);Check(gm.Deaths>deaths,"Removing Shell restores danger");
   CheckVisualState("Respawn restored body");yield return CheckCanopy(defs);
   p.Teleport(new Vector2(503,14));p.TestHold=true;yield return new WaitForSeconds(.3f);Check(p.Body.linearVelocity.y < -3,"Ordinary falling");traits.AddTrait(defs[3]);yield return new WaitForSeconds(.15f);Check(p.Body.linearVelocity.y>=-1.71f&&p.Body.linearVelocity.y<=0,"Glide slows descent without ascent");p.TestHold=false;
   p.Teleport(new Vector2(274,14.7f));traits.Restore(new[]{defs[0],defs[1]});RegrowthNode shell=null;foreach(var n in FindObjectsByType<RegrowthNode>(FindObjectsSortMode.None))if(n.trait.type==TraitType.Shell)shell=n;shell.Open();yield return null;Check(gm.Busy&&gm.ui.panel.activeSelf,"Node modal locks movement");Check(gm.ui.title.text=="SHELL","Correct adaptation displayed");gm.ui.Choose(0);yield return new WaitForSeconds(.9f);Check(traits.GetEquippedTraits().Count==2&&traits.HasTrait(TraitType.Shell)&&!traits.HasTrait(TraitType.Clinger),"Sacrifice replaces immediately");Check(!gm.Busy&&!gm.ui.panel.activeSelf,"Regrowth restores control");var visuals=p.GetComponent<PlayerTraitVisuals>();Check(!visuals.features[0].activeSelf&&visuals.features[2].activeSelf,"Trait visuals track body");
   int visualCount=visuals.body.GetComponentsInChildren<SpriteRenderer>(true).Length;shell.Open();yield return null;
   Check(!gm.ui.grow.gameObject.activeSelf&&!gm.ui.first.gameObject.activeSelf,"Reused equipped node cannot add duplicate trait");gm.ui.Close();CheckVisualState("Reused node");
   Check(visuals.body.GetComponentsInChildren<SpriteRenderer>(true).Length==visualCount,"Reused node does not add art");
   traits.RemoveTrait(defs[2]);gm.Respawn("Visual restoration check");yield return new WaitForSeconds(.5f);
   Check(traits.HasTrait(TraitType.Shell)&&!traits.HasTrait(TraitType.Clinger),"Respawn restores saved sacrificed body");CheckVisualState("Checkpoint restoration after sacrifice");
   p.Teleport(new Vector2(493,14.7f));traits.Restore(new[]{defs[2],defs[3]});p.TestMove=1;p.TestJump=true;p.TestHold=true;float deadline=Time.time+10;while(p.transform.position.x<521&&Time.time<deadline)yield return null;Check(p.transform.position.x>=521,"Final gap crossed with Glide");p.TestMove=0;p.TestHold=false;p.Teleport(new Vector2(531,1));yield return new WaitForSeconds(6);Check(gm.Ended&&gm.end.panel.activeSelf,"Ending completes");Check(gm.endingPlants[0].gameObject.activeSelf,"Meadow regrows");Debug.Log("REGROW SMOKE TEST: "+passed+" checks passed. Restart to play normally.");p.TestInput=false;Destroy(this);
  }
  void CheckMaterialForms(TraitDefinition[] definitions){
   var points=new[]{new Vector2(29.4f,4),new Vector2(100,12),new Vector2(315,15),new Vector2(503,14)};
   for(int i=0;i<points.Length;i++){
    traits.Restore(new[]{definitions[i]});
    p.Teleport(points[i]);
    Check(p.ActiveForm==(TraitType)i,"Material contact activates equipped "+(TraitType)i);
    traits.RemoveTrait(definitions[i]);
    Check(!p.ActiveForm.HasValue,"Releasing an adaptation clears its material form");
    traits.AddTrait(definitions[i]);
    Check(p.ActiveForm==(TraitType)i,"Regrowing while touching a material activates its form");
    p.Teleport(new Vector2(24,.7f));
    Check(!p.ActiveForm.HasValue,"Safe ground restores seed form without consuming a slot");
   }
   traits.Restore(new TraitDefinition[0]);
  }
 }
}
#endif
