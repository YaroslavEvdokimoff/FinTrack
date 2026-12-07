using System;

namespace Module01_Warmup;

// TODO: 1. Объявить перечисление ClientStatus со значениями PhysicalPerson и LegalEntity
enum ClientStatus
{
    PhysicalPerson,
    LegalEntity
}

// TODO: 2. Спроектировать классическую структуру Invoice
// Поля: InvoiceId (строка), Amount (число decimal), Status (тип ClientStatus)
struct Invoice
{
    public string InvoiceId;
    public decimal Amount;
    public ClientStatus Status;
}

// TODO: 3. Спроектировать в одну строку позиционную record struct с именем TaxBonus
// Параметры в конструкторе: string BonusId, decimal Amount
record struct TaxBonus(string BonusId, decimal Amount);

internal class WarmupStructs
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Сравнение struct и record struct — Практика";

        // === ЧАСТЬ 1. Работа с классической struct ===
        // TODO: 4. Создать экземпляр структуры Invoice. 
        // Присвоить полям значения: ID -> "Чек-2026/01", Сумма -> 50000, Статус -> Юридическое лицо (LegalEntity).
        Invoice textInvoice;
        textInvoice.InvoiceId = "Чек-2026/01";
        textInvoice.Amount = 50000m;
        textInvoice.Status = ClientStatus.LegalEntity;

        Console.WriteLine("--- Вывод классической struct ---");
        // TODO: 5. Напечатать объект textInvoice напрямую через Console.WriteLine и посмотреть на результат.
        Console.WriteLine(textInvoice);

        // TODO: 6. Напечатать данные красиво, обращаясь к полям структуры вручную через точку.
        Console.WriteLine($"Чек: {textInvoice.InvoiceId}, Сумма: {textInvoice.Amount:N2} ₽, Статус: {textInvoice.Status}");

        // === ЧАСТЬ 2. Работа с современной record struct ===
        // TODO: 7. Создать экземпляр record struct TaxBonus с именем bonus.
        // Передать в конструктор параметры: ID бонуса -> "БНС-01", Сумма вычета -> 10000.
        TaxBonus bonus = new TaxBonus("БНС-01", 10000m);

        Console.WriteLine("\n--- Вывод современной record struct ---");
        // TODO: 8. Напечатать объект bonus напрямую через Console.WriteLine и сравнить с выводом классической struct.
        Console.WriteLine(bonus);

        // === ЧАСТЬ 3. Финтех-расчет ===
        decimal totalRevenue = textInvoice.Amount;
        decimal rawTax = 0m;
        decimal finalTax = 0m;

        Console.WriteLine("\n--- ИТОГОВЫЙ ФИНАНСОВЫЙ РАСЧЕТ ---");
        // TODO: 9. Реализовать расчет налога по чеку textInvoice:
        // Если статус PhysicalPerson — налог составляет 4% от суммы чека.
        // Если LegalEntity — налог составляет 6% от суммы чека.
        if (textInvoice.Status == ClientStatus.PhysicalPerson)
        {
            rawTax = totalRevenue * 0.04m;
        }
        else if (textInvoice.Status == ClientStatus.LegalEntity)
        {
            rawTax = totalRevenue * 0.06m;
        }

        // TODO: 10. Уменьшить полученный налог на сумму налогового вычета из объекта bonus.
        // Если вычет больше налога — итоговый налог (finalTax) должен стать равен 0 (не уходить в минус).
        finalTax = rawTax - bonus.Amount;
        if (finalTax < 0m)
        {
            finalTax = 0m;
        }

        // TODO: 11. Вывести на экран итоговые показатели: Базовый налог, Сумму вычета и Сумму к уплате.
        Console.WriteLine($"Базовый налог:   {rawTax:N2} ₽");
        Console.WriteLine($"Сумма вычета:    {bonus.Amount:N2} ₽");
        Console.WriteLine($"Сумма к уплате:  {finalTax:N2} ₽");

        Console.ReadLine();
    }
}