using System.Collections.Generic;
using UnityEngine.UI;
using System.Reflection;
using UnityEngine;
using System;


public class DebugCommandLine : MonoBehaviour
{
    public InputField inputField;
    public Text outputText;  // Для отображения результатов
    public Country TargetCountry; // Объект, у которого есть метод Tick()

    private Dictionary<string, int> variables = new Dictionary<string, int>(); // Словарь для хранения переменных

    void Start()
    {
        // Подписываемся на событие отправки текста в InputField
        //inputField.OnSubmit.AddListener(HandleInput);
        
        // Убеждаемся, что outputText назначен
        if (outputText == null)
        {
            Debug.LogError("Output Text is not assigned!");
        }

        // Убеждаемся, что targetObject назначен
        if (TargetCountry == null)
        {
            Debug.LogError("Target Object is not assigned!");
        }
    }

    public void EnterCommand() => HandleInput(inputField.text);

    void HandleInput(string input)
    {
        // Очищаем поле ввода
        inputField.text = "";

        // Разделяем ввод на части (команда и аргументы)
        string[] parts = input.Split(' ');

        // Обрабатываем команду
        switch (parts[0].ToLower())
        {
            case "tick":
                TickCommand();
                break;
            case "update":
                TickCommand();
                break;
            case "add":
                AddCommand(parts);
                break;
            case "set":
                SetCommand(parts);
                break;
            default:
                DisplayOutput("Unknown command: " + parts[0]);
                break;
        }
    }

    // Вызов метода Tick()

   public void TickCommand()
    {
        // (Твой существующий код для TickCommand)
        DisplayOutput("Simulation has been updated!");
        TargetCountry.Tick();
    }

    void AddCommand(string[] parts)
    {
        if (parts.Length != 3)
        {
            DisplayOutput("Usage: add [variable] [value]");
            return;
        }

        string variableName = parts[1];
        if (!double.TryParse(parts[2], out double valueToAdd))
        {
            DisplayOutput("Invalid value: " + parts[2]);
            return;
        }

        FieldInfo fieldInfo = typeof(Country).GetField(variableName);
        if (fieldInfo != null && fieldInfo.FieldType == typeof(double))
        {
            double currentValue = (double)fieldInfo.GetValue(TargetCountry);
            fieldInfo.SetValue(TargetCountry, currentValue + valueToAdd);
            DisplayOutput(variableName + " = " + fieldInfo.GetValue(TargetCountry));
        }
        else
        {
            DisplayOutput("Variable " + variableName + " not found or is not an integer.");
        }
    }

    void SetCommand(string[] parts)
    {
        if (parts.Length != 3)
        {
            DisplayOutput("Usage: set [variable] [value]");
            return;
        }

        string variableName = parts[1];
        if (!double.TryParse(parts[2], out double valueToSet))
        {
            DisplayOutput("Invalid value: " + parts[2]);
            return;
        }

        FieldInfo fieldInfo = typeof(Country).GetField(variableName);
        if (fieldInfo != null && fieldInfo.FieldType == typeof(double))
        {
            fieldInfo.SetValue(TargetCountry, valueToSet);
            DisplayOutput(variableName + " = " + fieldInfo.GetValue(TargetCountry));
        }
        else
        {
            DisplayOutput("Variable " + variableName + " not found or is not an integer.");
        }
    }

    // Отображение текста в поле вывода
    void DisplayOutput(string text)
    {
        outputText.text += text + "\n";
    }


    public void ClearOutput()
    {
        outputText.text = "";
    }
}
