using UnityEngine;
using UnityEngine.UI;
namespace Regrow {
 public class TraitHUD:MonoBehaviour {
  public Text slots,region,notice,controls;float until;
  public Image[] icons;
  void Update(){var p=GameManager.I.player;var list=p.Traits.GetEquippedTraits();slots.text="Adaptations  ·  "+list.Count+" / 2\n"+(list.Count>0?list[0].displayName:"Waiting to grow")+(list.Count>1?" · "+list[1].displayName:"");float x=p.transform.position.x;region.text=x<62?"01  ·  Awakening":x<286?"02  ·  Flooded Growth":x<519?"03  ·  The Withered Land":"A new beginning";if(icons!=null)for(int i=0;i<icons.Length;i++){if(!icons[i])continue;icons[i].enabled=i<list.Count;if(i<list.Count){icons[i].sprite=StorybookArt.TraitIcon(list[i].type);icons[i].color=Color.white;}}if(Time.unscaledTime>until)notice.text="";}
  public void Notice(string message){notice.text=message;until=Time.unscaledTime+5;}
 }
}
