using UnityEngine;
namespace Regrow {
 public class WaterZone:MonoBehaviour {
  float exposed;
  void OnTriggerStay2D(Collider2D other){var p=other.GetComponent<PlayerController>();if(!p)return;if(p.Traits.HasTrait(TraitType.Gills)){exposed=0;return;} exposed+=Time.fixedDeltaTime;if(exposed>.35f){exposed=0;GameManager.I.Respawn("Deep water needs GILLS. Return to the glowing pod.");}}
  void OnTriggerExit2D(Collider2D other){if(other.GetComponent<PlayerController>())exposed=0;}
 }
}
