using UnityEngine;
using TMPro;

public class ClickerController : MonoBehaviour
{

    /* This Script handles basic functionality for the clicker button and its interactions */

    public UpgradesManager upgradesManager;
    public GameData gameData;
    public HeatManager heatManager;
    public GameObject potionIcon;
    public Camera mainCamera;
    public LevelManager levelManager;

    public TextMeshProUGUI potionsText;
    public TextMeshProUGUI potionsPerSecText;

    private float tickTimer = 0f;       // accumulates real time between auto-generation ticks
    private float heatThreshold = 0.95f; // if heat level gets to this value, prevent clicking to gain potions
    private float edgeMargin = 0.3f;

    public void Update()        // update ui on every frame
    {
        AutoGenerate();                 // auto generate potions based on upgrades
        potionsText.text = Mathf.FloorToInt((float)gameData.potions) + " potions";
        potionsPerSecText.text = PotionsPerSecond() + " potions/sec";
    }
   
    private void AutoGenerate()
    {
        tickTimer += Time.deltaTime;

        while (tickTimer >=1f)
        {
            tickTimer -= 1f;
            double amount = PotionsPerSecond();
            gameData.potions += amount;
            gameData.totalPotionsMade += amount;
        }
    }

    public void BrewPotion()        // make potion when cauldron clicked based on upgrade strength
    {
        if (heatManager.heat < heatThreshold)
        {
            double strength = ClickStrength();
            gameData.potions += strength;
            gameData.totalCauldronTaps++;
            gameData.totalPotionsMade += strength;
            heatManager.AddHeat();
            levelManager.AddEXP();
        }
    }

    public double ClickStrength()       // return value used for potions per click
    { 
        return 1 + gameData.clickUpgradeLevel;
    }

    public double PotionsPerSecond()        // return value used for potions per second
    {
        if (heatManager.isGoodTemp && !heatManager.isOverheated) 
        {
            return (gameData.orbUpgradeLevel + heatManager.potionBonusPerSecond);
        }

        else return gameData.orbUpgradeLevel;

    }

    public void UpdateUI()
    {
        potionsText.text = Mathf.FloorToInt((float)gameData.potions) + " potions";
        potionsPerSecText.text = PotionsPerSecond() + " potions/sec";
    }

    public void Spawn()     // spawn potion effect at random pos on button click
    {
        float x = Random.Range(edgeMargin, 1f - edgeMargin);
        float y = Random.Range(edgeMargin, 1f - edgeMargin);

        Vector3 worldPos = mainCamera.ViewportToWorldPoint(new Vector3(x, y, 0f));
        worldPos.z = 0f;

        Instantiate(potionIcon, worldPos, Quaternion.identity);
    }
}