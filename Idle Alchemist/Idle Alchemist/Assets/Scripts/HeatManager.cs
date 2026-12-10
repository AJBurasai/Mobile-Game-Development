using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeatManager : MonoBehaviour
{
    /* Handles the cauldron heat meter, overheat penalty and coolant use */

    public ClickerController clickerController;
    public UpgradesManager upgradesManager;

    [Header("Heat")]
    public float heatPerTap = 0.03f;            // heat added per tap (heat runs 0 to 1)
    public float decayPerSecond = 0.05f;        // heat lost per second on its own
    public float overheatThreshold = 0.75f;      // penalty starts at or above this percent 
    public float goodTempThreshold = 0.25f;
    public float coolantReduction = 0.5f;       // heat removed by one coolant

    [Header("Penalty")]
    public float potionDecayPerSecond = 0.02f;  // fraction of potions lost per second while overheated

    [Header("Bonus")]
    public float potionBonusPerSecond = 1f;     // bonus potions made per second while at good temp

    [Header("UI")]
    public Slider heatSlider;
    public Image heatFill;                      // the Fill image inside the slider
    public Color normalColour = Color.orange;
    public Color overheatColour = Color.red;
    public Color tooCoolColour = Color.lightYellow;
    public TextMeshProUGUI potionText;
    public GameObject overheatedText;
    public TextMeshProUGUI perSecondText;

    private bool wasOverheated;
    private bool wasGoodTemp;

    public float heat;
    public bool isOverheated => heat >= overheatThreshold;
    public bool isGoodTemp => heat >= goodTempThreshold;

    void Update()
    {
        heat = Mathf.Max(0f, heat - decayPerSecond * Time.deltaTime);       // decay over time

        if (isOverheated)               // potions decay while overheated
        {
            double loss = clickerController.gameData.potions * potionDecayPerSecond * Time.deltaTime;
            clickerController.gameData.potions = System.Math.Max(0, clickerController.gameData.potions - loss);
        }

        if (isOverheated && !wasOverheated)     // haptics and stats counter only fires once 
        {
            Haptics.Impact(Haptics.Style.Heavy);
            clickerController.gameData.totalTimesOverheated++;
        }

        if (isGoodTemp && !wasGoodTemp)
        {
            Haptics.Impact(Haptics.Style.Light);
        }

        wasOverheated = isOverheated;
        wasGoodTemp = isGoodTemp;
        RefreshMeter();         // refresh ui
    }

    public void AddHeat()
    {
        heat = Mathf.Min(1f, heat + heatPerTap);
    }

    public void UseCoolant() 
    {
        if (heat <= 0f) return;              
        if (!upgradesManager.UseIceSpell()) return; // can't afford it, so nothing happens

        heat = Mathf.Max(0f, heat - coolantReduction);
        Haptics.Impact(Haptics.Style.Light);
        RefreshMeter();
    }

    public void RefreshOnLoad()
    {
        RefreshMeter();
    }
    void RefreshMeter()
    {
        heatSlider.value = heat;

        if (isGoodTemp)
        {
            heatFill.color = isOverheated ? overheatColour : normalColour;
        }
        else heatFill.color = tooCoolColour;

        potionText.color = isOverheated ? Color.red : Color.white;

        if (!isOverheated)
        {
            perSecondText.color = isGoodTemp ? Color.green : Color.white;
        }
        else perSecondText.color = Color.white;
            overheatedText.SetActive(isOverheated);
    }
}