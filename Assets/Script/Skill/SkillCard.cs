using UnityEngine;

public enum SkillType
{
    Multishot,
    AttackSpeed,
    DamageUp,
    MaxHPUp,
    Piercing,
    FireElement,
    IceElement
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