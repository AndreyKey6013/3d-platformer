# Архитектура «Релейного спуска»

Проект использует Unity 6.3 LTS, C#, URP, Input System и uGUI. Zenject связывает компоненты игровой сцены с её состоянием и сценариями. Объекты уровня, ссылки между компонентами и настройки интерфейса сериализованы в сценах, префабах и ScriptableObject-ассетах. [Версия редактора](../ProjectSettings/ProjectVersion.txt) · [Пакеты](../Packages/manifest.json) · [Zenject](../Assets/Plugins/Zenject)

## Сцены и жизненный цикл

| Сцена | Роль | Куда ведёт выход |
| --- | --- | --- |
| [MainMenu](../Assets/Scenes/MainMenu.unity) | Главное меню и подсказки управления | «Начать спуск» загружает `ServiceBridge` |
| [ServiceBridge](../Assets/Scenes/ServiceBridge.unity) | «Переход», обучение прыжку и «Рывку» | `LiftShaft` |
| [LiftShaft](../Assets/Scenes/LiftShaft.unity) | «Шахта», обучение «Подъёму» | `RelayChamber` |
| [RelayChamber](../Assets/Scenes/RelayChamber.unity) | Финальная задача с обеими картами | Экран «Связь восстановлена» |
| [SampleScene](../Assets/Scenes/SampleScene.unity) | Полигон для проверки механик | Открывается отдельно в редакторе |

Windows-сборка запускает первую включённую сцену `MainMenu`. Список затем содержит три игровые комнаты. `MainMenuView` загружает сцену из поля `_gameScene` префаба главного меню. В игровой сцене `RelayGoalView` проверяет, что в триггер вошёл игрок, и передаёт `_nextRoomScene` в `RoomMenuView`. Поле оставляют пустым у финальной цели, чтобы открыть экран завершения. [Список сцен сборки](../ProjectSettings/EditorBuildSettings.asset) · [Компонент цели](../Assets/Scripts/Views/RelayGoalView.cs)

При переходе `SceneManager.LoadScene` заменяет текущую сцену. Следующая комната создаёт собственный контекст Zenject, игрока и пустой инвентарь. В префабе `Room Menu` поле `_firstRoomScene` определяет начало нового прохождения с финального экрана, а `_mainMenuScene` — возврат в главное меню. [Меню комнаты](../Assets/Scripts/Views/RoomMenuView.cs) · [Префаб](../Assets/Prefabs/UI/Room%20Menu.prefab)

## Код и зависимости

| Папка | Ответственность |
| --- | --- |
| [Assets/Scripts/Models](../Assets/Scripts/Models) | Состояние движения, экземпляр карты, инвентарь и типы настроек |
| [Assets/Scripts/UseCases](../Assets/Scripts/UseCases) | Расчёт движения, активация способностей, операции инвентаря и сброс состояния |
| [Assets/Scripts/Views](../Assets/Scripts/Views) | Компоненты Unity, которые читают ввод, обрабатывают коллизии и триггеры, обновляют камеру и UI |
| [Assets/Prefabs](../Assets/Prefabs) | Переиспользуемые платформы и интерфейс |
| [Assets/Cards](../Assets/Cards) | ScriptableObject-ассеты карт и параметров их способностей |

`GameRoot` — `MonoInstaller` на объекте со `SceneContext`. Он регистрирует по одному экземпляру `PlayerMovementState`, `MovePlayer`, `CardInventory`, `ManageCardInventory` и `ResetRoom` в контейнере комнаты. После внедрения зависимостей он инициализирует привязанные в Inspector компоненты и соединяет событие `CardActivated` с обработчиком в `PlayerMovementView`. [GameRoot](../Assets/Scripts/GameRoot.cs)

## Движение и карты

`PlayerMovementView` читает действия `Move`, `Sprint` и `Jump` в `Update`. `MovePlayer` вычисляет горизонтальное ускорение относительно камеры, прыжок и гравитацию, храня скорость в `PlayerMovementState`. `CharacterController.Move` применяет перемещение с учётом столкновений. `FirstPersonCameraView` отвечает за поворот корпуса, углы обзора, захват курсора и позицию камеры в `LateUpdate`. Параметры движения задаются в инспекторе `GameRoot`. [Ввод](../Assets/InputSystem_Actions.inputactions) · [Движение](../Assets/Scripts/UseCases/MovePlayer.cs) · [Компонент игрока](../Assets/Scripts/Views/PlayerMovementView.cs) · [Камера](../Assets/Scripts/Views/FirstPersonCameraView.cs)

`CardDefinition` хранит название, символ, иконку, цвет и ссылку на `CardAbility`. Каждый `CardPickupView` создаёт собственный `AbilityCard` из определения. При касании игрока он передаёт карту в `ManageCardInventory` и скрывается, когда подбор принят. Инвентарь сохраняет порядок подбора и допускает несколько экземпляров одной карты. `Q` и `E` переключают выбор по кругу. [Определение карты](../Assets/Scripts/Models/CardDefinition.cs) · [Подбор](../Assets/Scripts/Views/CardPickupView.cs) · [Инвентарь](../Assets/Scripts/Models/CardInventory.cs)

