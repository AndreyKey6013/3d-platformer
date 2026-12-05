# Релейный спуск

[Играть в браузере на itch.io](https://das3013.itch.io/relay-descent)

**Одиночная 3D-головоломка от первого лица для Windows и браузера.** Ремонтный робот спускается по техническим отсекам горной метеостанции, чтобы восстановить связь. Подбирайте одноразовые карты «Рывок» и «Подъём», чтобы пересекать провалы, забираться на верхние площадки и добраться до реле.

![Главное меню «Релейного спуска» с видом на релейный отсек](docs/screenshots/main-menu.png)

## Уровни

| Переход | Шахта | Релейный отсек |
| --- | --- | --- |
| [![Широкий пролёт перед выходом из Перехода](docs/screenshots/service-bridge.png)](docs/screenshots/service-bridge.png) | [![Карта Подъём и верхний выход в Шахте](docs/screenshots/lift-shaft.png)](docs/screenshots/lift-shaft.png) | [![Реле связи за последним пролётом](docs/screenshots/relay-chamber.png)](docs/screenshots/relay-chamber.png) |
| Освойте прыжок и «Рывок». | Используйте «Подъём», чтобы попасть на верхнюю галерею. | Найдите порядок применения обеих карт. |

## Запуск

1. Клонируйте репозиторий и откройте папку проекта через Unity Hub в **Unity 6.3 LTS (6000.3.11f1)**.
2. Откройте сцену [MainMenu](Assets/Scenes/MainMenu.unity) и нажмите **Play**.
3. Для отдельной Windows-сборки откройте **File → Build Profiles**, выберите платформу **Windows** и нажмите **Build and Run**. [Руководство Unity](https://docs.unity3d.com/6000.3/Documentation/Manual/build-profiles.html)

### Web-сборка

1. Установите **Web Build Support** для Unity `6000.3.11f1` в Unity Hub.
2. В **File → Build Profiles** выберите **Relay Descent Web** и переключитесь на этот профиль. Для локальной проверки нажмите **Build and Run**. [Профиль сборки](Assets/Settings/Relay%20Descent%20Web.asset)
3. Для публикации загрузите всю выходную папку на статический HTTP(S)-хостинг. Входная страница — `index.html`. В сборке включён запасной распаковщик Unity, поэтому сервер может отдавать файлы `.unityweb` без специальных заголовков сжатия. [Руководство Unity по развёртыванию](https://docs.unity3d.com/6000.3/Documentation/Manual/webgl-deploying.html)

## Управление

| Ввод | Действие |
| --- | --- |
| `WASD` / мышь | Движение и обзор |
| `Space` / `Left Shift` | Прыжок и ускорение |
| `ПКМ` / `Q` и `E` | Применить карту и переключаться между картами |
| `R` / `Esc` / `Tab` | Повторить комнату, открыть паузу или переключить захват курсора |

В браузере щёлкните по игре, чтобы захватить мышь. `P` открывает паузу, а `Esc` может освободить курсор средствами браузера.

## Документация

Устройство игровых сцен, движение, инвентарь, сброс и настройка новых комнат. [Архитектура проекта](docs/ARCHITECTURE.md)

Ассеты окружения и звуки — Kenney, шрифты — IBM Plex, иконки — Lucide. [Kenney](Assets/Art/MeteorologicalStation/Kenney) · [IBM Plex](Assets/UI/ServicePanel/IBM%20Plex/IBM-Plex-OFL.txt) · [Lucide](Assets/UI/ServicePanel/Lucide/Lucide-LICENSE.txt)
