using UnityEngine;
using UnityEngine.UI;

public class DemoController : MonoBehaviour
{
    public LiquidAnimationController liquid;
    public Slider fillSlider;
    public Slider inclinationSlider;
    public Text fillText;
    public Text inclinationText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        liquid.fillAmount = fillSlider.value;
        liquid.originalInclination = 90 - inclinationSlider.value;

        fillText.text = (liquid.fillAmount * 100f).ToString("F0") + "%";
        inclinationText.text = (liquid.originalInclination).ToString("F0") + "°";
    }
}
