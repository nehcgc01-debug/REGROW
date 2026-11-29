using UnityEngine;
namespace Regrow {
 // The distributed scene assembles itself on Play; the editor builder can bake it.
 [DefaultExecutionOrder(-1000)]
 public class GameBootstrap:MonoBehaviour {
  void Awake(){if(!FindAnyObjectByType<GameManager>())LevelFactory.Create();}
 }
}
