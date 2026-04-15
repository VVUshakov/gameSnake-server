using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Net.WebSockets;
using gameSnake.Server.Session;

var builder = WebApplication.CreateBuilder(args);

// Поддержка CORS для веб-клиентов
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// Читаем URL из конфигурации (appsettings.json) или переменной окружения
// Приоритет: ASPNETCORE_URLS > appsettings.json > defaultValue
var url = builder.Configuration["Urls"] 
          ?? builder.Configuration["ASPNETCORE_URLS"] 
          ?? "http://0.0.0.0:5000";

var app = builder.Build();

// Логирование при запуске
app.Logger.LogInformation("GameSnake Server запускается на {Url}", url);

// CORS (для браузерных клиентов)
app.UseCors();

app.MapGet("/", () => "GameSnake WebSocket Server. Connect to /ws to play.");
app.MapGet("/stats", () => new { Players = SessionManager.ActiveCount });

app.UseWebSockets();

app.Map("/ws", async context =>
{
    if (context.WebSockets.IsWebSocketRequest)
    {
        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        Guid sessionId = SessionManager.Register(webSocket);

        app.Logger.LogInformation("Клиент подключился. Сессия: {SessionId}", sessionId);

        // Ждём, пока клиент не отключится
        while (webSocket.State == WebSocketState.Open)
        {
            await Task.Delay(1000);
        }

        // Клиент отключился — удаляем сессию
        SessionManager.Unregister(sessionId);
        app.Logger.LogInformation("Клиент отключился. Сессия: {SessionId}", sessionId);
    }
    else
    {
        context.Response.StatusCode = 400;
    }
});

app.Run(url);
