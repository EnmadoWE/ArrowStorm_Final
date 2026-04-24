using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillManager : MonoBehaviour
{
    public SkillCard[] allSkills;
    public GameObject skillUIPanel;
    public Button[] skillButtons;

    public TMP_Text[] buttonTexts;
    public Image[] skillIconImages;

    private PlayerShooting playerShooting;

    void Start()
    {
        playerShooting = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerShooting>();
        skillUIPanel.SetActive(false);
    }

    public void TriggerSkillDraft()
    {
        Time.timeScale = 0f;
        skillUIPanel.SetActive(true);

        for (int i = 0; i < 3; i++)
        {
            if (allSkills.Length > 0)
            {
                SkillCard randomSkill = allSkills[Random.Range(0, allSkills.Length)];
                SetupButton(i, randomSkill);
            }
        }
    }

    void SetupButton(int index, SkillCard skill)
    {
        buttonTexts[index].text = "<b><size=120%>" + skill.skillName + "</size></b>\n\n<size=90%>" + skill.description + "</size>";

        skillIconImages[index].sprite = skill.icon;

        skillButtons[index].onClick.RemoveAllListeners();
        skillButtons[index].onClick.AddListener(() => SelectSkill(skill));
    }

    void SelectSkill(SkillCard chosenSkill)
    {
        ApplySkillLogic(chosenSkill);

        skillUIPanel.SetActive(false);
        Time.timeScale = 1f;

        FindFirstObjectByType<WaveSpawner>().StartNextWave();
    }

    void ApplySkillLogic(SkillCard skill)
    {
        switch (skill.type)
        {
            case SkillType.AttackSpeed:
                playerShooting.fireRate *= (1f + skill.value);
                break;
            case SkillType.DamageUp:
                playerShooting.baseDamage *= (1f + skill.value);
                break;
            case SkillType.Multishot:
                playerShooting.projectileCount += (int)skill.value;
                break;
            case SkillType.Piercing:
                playerShooting.canPierce = true;
                break;
            case SkillType.FireElement:
                playerShooting.hasFireElement = true;
                break;
            case SkillType.IceElement:
                playerShooting.hasIceElement = true;
                break;
        }
    }
}