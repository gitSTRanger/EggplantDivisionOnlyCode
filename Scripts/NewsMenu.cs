using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System;

public class NewsMenu : MonoBehaviour
{
    [SerializeField] private Text currentNewsText;

    [SerializeField] private GameObject textContainer, buttonMarker;


    [HideInInspector]public List<Text> newsFeed = new List<Text>();

    public delegate void UpdateNewsDelegate(NewsArticle article);
    public static UpdateNewsDelegate UpdateNews;

	[Header("Бегущая Строка")]
	[SerializeField] private HorizontalLayoutGroup newsLineContainer;
	[SerializeField] private RectTransform lineTextContainer;
	[SerializeField] private Text lineText;
	private Coroutine _runningAnimationCoroutine;


    public enum AllNewsList
    {
		StartMessage,

        Died,

        Famine,
        Famine1,
        Famine2,

        Sickness1,
        Sickness2,
        Sickness3,

        BuildEnded,

        Unemployment1,
        Unemployment2,
        Unemployment3,

		FirstSupermenApperance,
		AngrySupermens,

        PopulationDying,

        EggplantConquer,

        PresidentChanged,

		// TODO Сделать заготовки под ангеры
        AngerFamine,
        AngerSickness,
        AngerOverpopulation,
        AngerUnemployment,
        AngerMigrants,
        AngerSupermen,

        Racism, //ЧЕРЕП !!! пока не сделано

		BeginPandemic,
		Halfinfected,
		FullyInfected,
		CuredInfection,
		VaccineReward,

		// и тд...
	}

    /*
     NewsMenu.UpdateNews(new NewsArticle($"Нехватка продовольствия у {country.Name}",
						$"по нашим данным у страны осталось примерно <color=#fff>{Math.Round(country.TotalFood * country.ratio)}</color> тонн продовльствия" +
						$" на численность населения <color=#fff>{Math.Round(country.TotalPopulation) * country.ratio}</color> человек," +
						$"\nучитывая запросы общества на еду, в стране скоро начнеться проблема голода"));
     */

    public void Launch()
    {
        currentNewsText.text = string.Empty;
		lineText.text = string.Empty;
        UpdateNews = WriteNews;

		newsFeed.Add(currentNewsText);
    }


	public void LoadNewsFeed(List<string> loadedNews)
    {
		//GameDataManager.CURRENT_SLOT.NewsData.RemoveAll(str => string.IsNullOrEmpty(str)); // защита на всякий случай, автоудаление пустых лент новостей

        for (int i = 0; i < loadedNews.Count; i++)
        {
			currentNewsText.text = loadedNews[i];
			//если не последний элемент в списке, создать под следующий элемент новый текст
			if (i != loadedNews.Count -1) // -1 потому что индексация начинается с 0, а count с 1 (индекс 0 = 1 элемент)
				CreateNewText();
		}
    }

