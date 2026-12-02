using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class UpgradesManager : MonoBehaviour
{
    /* this script handles data and cost values for upgrades*/

    public enum UpgradeType { Click = 0, Orb = 1, Ice = 2 }      // stores the types of upgrades, easy to ammend later when adding more, each button calls the required int for function

    public ClickerController clickerController;

    public double clickUpgradeBaseCost = 20;     // base cost for click upgrade
    public double clickUpgradeCostMult = 1.5;      // cost multiplyer for click upgrade
    public double orbUpgradeBaseCost = 100;
    public double orbUpgradeCostMult = 1.4;
    public double iceSpellBaseCost = 50;
    public double iceSpellCostMult = 1.1;

    [Header("Upgrades")]
    public Upgrades clickUpgrade;
    public Upgrades orbUpgrade;
    public Upgrades iceSpell;

    void Awake()
    {
        UpdateUpgradeUI();
    }

    private double GetLevel(UpgradeType type)      // lookup functions to figure out which upgrade level to increase
    {
        switch (type)
        {
            case UpgradeType.Click: return clickerController.gameData.clickUpgradeLevel;
            case UpgradeType.Orb: return clickerController.gameData.orbUpgradeLevel;
            case UpgradeType.Ice: return clickerController.gameData.iceSpellUpgradeLevel;
            default: return 0;
        }
    }

    private void IncreaseLevel(UpgradeType type)        // ^^^^      
    {
        switch (type)
        {
            case UpgradeType.Click: clickerController.gameData.clickUpgradeLevel++; break;
            case UpgradeType.Orb: clickerController.gameData.orbUpgradeLevel++; break;
            case UpgradeType.Ice: clickerController.gameData.iceSpellUpgradeLevel++; break;
        }
    }

    private double GetBaseCost(UpgradeType type)           // lookup function for finding which upgrade base cost and mult to increase
    {
        switch (type)
        {
            case UpgradeType.Click: return clickUpgradeBaseCost;
            case UpgradeType.Orb: return orbUpgradeBaseCost;
            case UpgradeType.Ice: return iceSpellBaseCost;
            default: return 0;
        }
    }

    private double GetCostMult(UpgradeType type)        // ^^^^
    {
        switch (type)
        {
            case UpgradeType.Click: return clickUpgradeCostMult;
            case UpgradeType.Orb: return orbUpgradeCostMult;
            case UpgradeType.Ice: return iceSpellCostMult;
            default: return 1;
        }
    }

    public double Cost(UpgradeType type)        // cost calc
    {
        return Math.Ceiling(GetBaseCost(type) * Math.Pow(GetCostMult(type), GetLevel(type)));
    }

    public bool CanAfford(UpgradeType type)     // check to see if player can afford upgrade
    {
        return clickerController.gameData.potions >= Cost(type);
    }

    public void BuyUpgrade(UpgradeType type)            // buy upgrade, increase cost and upgrade level
    {
        if (CanAfford(type))
        {
            clickerController.gameData.potions -= Cost(type);
            IncreaseLevel(type);
            clickerController.gameData.totalUpgradesPurchased++;
            Haptics.Impact(Haptics.Style.Medium);
        }

        UpdateUpgradeUI();     // update ui when something is bought
    }

    public void BuyUpgradeButton(int typeIndex)
    {
        BuyUpgrade((UpgradeType)typeIndex);
    }

    public bool UseIceSpell()       // pays for one use of the ice spell, returns false if the player can't afford it
    {
        if (!CanAfford(UpgradeType.Ice)) return false;

        clickerController.gameData.potions -= Cost(UpgradeType.Ice);
        IncreaseLevel(UpgradeType.Ice);         // raises "number used", which raises the next cost
        clickerController.UpdateUI();
        UpdateUpgradeUI();
        return true;
    }

    public void UpdateUpgradeUI()      // update appropriate ui elements when called
    {
        clickUpgrade.clickUpgradeLevelText.text = "Level: " + clickerController.gameData.clickUpgradeLevel.ToString();
        clickUpgrade.clickUpgradeNameText.text = "+1 Potions per tap";
        clickUpgrade.clickUpgradeCostText.text = "Cost: " + Cost(UpgradeType.Click) + " potions";

        orbUpgrade.orbUpgradeLevelText.text = "Level: " + clickerController.gameData.orbUpgradeLevel.ToString();
        orbUpgrade.orbUpgradeNameText.text = "+1 Potions per second";
        orbUpgrade.orbUpgradeCostText.text = "Cost: " + Cost(UpgradeType.Orb) + " potions";

        iceSpell.iceSpellOwnedText.text = "Number used: " + clickerController.gameData.iceSpellUpgradeLevel.ToString();
        iceSpell.iceSpellNameText.text = "Decreases heat level by 40% upon use";
        iceSpell.iceSpellCostText.text = "Cost: " + Cost(UpgradeType.Ice) + " potions";
    }
}