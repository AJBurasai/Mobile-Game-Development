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
    public float overheatThreshold = 0.8f;      // penalty starts at or above this percent 
    public float coolantReduction = 0.4f;       // heat removed by one coolant

    [Header("Penalty")]
    public float potionDecayPerSecond = 0.02f;  // fraction of potions lost per second while overheated

    [Header("UI")]
    public Slider heatSlider;
    public Image heatFill;                      // the Fill image inside the slider
    public Color normalColor = new Color(1f, 0.6f, 0.1f);
    public Color overheatColor = Color.red;

    private bool wasOverheated;
    private float heat;

    public bool IsOverheated => heat >= overheatThreshold;
    public float Heat => heat;      // for flame controller

    void Update()
    {
        heat = Mathf.Max(0f, heat - decayPerSecond * Time.deltaTime);       // decay over time

        if (IsOverheated)               // penalty: potions decay while overheated
        {
            double loss = clickerController.gameData.potions * potionDecayPerSecond * Time.deltaTime;
            clickerController.gameData.potions = System.Math.Max(0, clickerController.gameData.potions - loss);
        }

        if (IsOverheated && !wasOverheated)
        {
            Haptics.Impact(Haptics.Style.Heavy);
            clickerController.gameData.totalTimesOverheated++;
        }
        wasOverheated = IsOverheated;
        RefreshMeter();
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

    void RefreshMeter()
    {
        heatSlider.value = heat;
        heatFill.color = IsOverheated ? overheatColor : normalColor;
    }
}