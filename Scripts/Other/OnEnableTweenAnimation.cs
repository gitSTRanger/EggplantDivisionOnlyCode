using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnEnableTweenAnimation : MonoBehaviour
{
    [Header("Анимация")]
    [SerializeField] private float tweenTime;
    [SerializeField] private LeanTweenType tweenType;
    [SerializeField] private Vector3 startAnimationPos;

    private void OnEnable()
    {
        RectTransform rect = GetComponent<RectTransform>();
        Vector3 targetPos = rect.localPosition;
        transform.position = startAnimationPos;
        rect.LeanMoveLocal(targetPos, tweenTime).setEase(tweenType);
    }
}
