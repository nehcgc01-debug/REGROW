using UnityEngine;
using UnityEngine.UI;
namespace Regrow {
 public class EndScreen:MonoBehaviour {
  public GameObject panel;public Text heading,subtitle;public Button restart,quit,resume;
  void Awake(){restart.onClick.AddListener(()=>GameManager.I.Restart());quit.onClick.AddListener(()=>GameManager.I.Quit());resume.onClick.AddListener(()=>GameManager.I.TogglePause());panel.SetActive(false);}
  public void Show(bool ending){panel.SetActive(true);heading.text=ending?"REGROWTH":"REST A MOMENT";subtitle.text=ending?"YOU SURVIVED BY BECOMING SOMETHING NEW.":"Even change needs a little stillness.";resume.gameObject.SetActive(!ending);}
 }
}
