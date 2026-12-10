using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameData : MonoBehaviour
{
    /* This script holds most public variables and things related to game data*/

    [Header("Potions and upgrade levels")]
    public double potions;
    public double clickUpgradeLevel;        // current level for upgrades, increases cost per level
    public double orbUpgradeLevel;
    public double iceSpellUpgradeLevel;
    public int playerLevel = 1;
    public double currentEXP;
    public int skillPoints;

    [Header("Stats")]
    public int totalUpgradesPurchased;
    public double totalPotionsMade;
    public double totalCauldronTaps;
    public double totalTimesOverheated;
    public double totalSkillPointsSpent;

    public GameData()
    {
        potions = 0;
        clickUpgradeLevel = 0;
        totalUpgradesPurchased = 0;
        totalPotionsMade = 0;
        totalCauldronTaps = 0;
        orbUpgradeLevel = 0;
        iceSpellUpgradeLevel = 0;
        totalTimesOverheated = 0;
        playerLevel = 1;
        currentEXP = 0;
        skillPoints = 0;
        totalSkillPointsSpent = 0;
    }
}
