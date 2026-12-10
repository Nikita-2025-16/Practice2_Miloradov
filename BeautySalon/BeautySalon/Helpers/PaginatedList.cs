// Підключаємо простір імен Entity Framework Core для доступу до асинхронних методів CountAsync та ToListAsync
using Microsoft.EntityFrameworkCore;

// Оголошуємо простір імен для допоміжних класів нашого проєкту
namespace BeautySalon.Helpers;

// Оголошуємо узагальнений клас PaginatedList (може працювати з будь-яким типом T), який успадковує стандартний List<T>
public class PaginatedList<T> : List<T>
{
    // Властивість для зберігання номера поточної сторінки (доступна для читання всім, для запису - лише в цьому класі)
    public int PageIndex { get; private set; }
    // Властивість для зберігання загальної кількості сторінок
    public int TotalPages { get; private set; }
    // Властивість для зберігання загальної кількості всіх знайдених записів у базі даних
    public int TotalCount { get; private set; }

    // Конструктор класу, який приймає список елементів поточної сторінки, загальну кількість записів, номер сторінки та розмір сторінки
    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        // Зберігаємо переданий номер поточної сторінки
        PageIndex = pageIndex;
        // Обчислюємо загальну кількість сторінок: ділимо загальну кількість записів на розмір сторінки і заокруглюємо вгору (Math.Ceiling)
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        // Зберігаємо загальну кількість знайдених записів
        TotalCount = count;

        // Додаємо передані елементи (записи) у поточний список (оскільки клас успадковує List<T>)
        AddRange(items);
    }

    // Обчислювана булева властивість, яка повертає true, якщо існує попередня сторінка (поточна сторінка більша за 1)
    public bool HasPreviousPage => PageIndex > 1;
    // Обчислювана булева властивість, яка повертає true, якщо існує наступна сторінка (поточна сторінка менша за загальну кількість)
    public bool HasNextPage => PageIndex < TotalPages;

    // Статичний асинхронний фабричний метод для створення об'єкта PaginatedList із запиту IQueryable
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        // Асинхронно рахуємо загальну кількість записів, які відповідають умовам запиту (без їх завантаження)
        var count = await source.CountAsync();
        // Асинхронно завантажуємо лише потрібні елементи: пропускаємо записи попередніх сторінок (Skip) і беремо записи поточної (Take)
        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
        // Повертаємо новий екземпляр PaginatedList із завантаженими елементами та обчисленими даними
        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}