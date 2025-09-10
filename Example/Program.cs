var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

#region Правильная настройка
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // Детализированные ошибки (только для разработчика)
}
else
{
    app.UseExceptionHandler("/Home/Error"); // Глобальный обработчик ошибок
    app.UseHsts();                          // HSTS для безопасности
}

app.UseHttpsRedirection(); // Редирект на HTTPS
app.UseStaticFiles();      // Обслуживание wwwroot (css, js, изображения)

app.UseRouting();          // Включение роутинга

app.UseAuthentication();   // Проверка пользователя
app.UseAuthorization();    // Проверка прав доступа

app.MapControllers();      // Подключение контроллеров / API
app.MapRazorPages();       // (если используются Razor Pages)
#endregion

#region Неправильная настройка
app.UseAuthorization();   // идёт до роутинга → всегда 403
app.UseAuthentication();  // идёт после Authorize → пользователь не успевает аутентифицироваться
app.UseRouting();
app.UseStaticFiles();     // подключён после роутинга → статика будет отдавать 404
app.UseHttpsRedirection();// подключён в конце → часть запросов будет идти без HTTPS

#endregion

#region первый способ создания кастомного Middleware (прямо в program.cs)
app.Use(async (HttpContext context, RequestDelegate next) =>
{
    Console.WriteLine($"До: {context.Request.Path}");

    await next(context);
    
    Console.WriteLine($"После: {context.Response.StatusCode}");
});
#endregion

#region Второй способ(Более крутой)
    // Создаем папку CustomMiddlewares и в нем класс RequestTimingMiddleware.cs
    app.UseMiddleware<RequestTimingMiddleware>();
    //Также для удобства можно сделать метод расширения(он тут RequestTimingMiddleware.cs)
    app.UseRequestTiming();
#endregion

app.Run();
