using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    /* all the data that the player needs saving */

    public int saveVersion = 1;
    public string lastSavedUtc;         // for offline progress 

    public double potions;
    public double clickUpgradeLevel;
    public double orbUpgradeLevel;
    public int totalUpgradesPurchased;
    public double totalPotionsMade;
    public double totalCauldronTaps;
    public double iceSpellUpgradeLevel;
    public double totalTimesOverheated;
    public float heat;
    public int playerLevel = 1;
    public double currentEXP;
    public int skillPoints;
    public double totalSkillPointsSpent;
}