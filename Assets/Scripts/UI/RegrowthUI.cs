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
  void Update(){
   if(Time.unscaledTime>promptUntil){promptText.text="";if(promptBackdrop)promptBackdrop.enabled=false;}
   if(!Current||Input.GetKeyDown(KeyCode.Escape))return;
   if(grow.gameObject.activeSelf && (Input.GetKeyDown(KeyCode.Alpha1)||Input.GetKeyDown(KeyCode.Keypad1)))Choose(-1);
   else if(first.gameObject.activeSelf && (Input.GetKeyDown(KeyCode.Alpha1)||Input.GetKeyDown(KeyCode.Keypad1)))Choose(0);
   else if(second.gameObject.activeSelf && (Input.GetKeyDown(KeyCode.Alpha2)||Input.GetKeyDown(KeyCode.Keypad2)))Choose(1);
  }
  public void Prompt(string message){promptText.text=message;promptUntil=Time.unscaledTime+.1f;if(promptBackdrop)promptBackdrop.enabled=true;}
  public void Open(RegrowthNode node){
   promptUntil=0;promptText.text="";if(promptBackdrop)promptBackdrop.enabled=false;
   Current=node;GameManager.I.Busy=true;panel.SetActive(true);
   title.text=node.trait.displayName.ToUpper();title.color=node.trait.color;description.text=node.trait.description+"\n\n"+node.guidance;
   if(newIcon){newIcon.sprite=StorybookArt.TraitIcon(node.trait.type);newIcon.color=Color.white;}
   var traits=GameManager.I.player.Traits.GetEquippedTraits(); bool has=GameManager.I.player.Traits.HasTrait(node.trait.type);bool full=traits.Count==2;
   choiceText.text=has?"This adaptation already lives in you.":full?"Both slots are full.\nRelease one adaptation to make room.":"There is space for this adaptation.\nNothing will be lost.";
   grow.gameObject.SetActive(!has&&!full);first.gameObject.SetActive(!has&&full);second.gameObject.SetActive(!has&&full);
   if(full){first.GetComponentInChildren<Text>().text="1  Release "+traits[0].displayName;second.GetComponentInChildren<Text>().text="2  Release "+traits[1].displayName;if(firstIcon)firstIcon.sprite=StorybookArt.TraitIcon(traits[0].type);if(secondIcon)secondIcon.sprite=StorybookArt.TraitIcon(traits[1].type);}
  }
  public static bool CanChoose(bool alreadyEquipped,int count,int index){
   if(alreadyEquipped||count<0||count>2)return false;
   return count<2?index==-1:index>=0&&index<count;
  }
  public void Choose(int index){
   if(!Current)return;
   var traits=GameManager.I.player.Traits;var equipped=traits.GetEquippedTraits();var next=Current.trait;
   if(!CanChoose(traits.HasTrait(next.type),equipped.Count,index))return;
   var old=index<0?null:equipped[index];
   panel.SetActive(false);Current=null;GameManager.I.StartRegrowth(old,next);
  }
  public void Close(){panel.SetActive(false);Current=null;GameManager.I.Busy=false;}
 }
}
