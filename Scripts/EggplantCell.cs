using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EggplantCell : MonoBehaviour
{

    [SerializeField] private LeanTweenType animationType;
    [Range(0.3f, 1)]
    [SerializeField] private float speedPerSecond;

    private SpriteRenderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    private void Grow()
    {
        // цвет
        _renderer.color = new Color(1, 1, 1, 0);
        LeanTween.color(gameObject, Color.white, speedPerSecond / 2);

        // размер
        Vector3 targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
        LeanTween.scale(gameObject, targetScale, speedPerSecond).setEase(animationType);
    }

    

    private void ResetCell()
    {

        Grow();

        //set start position
        transform.position = new Vector3(Random.Range(-.5f, .5f), Random.Range(-.5f, .5f), 0);

        Vector3 randomAngle = new Vector3(0, 0, Random.Range(0, 180));
        transform.eulerAngles = randomAngle;

        //сброс настроек до обычной клетки, а не раковой
    }



    private void OnEnable() => ResetCell();

    
    
   
}
