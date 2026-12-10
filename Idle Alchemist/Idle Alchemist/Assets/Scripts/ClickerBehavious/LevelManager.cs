using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelManager : MonoBehaviour
{
    /* this script handles EXP gained from cauldron taps, level-ups and skill points */

    public ClickerController clickerController;

    [Header("EXP")]
    public double expPerTap = 1;
    public double baseEXPToLevel = 100;       // EXP needed to go from level 1 to 2
    public double expCostMult = 1.3;         
    public int skillPointsPerLevel = 1;

    [Header("UI")]
    public Slider expSlider;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI skillPointsText;

    public double EXPToNextLevel()
    {
        return System.Math.Ceiling(baseEXPToLevel * System.Math.Pow(expCostMult, clickerController.gameData.playerLevel - 1));
    }

    public void AddEXP()
    {
        AddEXP(expPerTap);
    }

    public void AddEXP(double amount)
    {
        GameData data = clickerController.gameData;
        data.currentEXP += amount;

        bool leveledUp = false;
        while (data.currentEXP >= EXPToNextLevel())       // loop in case one gain skips several levels (somehow)
        {
            data.currentEXP -= EXPToNextLevel();
            data.playerLevel++;
            data.skillPoints += skillPointsPerLevel;
            leveledUp = true;
        }

        if (leveledUp)
            Haptics.Impact(Haptics.Style.Medium);           // instantiate animations and sfx here

        RefreshUI();
    }

    public bool SpendSkillPoint(int cost = 1)           // ----- reminder: call this from skill buttons -----
    {
        GameData data = clickerController.gameData;
        if (data.skillPoints < cost) return false;

        data.skillPoints -= cost;
        RefreshUI();
        return true;
    }

    public void RefreshUI()         // also call this after loading a save
    {
        GameData data = clickerController.gameData;
        expSlider.value = (float)(data.currentEXP / EXPToNextLevel());
        levelText.text = "Level " + data.playerLevel;
        skillPointsText.text = "Skill points: " + data.skillPoints;
    }
}