using UnityEngine;
namespace Regrow {
 public class CameraFollow:MonoBehaviour {
  public Transform target;Vector3 velocity;
  void LateUpdate(){if(!target)return;Vector3 desired=new Vector3(Mathf.Clamp(target.position.x+3,7,539),Mathf.Clamp(target.position.y+2,3,20),-10);transform.position=Vector3.SmoothDamp(transform.position,desired,ref velocity,.3f);}
 }
}
