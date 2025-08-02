using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextTranslator : MonoBehaviour
{
    [SerializeField]private Text _text;

    [SerializeField] private string textRus, textEng;

    [Header("Обновлять перевод при активации предмета")]
    [SerializeField] private bool updateOnEnable;


    private void OnEnable()
    {
        if(updateOnEnable)
            Translate();
    }

    private void OnBecameVisible()
    {
        if (updateOnEnable)
            Translate();
    }


    private void Start() => Translate();



    private void Translate()
    {
        _text.text = Settings.Language switch
        {
            Settings.Languages.Russian => textRus,
            Settings.Languages.English => textEng,
            _ => textRus
        };
    }



}
