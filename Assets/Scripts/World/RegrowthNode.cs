using UnityEngine;
namespace Regrow {
 public class RegrowthNode:MonoBehaviour {
  public TraitDefinition trait; public string guidance;
  public Transform flower; Vector3 scale;
  void Start(){scale=flower.localScale;}
  void Update(){flower.localScale=scale*(1+Mathf.Sin(Time.time*2+transform.position.x)*.07f);if(GameManager.I.Busy)return; var p=GameManager.I.player;if(Vector2.Distance(p.transform.position,transform.position)<2.1f){bool equipped=p.Traits.HasTrait(trait.type);GameManager.I.ui.Prompt(equipped?"E  ·  Inspect "+trait.displayName+"\nAlready equipped":"E  ·  Regrow "+trait.displayName+"\n"+(p.Traits.GetEquippedTraits().Count==2?"Both slots full: choose one to release":"A free adaptation slot is available"));if(Input.GetKeyDown(KeyCode.E))Open();}}
  public void Open(){if(GameManager.I.Busy)return;GameManager.I.SetCheckpoint((Vector2)transform.position+Vector2.up*.1f);GameManager.I.ui.Open(this);}
 }
}
