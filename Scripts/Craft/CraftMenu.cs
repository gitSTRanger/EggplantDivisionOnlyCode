using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class CraftMenu : MonoBehaviour
{
    [Header("       Вкладки и их содержимое")]
    public List<Tab> Tabs = new List<Tab>();

    private List<string> DropdownOptions = new List<string>();


    [Space(20)]
    [Header ("      Ссылки на обьекты")]
    [SerializeField]private Dropdown tabsChanger;


    [SerializeField] private GameObject menuObj, contentMenu;
    [SerializeField] private Recipe RecipePrefab;

    [SerializeField] private Text _ingredientHintText;

    public delegate void SetIngredientHintText(SimpleIngradientItem ingredient);
    public static SetIngredientHintText ShowIngedientName;


    private Coroutine _currentHintCoroutine, _OpenTabCoroutine, _OpenAllRecipeCoroutine;

    public delegate void UpdateTabCraftsDelegate();
    public static UpdateTabCraftsDelegate UpdateTabCrafts;

    public delegate void UpdateAllRecipesDelegate();
    public static UpdateAllRecipesDelegate UpdateAllRecipes;

    private bool hasRecipesSpawned;
   
    [Header("Доп Меню Создания")]
    [SerializeField] private GameObject virusMenu, vaccineMenu;
    public delegate void OpenVirusMenuDelegate();
    public delegate void OpenVaccineMenuDelegate();
    public static OpenVirusMenuDelegate OpenVirusMenu;
    public static OpenVaccineMenuDelegate OpenVaccineMenu;

    

    private void Awake()
    {

        CloseCraftMenu();

        ShowIngedientName = ShowItemNameHint;

        UpdateAllRecipes = null;
        UpdateTabCrafts = UpdateCraftInTab;

        OpenVirusMenu = () => virusMenu.SetActive(true);
        OpenVaccineMenu = () => vaccineMenu.SetActive(true);

        Division.OnDivision += UpdateTabCrafts.Invoke;
    }

    public void Launch()
    {
        StartCoroutine(SpawnRecipes());
        UpdateDropDownTabList();
    }

    private void UpdateCraftInTab()
    {
        if (tabsChanger.value == DropdownOptions.Count - 1)
        {
            UpdateAllRecipes();
            return;
        }


        Tab tab = Tabs[tabsChanger.value];


        for (int i = 0; i < tab.recipes.Count; i++)
            tab.recipes[i].UpdateIngredients();
    }



    private void ShowItemNameHint(SimpleIngradientItem ingredient)
    {
        _ingredientHintText.transform.position = ingredient.transform.position;
        _ingredientHintText.text = ingredient.item.Name;

        if(_currentHintCoroutine != null)
            StopCoroutine(_currentHintCoroutine);

        _currentHintCoroutine = StartCoroutine(NameHintAnimation());
    }

    private IEnumerator NameHintAnimation()
    {
        _ingredientHintText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2);
        _ingredientHintText.gameObject.SetActive(false);
        _currentHintCoroutine = null;
    }


    public void UpdateDropDownTabList()
    {
        int backValue = tabsChanger.value;

        tabsChanger.ClearOptions();
        DropdownOptions.Clear();


        foreach (var elem in Tabs)
            DropdownOptions.Add(elem.Name);


        string allRecipesTabName = Settings.Language switch
        {
            Settings.Languages.Russian => "<color=#B08364>Все крафты</color>",
            Settings.Languages.English => "<color=#B08364>All Recipes</color>",
            _ => "<color=#B08364>Все крафты</color>",
        };
        DropdownOptions.Add(allRecipesTabName);



        tabsChanger.AddOptions(DropdownOptions);

        //задаем иконки
        for (int i = 0; i < tabsChanger.options.Count - 1; i++)
            tabsChanger.options[i].image = Tabs[i].tabIcon;


        tabsChanger.value = backValue;

    }


    

    public void OpenCraftMenu()
    {
        if (!hasRecipesSpawned) // нельзя открыть пока полностью не заспавняться обьекты рецептов
            return;

        menuObj.SetActive(true);


        if (tabsChanger.value == DropdownOptions.Count - 1)
            tabsChanger.value = 0;

        if (_OpenTabCoroutine != null)
            StopCoroutine(_OpenTabCoroutine);

        _OpenTabCoroutine = StartCoroutine(OpenExistingTab(Tabs[tabsChanger.value]));

    }
    public void CloseCraftMenu() => menuObj.SetActive(false);





    private IEnumerator OpenExistingTab(Tab tab)
    {
        tab.UpdateRecipes.Invoke();

        if (_OpenAllRecipeCoroutine != null)
            StopCoroutine(_OpenAllRecipeCoroutine);

        yield return null;

        
        foreach (var _tab in Tabs)
        {
            foreach (var obj in _tab.recipes)
                obj.gameObject.SetActive(false);
        }

        foreach (var obj in tab.recipes)
        {
            yield return new WaitForSeconds(.2f);
            obj.gameObject.SetActive(true);

            //эта строчка не нужна, тк анимация срабатывает в OnEnable в самом Recipe 
            //obj.Flip = obj.StartCoroutine(obj.FlipAnimation());
        }
        _OpenTabCoroutine = null;
    }

    private IEnumerator OpenAllRecipesTab()
    {
        if(_OpenTabCoroutine != null)
            StopCoroutine(_OpenTabCoroutine);

        for (int i = 0; i < contentMenu.transform.childCount; i++)
        {
            yield return new WaitForSeconds(.1f);
            contentMenu.transform.GetChild(i).gameObject.SetActive(true);
        }

        _OpenAllRecipeCoroutine = null;

    }
    public void ChangeTab()
    {
        if (_OpenTabCoroutine != null)
            StopCoroutine(_OpenTabCoroutine);

        //если открыта вкладка "Все крафты"
        if (tabsChanger.value == DropdownOptions.Count - 1)
        {

            if (_OpenAllRecipeCoroutine != null)
                StopCoroutine(_OpenAllRecipeCoroutine);

            _OpenAllRecipeCoroutine = StartCoroutine(OpenAllRecipesTab());
            return;
        }

        _OpenTabCoroutine = StartCoroutine(OpenExistingTab(Tabs[tabsChanger.value]));
    }

 

    private IEnumerator SpawnRecipes()
    {

        Recipe recipeObj;

        foreach (var tab in Tabs)
        {
            tab.UpdateRecipes = null;
            yield return null;

            for (int i = 0; i < tab.items.Count; i++)
            {
                
                recipeObj = Instantiate(RecipePrefab, contentMenu.transform.position, Quaternion.identity, contentMenu.transform);
                recipeObj.craftItem = tab.items[i];

                tab.recipes.Add(recipeObj);
                tab.UpdateRecipes += tab.recipes[i].UpdateIngredients;

                yield return null;
            }
        }

        hasRecipesSpawned = true;
        //_OpenTabCoroutine = StartCoroutine(OpenExistingTab(Tabs[0]));
    }


   
}




[System.Serializable]
public class Tab
{
    public string Name
    {
        get
        {
            if (Settings.Language == Settings.Languages.English)
                return NameEng;

            return NameRus;
        }
    }
    public string NameRus, NameEng;

    public delegate void UpdateAllRecipes();
    public UpdateAllRecipes UpdateRecipes;

    [Space (20)]
    public Sprite tabIcon;

    public List<Item> items = new List<Item>();

    [HideInInspector]public List<Recipe> recipes;


    
}