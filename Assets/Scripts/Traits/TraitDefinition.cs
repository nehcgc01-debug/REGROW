using UnityEngine;
namespace Regrow {
 [CreateAssetMenu(menuName="REGROW/Trait")]
 public class TraitDefinition : ScriptableObject {
  public string id, displayName;
  [TextArea] public string description;
  public TraitType type;
  public Color color = Color.white;
  public Sprite icon;
 }
}
