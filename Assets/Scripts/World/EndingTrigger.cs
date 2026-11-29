using UnityEngine;
namespace Regrow { public class EndingTrigger:MonoBehaviour {void OnTriggerEnter2D(Collider2D other){if(other.GetComponent<PlayerController>())GameManager.I.BeginEnding();}} }
