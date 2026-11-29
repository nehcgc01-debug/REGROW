using UnityEngine;
namespace Regrow {
 public class RegrowthNode:MonoBehaviour {
  public TraitDefinition trait; public string guidance;
  public Transform flower; Vector3 scale;
  void Start(){scale=flower.localScale;}
  void Update(){flower.localScale=scale*(1+Mathf.Sin(Time.time*2+transform.position.x)*.07f);if(GameManager.I.Busy)return; var p=GameManager.I.player;if(Vector2.Distance(p.transform.position,transform.position)<2.1f){GameManager.I.ui.Prompt("Press E to Regrow\nNew adaptation: " +trait.displayName);if(Input.GetKeyDown(KeyCode.E))Open();}}
  public void Open(){if(GameManager.I.Busy)return;GameManager.I.SetCheckpoint((Vector2)transform.position+Vector2.up*.1f);GameManager.I.ui.Open(this);}
 }
}