	public static void SetNewsTemplate(Country c, int newsType, params object[] args)
	{
		//Заготоуки
		int mortality = (int)Math.Round(c.TotalMortality * 100);

		var article = newsType switch
		{
			(int)AllNewsList.StartMessage =>
				new NewsArticle("<color=#0fd>Поздравляем с Приобретением Собственной Клеточной Лабаратории</color>",
			"\nтеперь вы можете синтезировать из клеток <color=#fff>абсолютно любые вещи</color>!" +
			"\n<color=#657579>P.S: это секретная эксперементальная технология, выданная лично вам для тестировки, не натворите ничего серьезного</color>"),

		(int)AllNewsList.Died =>
				new NewsArticle($"{c.Name} Прекращает Свое Существование",
					$"Срочное включение! полное вымерание населения в {c.Name}" +
					"\nОтныне страна числиться мертвой"),

			(int)AllNewsList.Famine =>
				new NewsArticle($"Голодная Забостовка в {c.Name}",
					"Сильная проблема голода. Смертность достигла" + $" {mortality}%" +
					"\nВ стране забостовка и жители не выходят на работу, уровень преступности вырос"),

			(int)AllNewsList.Famine1 =>
				new NewsArticle($"{c.Name}: Голодная Попытка Смена Власти",
					$"Власти бьют тревогу отправляя запросы на импорт" +
					$"\nправизии в разные инстанции. Смертность достигла {mortality}%" +
					$"\nЖители городов бастуют против власти, устраивая массовые беспределы, уровень преступности вырос"),

			(int)AllNewsList.Famine2 =>
				new NewsArticle($"Голодная Смерть в {c.Name}",
					"Смертность достигла" + $" {mortality}%" +
					"\nВ стране начался сущий ад, уровень преступности вырос" +
					"\nЖители устравивают погромы на улицах" +
					"\nГрабят и убивают за последнии крошки еды" +
					"\nДаже был зафиксирован случай каннибализма, в настоящее время" +
					"\nПреступник умер от голода в тюрьме"),

			(int)AllNewsList.Sickness1 =>
				new NewsArticle($"В {c.Name} Острая Нехватка Медицины",
					$"Президент {c.presidentName} сообщает о нехватки медицины в стране" +
					$"\nБольницы переполнены больными" +
					"\nСмертность достигла" + $" {mortality}%"),

			(int)AllNewsList.Sickness2 =>
				new NewsArticle($"Больницы Переполнены в {c.Name}",
					$"Острая нехватки медицины в стране" +
					$"\n <i>\"Мы не успеваем строить морги!\"</i>" +
					$"\n Сообщают строительные компании" +
					"\nСмертность достигла" + $" {mortality}%"),

			(int)AllNewsList.Sickness3 =>
				new NewsArticle($"Конец Медицины в {c.Name}",
					$"Президент {c.presidentName} сообщает о невозможности" +
					$"\nЗакрыть потребность в медицине в стране" +
					$"\n <i>\"Мы делаем все возможное что бы сократить смертность в стране" +
					$"\nНо у нас нет столько ресурсов\"</i>" +
					$"\n-{c.presidentName}"),

			(int)AllNewsList.BuildEnded =>
				new NewsArticle($"В {c.Name} Кончились Строй Материалы",
					$"Видимо не отстроить {c.Name} свою империю!" +
					$"\n<i>\"Людям негде жить, бездомных все больше\"</i>" +
					$"\n-{c.presidentName}" +
					$"\nЗафиксирован случай нелегально обжитого табора в лесополосе, но власти решили умолчать об инциденте"),

			(int)AllNewsList.Unemployment1 =>
				new NewsArticle($"{Math.Round(c.companies)} Компаний Массово Увольняют Сотрудников в {c.Name}",
					$"Из-за нехватки рабочего сырья в {c.Name}" +
					$"\nКомпании сделали единственное верное решение, увольнять сотрудников" +
					$"\nЛюди умирают от безделья"),

			(int)AllNewsList.Unemployment2 =>
				new NewsArticle($"Массовые Сокращения Рабочих в {c.Name}",
					$"Компании пошли под сокращения рабочих, из-за нехватки рабочего сырья" +
					$"\nЛюди умирают от безделья"),


			(int)AllNewsList.Unemployment3 =>
				new NewsArticle($"Нехватка Работы в {c.Name}",
					$"Из-за нехватки рабочего сырья в стране вылезла боком проблема нехватка работы" +
					$"\n<i>\"Рабочих много, а работы нет\"</i>" +
					$"\nСообщают Работодатели" +
					$"\nЛюди умирают от безделья"),

			(int)AllNewsList.PopulationDying =>
				new NewsArticle($"Вымирание в {c.Name}",
					$"Срочное включение! Смертность в {c.Name} Достигла {mortality}%" +
					$"\n<i>\"Страна в Красной Книге! я планирую уйти в отставку\"</i>" +
					$"\n- Президент {c.presidentName}"),

			(int)AllNewsList.EggplantConquer =>
				new NewsArticle($"{c.Name} Теперь Огород",
					$"Баклажановые люди вытеснили коренное население {c.Name}" +
					$"\nОфициальный подсчет людей баклажанов {Math.Round((double)args[0] * 100)}% из всего населения"),
					
			(int)AllNewsList.PresidentChanged =>
				new NewsArticle($"Переворот Власти в {c.Name}",
					$"Срочное включение!" +
					$"\nНародное недовольства властью достигло своего апогея!" +
					$"\n{args[0]} сместили с поста президента" +
					$"\nНа его место поставили нового правителя из народа {args[1]}"),

					(int)AllNewsList.FirstSupermenApperance =>
		new NewsArticle($"Супер Способности у людей в {c.Name}",
			$"Последние поставки еды были крайне странными, " +
			$"\nу некоторых людей появились супер способности" +
			$"\nТакие супер люди умеют летать и только..."),

			(int)AllNewsList.AngrySupermens =>
		new NewsArticle($"Злые Суперы Против {c.Name}",
			$"Срочное включение! Супермены ломают города!" +
			$"\nУже полюбившиеся населению супермэны, вдруг встали на темную сторону" +
			$"\nНам поступает информация об ограблениях банков суперами" +
			$"\nА так же ужасающие новости о пинг понге машинами на трассах" +
			$"\nИ лазерными шоу обрушающие небоскребы!"),

			(int)AllNewsList.BeginPandemic =>
		new NewsArticle($"Эпидемия \"{((CountryInfection) args[0]).Name}\" в {c.Name}",
			$"Срочное включение!" +
			//Эта непонятная, запутанная халабуда выводит в процент зараженных
			$"\nв настоящее время число зараженных ({Math.Round(((CountryInfection)args[0]).fractionInfected * 100, 2)}%)"),

			(int)AllNewsList.Halfinfected =>
		new NewsArticle($"Пандемия \"{((CountryInfection)args[0]).Name}\" в {c.Name}",
			$"Срочное включение!" +
			//Эта непонятная, запутанная халабуда выводит в процент зараженных
			$"\nв настоящее время число зараженных больше проловины населения ({Math.Round(((CountryInfection)args[0]).fractionInfected * 100, 2)}%)" +
			$"\nВласти страны обьявили Карантин <i>\"Никому не выходить из своих квартир!\"</i>" +
			//$"\nСмертность достигла" + $" {mortality}%" + //смертность не меняеться от % заражения
			$"\nБольницы переполнены"),

			(int)AllNewsList.FullyInfected =>
		new NewsArticle($"<b>СПАСИТЕ НАС!</b> {c.Name}",
			$"Срочное включение!" +
			//Эта непонятная, запутанная халабуда выводит в процент зараженных
			$"\nКарантин не помог остановить распространение \"{((CountryInfection)args[0]).Name}\"" +
			$"Зараженных в {c.Name} ({Math.Round(((CountryInfection)args[0]).fractionInfected * 100, 2)}%)" +
			$"\n<i>\"Срочно требуется вакцина!\"</i>" +
			//$"\nСмертность достигла" + $" {mortality}%" + //смертность не меняеться от % заражения
			$"\nБольницы переполнены, зараженные массово повылазили на улицы убивая друг друга" +
			$"\nПроисходящее напоминает фильм ужасов о конце света!"),

			(int)AllNewsList.CuredInfection =>
		new NewsArticle($"{c.Name}: Вирус \"{ ((CountryInfection)args[0]).Name }\" Полностью Излечен",
			$"Отмена Карантина!" +
			$"\n<i>\"Благодаря вакцине, мы полностью излечили ({ ((CountryInfection)args[0]).Name })\"</i>" +
			$"\n-{c.presidentName}"),

			(int)AllNewsList.VaccineReward =>
		new NewsArticle($"<color=#FFD440>Получено Вознаграждение от {c.Name}</color>",
			$"Вы получили {args[0]} денег" +
			$"\n<i>\"Ваша вакцина просто чудо, нам удалось полностью излечить {((CountryInfection)args[1]).Name}\"</i>" +
			$"\n-{c.presidentName}"),

			_ => new NewsArticle($"<color=#ff0>!!! Неизвестная заготоука новостей с номером {newsType} !!!</color>", "")
		};

		UpdateNews(article);
	}

