using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Regrow {
 public class GameManager:MonoBehaviour {
  public static GameManager I {get;private set;}
  public PlayerController player; public RegrowthUI ui;public TraitHUD hud;public EndScreen end;
  public Transform[] endingPlants;public UnityEngine.UI.Image flash;
  public bool Busy,Ended;public int Replacements,Deaths;
  public Vector2 CheckpointPosition {get;private set;}
  TraitDefinition[] savedTraits=new TraitDefinition[0];bool respawning,paused;AudioSource sound;
  void Awake(){I=this;Time.timeScale=1;CheckpointPosition=player.transform.position;sound=gameObject.AddComponent<AudioSource>();sound.volume=.1f;}
  void Start(){Notice("A / D  to move   ·   SPACE  to jump   ·   Find the glowing seed.");}
  void Update(){if(Input.GetKeyDown(KeyCode.Escape)){if(ui.Current)ui.Close();else if(!Busy||paused)TogglePause();}}
  public void Notice(string message)=>hud.Notice(message);
  public void SetCheckpoint(Vector2 position){CheckpointPosition=position;savedTraits=player.Traits.Snapshot();}
  public void StartRegrowth(TraitDefinition oldTrait,TraitDefinition next){StartCoroutine(Regrow(oldTrait,next));}
  IEnumerator Regrow(TraitDefinition oldTrait,TraitDefinition next){
   Busy=true;var visuals=player.GetComponent<PlayerTraitVisuals>();if(visuals)visuals.BeginRegrowth(oldTrait,next);Tone(220,.2f);yield return new WaitForSeconds(.28f);
   bool changed=oldTrait?player.Traits.ReplaceTrait(oldTrait,next):player.Traits.AddTrait(next);
   if(changed&&oldTrait)Replacements++;if(visuals)visuals.RegrowthApplied(changed);Tone(880,.2f);
   yield return new WaitForSeconds(.4f);savedTraits=player.Traits.Snapshot();Busy=false;Notice("REGROWN  /  "+next.displayName.ToUpper());
  }
  public void Respawn(string message){if(respawning||Busy||Ended)return;StartCoroutine(Return(message));}
  IEnumerator Return(string message){respawning=true;Busy=true;Deaths++;Tone(120,.15f);flash.color=new Color(.7f,1, .9f,.55f);yield return new WaitForSeconds(.14f);player.Traits.Restore(savedTraits);player.Teleport(CheckpointPosition);yield return new WaitForSeconds(.15f);flash.color=Color.clear;Busy=false;respawning=false;Notice(message);}
  public void TogglePause(){if(Ended)return;paused=!paused;Busy=paused;Time.timeScale=paused?0:1;end.panel.SetActive(paused);if(paused)end.Show(false);}
  public void Restart(){Time.timeScale=1;SceneManager.LoadScene("Game");}
  public void Quit(){
   #if UNITY_EDITOR
   UnityEditor.EditorApplication.isPlaying=false;
   #else
   Application.Quit();
   #endif
  }
  public void BeginEnding(){if(Ended||Busy)return;StartCoroutine(Ending());}
  IEnumerator Ending(){Ended=true;Busy=true;player.Body.linearVelocity=Vector2.zero;yield return new WaitForSeconds(.6f);foreach(var plant in endingPlants){plant.gameObject.SetActive(true);Vector3 target=plant.localScale;for(float t=0;t<1;t+=Time.deltaTime*5){plant.localScale=target*Mathf.SmoothStep(0,1,t);yield return null;}plant.localScale=target;Burst(plant.position,new Color(.6f,.95f,.55f),4);}Tone(660,.5f);yield return new WaitForSeconds(.7f);end.Show(true);}
  public void Tone(float frequency,float duration){int n=(int)(22050*duration);var data=new float[n];for(int i=0;i<n;i++)data[i]=Mathf.Sin(2*Mathf.PI*frequency*i/22050)*Mathf.Sin(Mathf.PI*i/n)*.4f;var clip=AudioClip.Create("Organic tone",n,1,22050,false);clip.SetData(data,0);sound.PlayOneShot(clip);Destroy(clip,duration+1);}
  public void Burst(Vector3 position,Color color,int count){for(int i=0;i<count;i++){var go=new GameObject("Spore");go.transform.position=position;go.transform.localScale=Vector3.one*Random.Range(.06f,.15f);var s=go.AddComponent<SpriteRenderer>();s.sprite=player.GetComponentInChildren<SpriteRenderer>().sprite;s.color=color;s.sortingOrder=20;var particle=go.AddComponent<Spore>();particle.velocity=Random.insideUnitCircle*3;Destroy(go,1);}}
 }
}
