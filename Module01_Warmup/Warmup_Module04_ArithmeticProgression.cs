using System;

namespace Module01_Warmup;

public class ArithmeticProgression
{
    // 1. Приватные поля только для чтения
    private readonly int _start;
    private readonly int _step;

    // 2. Конструктор для инициализации полей при создании объекта
    public ArithmeticProgression(int start, int step)
    {
        _start = start;
        _step = step;
    }

    /// <summary>
    /// Генерирует массив элементов арифметической прогрессии.
    /// </summary>
    public int[] Generate(int count)
    {
        // 3. Проверка валидности количества элементов
        if (count <= 0)
        {
            return Array.Empty<int>();
        }

        // 4. Инициализация массива нужного размера
        int[] result = new int[count];

        // 5. Заполнение массива по формуле прогрессии
        // Индекс i в массиве начинается с 0, что соответствует (n - 1) в математической формуле
        for (int i = 0; i < count; i++)
        {
            result[i] = _start + i * _step;
        }

        // 6. Возврат готового массива
        return result;
    }
}

internal class Progression
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Мой первый класс: Арифметическая прогрессия";

        Console.WriteLine("=== ТЕСТ 1: Прогрессия с ростом (Старт: 2, Шаг: 3) ===");
        // 7. Создаём первый экземпляр объекта
        ArithmeticProgression prog1 = new ArithmeticProgression(2, 3);
        
        // 8. Генерируем 5 элементов и выводим через разделитель
        int[] sequence1 = prog1.Generate(5);
        Console.WriteLine($"Результат: {string.Join(", ", sequence1)}"); // Выведет: 2, 5, 8, 11, 14


        Console.WriteLine("\n------------------------------------------------\n");


        Console.WriteLine("=== ТЕСТ 2: Убывающая прогрессия (Старт: 10, Шаг: -2) ===");
        // 9. Создаём второй независимый экземпляр с другими параметрами
        ArithmeticProgression prog2 = new ArithmeticProgression(10, -2);
        
        // 10. Генерируем 6 элементов и выводим результат
        int[] sequence2 = prog2.Generate(6);
        Console.WriteLine($"Результат: {string.Join(", ", sequence2)}"); // Выведет: 10, 8, 6, 4, 2, 0

        Console.ReadLine();
    }
}