```mermaid
sequenceDiagram
    participant HUD as CardInventoryView
    participant UseCase as ManageCardInventory
    participant Inventory as CardInventory
    participant Player as PlayerMovementView
    participant Movement as MovePlayer
    participant Ability as CardAbility
    HUD->>UseCase: TryActivateSelected()
    UseCase->>Inventory: TakeSelected()
    Inventory-->>HUD: Changed — обновить подписи и значок
    Inventory-->>UseCase: Израсходованная карта
    UseCase-->>Player: CardActivated
    Player->>Movement: ActivateAbility()
    Movement->>Ability: Activate(context)
```

Обе способности используют единый контекст активации с направлением движения, направлением корпуса, состоянием движения и гравитацией.

- «Рывок» задаёт временный режим движения через `IMovementOverride`. В воздухе он удерживает текущую высоту на время рывка. Текущий ассет задаёт скорость 20 ед/с и длительность 0,5 с. [Код](../Assets/Scripts/UseCases/DashAbility.cs) · [Параметры](../Assets/Cards/DashAbility.asset)
- «Подъём» задаёт вертикальный импульс. Горизонтальное управление продолжает работать. Расчётная высота в текущем ассете — 5,4 ед. [Код](../Assets/Scripts/UseCases/LiftAbility.cs) · [Параметры](../Assets/Cards/LiftAbility.asset)

## Сброс комнаты и пауза

`RoomResetView` следит за действием `Player/ResetRoom` и высотой игрока относительно `_fallHeight`. Обе причины сброса вызывают `RestoreRoom()`. В паузе команду обрабатывает `RoomMenuView`.

1. `ResetRoom.Execute()` обнуляет скорости, отменяет активную способность и очищает инвентарь.
2. `PlayerMovementView.Teleport()` переносит игрока в `_spawnPoint` и восстанавливает параметры анимации.
3. `CardPickupView.Restore()` возвращает карту на исходное место, создаёт новый экземпляр и активирует объект. После синхронизации физики камера восстанавливает начальный ракурс.

`RoomMenuView` переключает состояния `Playing`, `Paused` и `Victory`. В паузе и на экране завершения он останавливает игровое время и освобождает курсор. В паузе «Начать заново» сбрасывает текущую комнату. На экране завершения эта же команда загружает первую комнату. [Сброс в сцене](../Assets/Scripts/Views/RoomResetView.cs) · [Сброс состояния](../Assets/Scripts/UseCases/ResetRoom.cs) · [Меню комнаты](../Assets/Scripts/Views/RoomMenuView.cs)

## Интерфейс и ассеты сцены

- [Main Menu](../Assets/Prefabs/UI/Main%20Menu.prefab) содержит стартовый экран и панель управления. Кнопки вызывают методы `MainMenuView` через сериализованные события uGUI.
- [Room Menu](../Assets/Prefabs/UI/Room%20Menu.prefab) содержит паузу, экран завершения и игровые кнопки. `RoomMenuButton` получает команду по значению `RoomMenuAction` из контейнера комнаты.
- [Card Inventory HUD](../Assets/Prefabs/UI/Card%20Inventory%20HUD.prefab) показывает выбранную карту и её позицию в списке. `CardInventoryView` обновляет HUD по событию `CardInventory.Changed`. `ControlsHudView` читает подписи из привязок группы `Keyboard&Mouse`.
- [Platforms](../Assets/Prefabs/Platforms) содержит префабы настилов и их коллайдеры. Сцена хранит размещение экземпляров и локальные переопределения. [Ассеты окружения](../Assets/Art/MeteorologicalStation)

## Как расширять проект

### Добавить комнату

1. Возьмите [ServiceBridge](../Assets/Scenes/ServiceBridge.unity) или [LiftShaft](../Assets/Scenes/LiftShaft.unity) за основу. Оставьте по одному `SceneContext` с `GameRoot` и `EventSystem`. Соберите геометрию из префабов платформ.
2. Поставьте игрока и `Player Spawn` в одну стартовую позицию. Проверьте `_spawnPoint` и `_fallHeight` в `RoomResetView`, а также список `_cardPickups` в `GameRoot`.
3. Проверьте ссылки на игрока и меню в `RelayGoalView`. Впишите имя следующей сцены в `_nextRoomScene`, обновите выход предыдущей комнаты и добавьте сцену в **Build Profiles**. При изменении начала игры обновите `_gameScene` и `_firstRoomScene`. Список комнат на экране завершения редактируется в префабе `Room Menu`.
4. Проверьте комнату отдельно и в цепочке сцен. Пройдите выход, потратьте карту, упадите и нажмите `R`. После сброса игрок должен оказаться у входа с пустым инвентарём и восстановленными картами.

### Добавить способность

1. Реализуйте `CardAbility.Activate()` в отдельном ScriptableObject и создайте ассет способности.
2. Создайте `CardDefinition` с ссылкой на способность, названием, символом, иконкой и цветом.
3. Назначьте определение объекту с `CardPickupView`, `BoxCollider` в режиме Trigger и кинематическим `Rigidbody`. Добавьте этот объект в `_cardPickups` своей комнаты и проверьте подбор, расход и восстановление.
