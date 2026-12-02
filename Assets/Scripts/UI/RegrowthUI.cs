using UnityEngine;
using UnityEngine.UI;
namespace Regrow {
 public class RegrowthUI:MonoBehaviour {
  public GameObject panel;
  public Text title,description,choiceText,promptText;
  public Button grow,first,second,close;
  public Image newIcon,firstIcon,secondIcon,promptBackdrop;
  public RegrowthNode Current {get;private set;}
  float promptUntil;
  void Awake(){grow.onClick.AddListener(()=>Choose(-1));first.onClick.AddListener(()=>Choose(0));second.onClick.AddListener(()=>Choose(1));close.onClick.AddListener(Close);panel.SetActive(false);}
  void Update(){if(Time.unscaledTime>promptUntil){promptText.text="";if(promptBackdrop)promptBackdrop.enabled=false;}}
  public void Prompt(string message){promptText.text=message;promptUntil=Time.unscaledTime+.1f;if(promptBackdrop)promptBackdrop.enabled=true;}
  public void Open(RegrowthNode node){
   Current=node;GameManager.I.Busy=true;panel.SetActive(true);
   title.text=node.trait.displayName.ToUpper();title.color=node.trait.color;description.text=node.trait.description+"\n\n"+node.guidance;
   if(newIcon){newIcon.sprite=StorybookArt.TraitIcon(node.trait.type);newIcon.color=Color.white;}
   var traits=GameManager.I.player.Traits.GetEquippedTraits(); bool has=GameManager.I.player.Traits.HasTrait(node.trait.type);bool full=traits.Count==2;
   choiceText.text=has?"This adaptation already lives in you.":full?"There is room for two adaptations.\nChoose one to release, and let something new grow.":"A new way to meet the world.\nYour body can hold two adaptations.";
   grow.gameObject.SetActive(!has&&!full);first.gameObject.SetActive(!has&&full);second.gameObject.SetActive(!has&&full);
   var events=UnityEngine.EventSystems.EventSystem.current;
   if(events){var initial=has?close:full?first:grow;events.SetSelectedGameObject(initial.gameObject);}
   if(full){first.GetComponentInChildren<Text>().text="Release "+traits[0].displayName;second.GetComponentInChildren<Text>().text="Release "+traits[1].displayName;if(firstIcon)firstIcon.sprite=StorybookArt.TraitIcon(traits[0].type);if(secondIcon)secondIcon.sprite=StorybookArt.TraitIcon(traits[1].type);}
  }
  public void Choose(int index){if(!Current)return;var traits=GameManager.I.player.Traits;var old=index>=0&&index<traits.GetEquippedTraits().Count?traits.GetEquippedTraits()[index]:null;var next=Current.trait;panel.SetActive(false);Current=null;GameManager.I.StartRegrowth(old,next);}
  public void Close(){panel.SetActive(false);Current=null;GameManager.I.Busy=false;}
 }
}
