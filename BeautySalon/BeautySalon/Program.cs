// Підключаємо простір імен для налаштування регіональних форматів (CultureInfo)
using System.Globalization;
// Підключаємо класи кодування символів для вебвідповідей
using System.Text.Encodings.Web;
// Підключаємо діапазони символів Unicode (для збереження кирилиці в атрибутах HTML)
using System.Text.Unicode;
// Підключаємо проміжне ПЗ локалізації запитів
using Microsoft.AspNetCore.Localization;
// Підключаємо налаштування кодувальника вебсторінок
using Microsoft.Extensions.WebEncoders;
// Підключаємо Data для доступу до AppDbContext та DbInitializer
using BeautySalon.Data;
// Підключаємо EntityFrameworkCore для методу UseSqlServer
using Microsoft.EntityFrameworkCore;

// Створюємо будівельник вебзастосунку ASP.NET Core
var builder = WebApplication.CreateBuilder(args);

// Реєструємо сервіси Razor Pages і налаштовуємо правила прив'язки моделей
builder.Services.AddRazorPages()
    .AddMvcOptions(options =>
    {
        // Вимикаємо неявне додавання англійського [Required] для посилальних типів без '?'
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        // Отримуємо провайдер системних повідомлень помилок прив'язки типів
        var mp = options.ModelBindingMessageProvider;
        // Перекладаємо повідомлення про порожнє обов'язкове значення
        mp.SetValueMustNotBeNullAccessor(_ => "Заповніть це поле.");
        // Перекладаємо повідомлення про некоректне значення
        mp.SetValueIsInvalidAccessor(v => $"Значення «{v}» некоректне.");
        // Перекладаємо повідомлення про неприпустиме значення для конкретного поля
        mp.SetAttemptedValueIsInvalidAccessor((v, f) => $"Значення «{v}» неприпустиме для поля «{f}».");
        // Перекладаємо повідомлення про відсутнє обов'язкове поле
        mp.SetMissingBindRequiredValueAccessor(f => $"Не передано обов'язкове поле «{f}».");
        // Перекладаємо повідомлення про невідоме некоректне значення
        mp.SetUnknownValueIsInvalidAccessor(f => $"Некоректне значення для поля «{f}».");
    });

// Налаштовуємо кодувальник HTML так, щоб українські літери в data-val-* не перетворювалися на коди &#x...
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

// РЕЄСТРАЦІЯ КОНТЕКСТУ БАЗИ ДАНИХ У DI-КОНТЕЙНЕРІ
builder.Services.AddDbContext<AppDbContext>(options =>
    // Зчитуємо рядок підключення з appsettings.json і вказуємо, що використовуємо SQL Server
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Збираємо екземпляр застосунку
var app = builder.Build();

// ПОЧАТКОВЕ ЗАПОВНЕННЯ БАЗИ ДАНИХ (SEED)
// Створюємо тимчасову область (Scope) для отримання сервісів
using (var scope = app.Services.CreateScope())
{
    // Отримуємо екземпляр AppDbContext із контейнера
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Викликаємо метод Seed для застосування міграцій та наповнення даними
    DbInitializer.Seed(db);
}

// Клонуємо українську культуру, але встановлюємо крапку як розділювач дробової частини для input type="number"
var culture = (CultureInfo)CultureInfo.GetCultureInfo("uk-UA").Clone();
culture.NumberFormat.NumberDecimalSeparator = ".";
culture.NumberFormat.CurrencyDecimalSeparator = ".";

// Застосовуємо налаштовану культуру для всіх вхідних HTTP-запитів
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new[] { culture },
    SupportedUICultures = new[] { culture }
});

// У робочому середовищі вмикаємо сторінку обробки помилок та HSTS
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Перенаправляємо HTTP-запити на захищений протокол HTTPS
app.UseHttpsRedirection();
// Дозволяємо віддачу статичних файлів із папки wwwroot (CSS, JS, зображення)
app.UseStaticFiles();

// Вмикаємо маршрутизацію запитів
app.UseRouting();

// Вмикаємо перевірку прав доступу
app.UseAuthorization();

// Підключаємо маршрути всіх сторінок Razor Pages
app.MapRazorPages();

// Службовий маршрут перевірки працездатності сервера
app.MapGet("/ping", () => Results.Ok(new { status = "ok", serverTime = DateTime.Now }));

// Запускаємо вебсервер
app.Run();