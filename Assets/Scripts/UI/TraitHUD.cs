using UnityEngine;
using UnityEngine.UI;
namespace Regrow {
 public class TraitHUD:MonoBehaviour {
  public Text slots,region,notice,controls;float until;
  public Image[] icons;
  // Only one immediate instruction; it changes at the corresponding landmark.
  public static string ControlCue(float x){
   const string pause="     |     Esc  Pause";
   if(x<21)return "A / D  Move     |     Space  Jump"+pause;
   if(x<30)return "E  Regrow at the flower     |     Hold toward the striped wall to climb"+pause;
   if(x<62)return "E  Regrow at the flower     |     Look for the water ahead"+pause;
   if(x<250)return "A / D  Swim     |     Tap Space to swim upward"+pause;
   if(x<265)return "A / D  Move     |     Follow the bank out of the water"+pause;
   if(x<290)return "E  Regrow at the flower     |     Shell protects against thorns"+pause;
   if(x<465)return "A / D  Move     |     Space  Jump"+pause;
   if(x<519)return "Run and jump at the edge     |     Hold Space while falling to glide"+pause;
   return "A / D  Move     |     Follow the path into the meadow"+pause;
  }
  void Update(){var p=GameManager.I.player;var list=p.Traits.GetEquippedTraits();slots.text="Adaptations  ·  "+list.Count+" / 2\n"+(list.Count>0?list[0].displayName:"Waiting to grow")+(list.Count>1?" · "+list[1].displayName:"");float x=p.transform.position.x;region.text=x<62?"01  ·  Awakening":x<286?"02  ·  Flooded Growth":x<519?"03  ·  The Withered Land":"A new beginning";if(icons!=null)for(int i=0;i<icons.Length;i++){if(!icons[i])continue;icons[i].enabled=i<list.Count;if(i<list.Count){icons[i].sprite=StorybookArt.TraitIcon(list[i].type);icons[i].color=Color.white;}}var cue=ControlCue(x);if(controls.text!=cue)controls.text=cue;if(Time.unscaledTime>until&&notice.transform.parent.gameObject.activeSelf){notice.text="";notice.transform.parent.gameObject.SetActive(false);}}
  public void Notice(string message){notice.text=message;notice.transform.parent.gameObject.SetActive(true);until=Time.unscaledTime+5;}
 }
}
