using UnityEngine;
namespace Regrow {
 public class CameraFollow:MonoBehaviour {
  public Transform target;Vector3 velocity;
  void LateUpdate(){
   if(!target)return;
   Vector3 player=target.position;
   // Keep both the catch pool and the jump apex in view as the player climbs the weir.
   float approach=Mathf.InverseLerp(132,140,player.x);
   float departure=Mathf.InverseLerp(166,158,player.x);
   float ceiling=Mathf.Lerp(20,24,Mathf.SmoothStep(0,1,Mathf.Min(approach,departure)));
   Vector3 desired=new Vector3(Mathf.Clamp(player.x+3,7,539),Mathf.Clamp(player.y+2,3,ceiling),-10);
   transform.position=Vector3.SmoothDamp(transform.position,desired,ref velocity,.3f);
  }
 }
}
