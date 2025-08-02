using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;

public class VerticalSwipeScroll : MonoBehaviour, IEndDragHandler
{
    

    private int maxPage;
    private int currentPage;
    private Vector3 targetPos;
    [SerializeField] private Vector3 pageStep;
    public RectTransform contentRect;

    public float TweenTime;
    [SerializeField] private LeanTweenType tweenType;

    private float dragThreshould; // порог перетаскивания

    [Header("Панель Навигации")]
    [SerializeField] private bool enableNavBar;
    [Header("Контейнер для кружочков")]
    [SerializeField] private GameObject navigationBar;
    [SerializeField] private Image navCirclePref;
    [SerializeField] private Color unselectColor, selectColor;
    private List<Image> navigationCircles = new();

    // Публичные поля для гета
    public int MaxPage { get => maxPage; }
    public int CurrentPage { get => currentPage; }

    private void Awake()
    {
        maxPage = contentRect.transform.childCount;
        currentPage = 1;
        targetPos = contentRect.localPosition;
        dragThreshould = Screen.width / 15;

        DrawNavigationBar();
    }

    private void DrawNavigationBar()
    {
        if (!enableNavBar)
            return;

        navigationCircles.Add(navCirclePref);

        for (int i = 1; i < maxPage; i++)
            navigationCircles.Add(Instantiate(navCirclePref, navigationBar.transform));

        UpdateNavigationBar();
    }


    private void UpdateNavigationBar()
    {
        if (!enableNavBar)
            return;

        foreach (var circle in navigationCircles)
            circle.color = unselectColor;

        navigationCircles[currentPage -1].color = selectColor;
    }

    public void Next()
    {
        if(currentPage < maxPage)
        {
            currentPage++;
            targetPos += pageStep;
            MovePage();
            UpdateNavigationBar();
        }
    }

    public void Previous()
    {
        if(currentPage > 1)
        {
            currentPage--;
            targetPos -= pageStep;
            MovePage();
            UpdateNavigationBar();
        }
    }

    private void MovePage()
    {
        contentRect.LeanMoveLocal(targetPos, TweenTime).setEase(tweenType);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (Mathf.Abs(eventData.position.y - eventData.pressPosition.y) > dragThreshould)
        {
            if (eventData.position.y > eventData.pressPosition.y) Next();
            else Previous();
        }
        else MovePage();
    }
}
