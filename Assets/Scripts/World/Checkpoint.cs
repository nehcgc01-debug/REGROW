using UnityEngine;
namespace Regrow {
 public class Checkpoint:MonoBehaviour {
  public Vector2 spawn; bool reached;
  void OnTriggerEnter2D(Collider2D other){if(reached||!other.GetComponent<PlayerController>())return; reached=true;GameManager.I.SetCheckpoint(spawn);GameManager.I.Notice("ROOT MEMORY  /  checkpoint reached");GameManager.I.Tone(660,.12f);}
 }
}
