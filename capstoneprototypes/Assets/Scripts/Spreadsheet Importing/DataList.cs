using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class DataList : ScriptableObject
{
    public List<EnemyData> allEnemies = new List<EnemyData>();
    public List<PlayerSkill> allPlayerSkills = new List<PlayerSkill>();
    public List<EncountersData> allEncounters = new List<EncountersData>();
    public List<EncountersData> allRandomEncounters = new List<EncountersData>();
    public List<EncountersData> allScriptedEncounters = new List<EncountersData>();
    public List<ItemObject> allItems = new List<ItemObject>();
    public List<StatusEffect> allStatusEffects = new List<StatusEffect>();
    public List<Sprite> itemSprites = new List<Sprite>();
    public List<Sprite> statusEffectSprites = new List<Sprite>();
}