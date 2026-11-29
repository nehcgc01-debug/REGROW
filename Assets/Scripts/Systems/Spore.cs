using UnityEngine;
namespace Regrow {public class Spore:MonoBehaviour {public Vector2 velocity;void Update(){transform.position+=(Vector3)velocity*Time.deltaTime;transform.localScale*=Mathf.Pow(.18f,Time.deltaTime);}}}
