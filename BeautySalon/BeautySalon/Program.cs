using System.Diagnostics; // Підключаємо простір імен для Stopwatch (вимірювання часу)
Console.OutputEncoding = System.Text.Encoding.UTF8; // Вмикаємо підтримку українських літер (UTF-8) у консолі
var builder = WebApplication.CreateBuilder(args); // Створює об'єкт builder для налаштування застосунку та конфігурації

// Додаємо сервіси до контейнера впровадження залежностей (DI)
builder.Services.AddRazorPages(); // Реєструє сервіси, необхідні для роботи сторінок Razor Pages

var app = builder.Build(); // Створює екземпляр веб-застосунку на основі налаштувань builder

// Налаштування конвеєра обробки HTTP-запитів (Middleware)
if (!app.Environment.IsDevelopment()) // Перевіряє, чи середовище НЕ є середовищем розробки (Development)
{
    app.UseExceptionHandler("/Error"); // У разі помилки перенаправляє користувача на сторінку /Error
    app.UseHsts(); // Додає заголовок HSTS, який змушує браузер використовувати лише безпечне HTTPS-з'єднання
}

app.UseHttpsRedirection(); // Автоматично перенаправляє всі HTTP-запити на безпечний протокол HTTPS
app.UseStaticFiles(); // Дозволяє застосунку віддавати статичні файли (CSS, JS, зображення) з папки wwwroot

app.UseRouting(); // Додає middleware для маршрутизації (визначає, яка сторінка має обробити запит)

app.UseAuthorization(); // Додає middleware для перевірки авторизації (чи має користувач права доступу)

// Власний компонент middleware (Вимога Рівня 3)
app.Use(async (context, next) => // Реєструємо асинхронний делегат у конвеєрі запитів
{
    var sw = Stopwatch.StartNew(); // Запускаємо секундомір для вимірювання часу обробки запиту

    await next(context); // Передаємо запит далі по конвеєру до наступного middleware або сторінки

    sw.Stop(); // Зупиняємо секундомір після формування відповіді

    // Записуємо в журнал метод, шлях, код стану та час виконання запиту
    app.Logger.LogInformation("{Method} {Path} -> {Status} ({Ms} мс)",
        context.Request.Method,      // HTTP-метод (GET, POST тощо)
        context.Request.Path,        // Шлях запиту (наприклад, /Index)
        context.Response.StatusCode, // Код стану відповіді (200, 404 тощо)
        sw.ElapsedMilliseconds);     // Час обробки у мілісекундах
});

// Додавання кінцевої точки /ping (Вимога Рівня 2)
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}"); // Створює маршрут GET /ping, який повертає текст "pong" і поточний час сервера

app.MapRazorPages(); // Зіставляє запити з відповідними Razor-сторінками в папці Pages

app.Run(); // Запускає веб-сервер Kestrel і починає прослуховувати вхідні запити