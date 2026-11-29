using UnityEngine;
namespace Regrow {
 public class Hazard:MonoBehaviour {
  public TraitType requiredTrait=TraitType.Shell;
  void OnTriggerStay2D(Collider2D other){var p=other.GetComponent<PlayerController>();if(p&&!p.Traits.HasTrait(requiredTrait)) GameManager.I.Respawn("Thorns need SHELL. Your last safe body is restored.");}
 }
}
