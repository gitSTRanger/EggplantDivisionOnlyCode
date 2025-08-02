using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DebugSlider : MonoBehaviour
{
    [SerializeField] private Text counterText;
    private Slider slider;


    private void Start()
    {
        slider = GetComponent<Slider>();

        GameBootstrap.OnUpdate += UpdateCounter;
    }


    private void UpdateCounter() => counterText.text = slider.value.ToString();
    

}
