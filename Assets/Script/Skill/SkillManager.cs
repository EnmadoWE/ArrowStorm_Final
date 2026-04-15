using UnityEngine;
using UnityEngine.UI;
using TMPro; // 🌟 1. เพิ่มบรรทัดนี้เพื่อให้ Unity รู้จัก TextMeshPro

public class SkillManager : MonoBehaviour
{
    public SkillCard[] allSkills;
    public GameObject skillUIPanel;
    public Button[] skillButtons;

    // 🌟 2. เปลี่ยนจาก Text[] เป็น TMP_Text[]
    public TMP_Text[] buttonTexts;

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
            // ตรวจสอบว่ามีสกิลในคลังก่อนสุ่ม เพื่อป้องกัน Error
            if (allSkills.Length > 0)
            {
                SkillCard randomSkill = allSkills[Random.Range(0, allSkills.Length)];
                SetupButton(i, randomSkill);
            }
        }
    }

    void SetupButton(int index, SkillCard skill)
    {
        // 🌟 โค้ดตรงนี้ใช้ .text ได้เหมือนเดิมเลยครับ
        buttonTexts[index].text = skill.skillName + "\n" + skill.description;

        skillButtons[index].onClick.RemoveAllListeners();
        skillButtons[index].onClick.AddListener(() => SelectSkill(skill));
    }

    void SelectSkill(SkillCard chosenSkill)
    {
        ApplySkillLogic(chosenSkill);

        skillUIPanel.SetActive(false);
        Time.timeScale = 1f;

        FindObjectOfType<WaveSpawner>().StartNextWave();
    }

    void ApplySkillLogic(SkillCard skill)
    {
        switch (skill.type)
        {
            case SkillType.AttackSpeed:
                playerShooting.fireRate *= (1f + skill.value);
                break;
            case SkillType.DamageUp: // 🌟 อัปเดตเพิ่มดาเมจ
                playerShooting.baseDamage *= (1f + skill.value);
                break;
            case SkillType.Multishot:
                playerShooting.projectileCount += (int)skill.value;
                break;
            case SkillType.Piercing: // 🌟 เปิดการยิงทะลุ
                playerShooting.canPierce = true;
                break;
            case SkillType.FireElement: // 🌟 เปิดกระสุนไฟ
                playerShooting.hasFireElement = true;
                break;
            case SkillType.IceElement: // 🌟 เปิดกระสุนน้ำแข็ง
                playerShooting.hasIceElement = true;
                break;
        }
    }
}