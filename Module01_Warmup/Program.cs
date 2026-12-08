using System;

namespace Module01_Warmup;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "FinTrack — Автономный валидатор Луна";

        // Пакет тестовых данных для верификации алгоритма Луна
        string[] testCards = {
            "2200 7001 2345 6781", // Валидная карта Мир
            "4111 1111 1111 1111", // Валидная карта Visa
            "4111 1111 1111 1112", // Невалидная (ошибка контрольной цифры)
            "4111 1111 111A 1111"  // Невалидная (посторонний буквенный символ)
        };

        foreach (string card in testCards)
        {
            bool isValid = IsValidCardNumber(card);
            Console.WriteLine($"Анализ карты: {card,-22} -> {(isValid ? "VALID" : "INVALID")}");
        }
    }

    public static bool IsValidCardNumber(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber)) return false;

        // TODO: 1. Выполнить замену пробелов и дефисов через строковый метод Replace.
        string cleaned = cardNumber.Replace(" ", "").Replace("-", "");

        // TODO: 2. Проверить промышленный лимит длины номера (строго от 13 до 19 символов).
        if (cleaned.Length < 13 || cleaned.Length > 19)
        {
            return false;
        }

        int sum = 0;
        bool isSecondDigit = false;

        // TODO: 3. Реализовать цикл for справа налево. Переводить char в int через разность кодировок (c - '0').
        for (int i = cleaned.Length - 1; i >= 0; i--)
        {
            char c = cleaned[i];

            // TODO: 4. Внутри цикла проверять, является ли символ цифрой. Если нет — немедленно вернуть false.
            if (c < '0' || c > '9')
            {
                return false;
            }

            int digit = c - '0';

            // TODO: 5. Удваивать каждую вторую цифру. Если результат умножения > 9, вычитать из него 9.
            if (isSecondDigit)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit -= 9;
                }
            }

            sum += digit;
            isSecondDigit = !isSecondDigit;
        }

        // TODO: 6. Проверить, что итоговая контрольная сумма математически кратна 10 (sum % 10 == 0).
        return sum % 10 == 0;
    }
}