using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Settings
{
    public enum Languages
    {
        Russian,
        English,
    }

    public static Languages Language = Languages.Russian;

    public static int MAX_EGGPANT_CELLS_POOl_SIZE = 100;

    public static bool EnabledSounds = true;
    public static bool EnableNum = true; //включить всплывающие цифры
    public static bool EnableTapWave = true; // включить искажение пространства при тапах
}
