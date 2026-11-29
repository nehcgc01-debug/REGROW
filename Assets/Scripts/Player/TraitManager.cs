using System;
using System.Collections.Generic;
using UnityEngine;
namespace Regrow {
 public class TraitManager : MonoBehaviour {
  public const int MaxTraits = 2;
  [SerializeField] List<TraitDefinition> equippedTraits = new List<TraitDefinition>();
  public event Action Changed;
  public bool HasTrait(TraitType type) => equippedTraits.Exists(t=>t.type==type);
  public IReadOnlyList<TraitDefinition> GetEquippedTraits() => equippedTraits.AsReadOnly();
  public bool AddTrait(TraitDefinition trait) {
   if (!trait || equippedTraits.Count>=MaxTraits || HasTrait(trait.type)) return false;
   equippedTraits.Add(trait); Changed?.Invoke(); return true;
  }
  public bool RemoveTrait(TraitDefinition trait) {
   if (!equippedTraits.Remove(trait)) return false;
   Changed?.Invoke(); return true;
  }
  public bool ReplaceTrait(TraitDefinition oldTrait,TraitDefinition newTrait) {
   int slot=equippedTraits.IndexOf(oldTrait);
   if(slot<0 || !newTrait || HasTrait(newTrait.type)) return false;
   equippedTraits[slot]=newTrait; Changed?.Invoke(); return true;
  }
  public TraitDefinition[] Snapshot()=>equippedTraits.ToArray();
  public void Restore(TraitDefinition[] traits) {
   equippedTraits.Clear();
   foreach(var trait in traits) if(trait && !HasTrait(trait.type) && equippedTraits.Count<MaxTraits) equippedTraits.Add(trait);
   Changed?.Invoke();
  }
 }
}
