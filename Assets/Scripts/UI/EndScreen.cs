using UnityEngine;
using UnityEngine.UI;
namespace Regrow {
 public class EndScreen:MonoBehaviour {
  public GameObject panel;public Text heading,subtitle;public Button restart,quit,resume;
  void Awake(){restart.onClick.AddListener(()=>GameManager.I.Restart());quit.onClick.AddListener(()=>GameManager.I.Quit());resume.onClick.AddListener(()=>GameManager.I.TogglePause());panel.SetActive(false);}
  public void Show(bool ending){
   panel.SetActive(true);
   heading.text=ending?"The meadow blooms":"Rest a moment";
   var game=GameManager.I;
   subtitle.text=ending?"Your journey is complete.\nAdaptations released: "+game.Replacements+"     Returns to a seed: "+game.Deaths:"Press Esc to return to the forest.";
   resume.gameObject.SetActive(!ending);
  }
 }
}
