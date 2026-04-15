using UnityEngine;

// กำหนดประเภทของสกิลที่เราจะมีในเกม
public enum SkillType
{
    Multishot,
    AttackSpeed,
    DamageUp,
    MaxHPUp,
    Piercing,      // ยิงทะลุ
    FireElement,   // ธาตุไฟ
    IceElement     // ธาตุน้ำแข็ง
}

[CreateAssetMenu(fileName = "New Skill", menuName = "Arrowstorm/Skill Card")]
public class SkillCard : ScriptableObject
{
    public string skillName;
    [TextArea] public string description;
    public Sprite icon;
    public SkillType type;
    public float value;
}