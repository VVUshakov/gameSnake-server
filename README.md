# 🐍 GameSnake Server

WebSocket-сервер для игры «Змейка». Принимает подключения от клиентов (консоль, веб, десктоп), управляет игровыми сессиями и рассылает состояние игры.

## Запуск

```bash
dotnet run
```

Сервер запустится на `http://localhost:5000`.

## WebSocket endpoint

- `ws://localhost:5000/ws` — подключение для игры
- `http://localhost:5000/stats` — статистика (`{"players": 3}`)

## Протокол

### Клиент → Сервер (команды)
```json
{"type":"move","direction":"up"}
{"type":"pause"}
{"type":"restart"}
{"type":"exit"}
```

### Сервер → Клиент (состояние)
```json
{
  "status": "Playing",
  "snake": [{"x":5,"y":5},{"x":4,"y":5}],
  "food": {"x":8,"y":3},
  "score": 50,
  "level": 1,
  "lives": 1,
  "message": null
}
```

## Архитектура

```
gameSnake-server/
├── Core/           ← Игровое ядро (GameState, GameLoop, фабрики, логика)
├── Models/         ← Модели (Snake, Food, Point, Direction)
├── Interfaces/     ← Интерфейсы (IGameRenderer, IInputHandler, ...)
├── Logic/          ← Шаги логики, CollisionDetector
├── Server/         ← WebSocket-слой (рендерер, обработчик ввода, сессии)
│   ├── DTO/
│   ├── Renderers/
│   ├── InputHandlers/
│   └── Session/
├── Utils/          ← Утилиты
├── Servises/       ← Сообщения
├── Attributes/     ← Атрибуты
├── Program.cs      ← ASP.NET Core сервер
└── SERVER_TUTORIAL.md ← Инструкция по эволюции кода
```

## Инструкция

Подробная пошаговая инструкция создания сервера из монолитного кода — в файле [SERVER_TUTORIAL.md](SERVER_TUTORIAL.md).

## Клиенты

- 🖥️ [Консольный клиент](https://github.com/VVUshakov/gameSnake-console-client)
- 🌐 Веб-клиент (в разработке)
- 🖱️ Десктоп (в разработке)