	public void WriteNews(NewsArticle article)
    {
        if (currentNewsText.text.Length > 6000)
            CreateNewText();

		buttonMarker.SetActive(true);

        currentNewsText.text = "<color=#fff> •" + article.Title + "</color>" +
            $"\n<size={currentNewsText.fontSize - 10}><i>" + article.Description + "</i></size>\n\n" + currentNewsText.text;


		lineText.text += " | " + article.Title + " |";
		_runningAnimationCoroutine	= StartCoroutine(RunningLineAnimation());
    }


    private void CreateNewText()
    {
        Text newText = Instantiate(currentNewsText, textContainer.transform);
        newsFeed.Add(newText);

        //Настройка нового текста
        newText.text = string.Empty;
        newText.name = "New Text";
        newText.transform.SetAsFirstSibling();

        currentNewsText = newText;
    }

	private IEnumerator RunningLineAnimation()
    {
		if (_runningAnimationCoroutine != null)
			StopCoroutine(_runningAnimationCoroutine);


		newsLineContainer.padding.left = (int)lineTextContainer.rect.width;
		newsLineContainer.enabled = false;
		newsLineContainer.enabled = true;

		while (newsLineContainer.padding.left > lineTextContainer.rect.width * -1)
		{
			yield return new WaitForSeconds(.01f);
			RectOffset tempPadding = new RectOffset(
		newsLineContainer.padding.left,
		newsLineContainer.padding.right,
		newsLineContainer.padding.top,
		newsLineContainer.padding.bottom);

			tempPadding.left -= 3;

			newsLineContainer.padding = tempPadding;

		}

		lineText.text = "";
		_runningAnimationCoroutine = null;

	}

	

}


[System.Serializable]
public class NewsArticle
{
    public string Title;
    public string Description;

    public NewsArticle(string title, string description)
    {
        Title = title;
        Description = description;
    }
}