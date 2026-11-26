# Overseer Repo

**Overseer** — форк [Imperium Repo](https://github.com/giosuel/imperium-repo) для [R.E.P.O](https://store.steampowered.com/app/3241660/REPO/): all-in-one панель для отладки, изучения механик и админ-инструментов в игре.

> Неофициальный форк. Оригинальный Imperium, его UI-кит, API и архитектура — работа [giosuel](https://github.com/giosuel) и команды Imperium. Overseer распространяется под той же лицензией GPL-3.0 и не связан с автором оригинала. Если нужен «чистый» Imperium — ставьте его, а не нас.

## Чем отличается от Imperium

- **Свой идентификатор плагина** — `noxorzzz.Overseer`. Ставится рядом с Imperium, конфиги и сетевые пакеты не конфликтуют.
- **Свой бренд**: окно, консоль, логи, ассеты, темы.
- **Развитие в сторону тренера**: свои фичи и переработка интерфейса (в работе).
- **Обратная совместимость API не гарантируется** — это форк, а не замена.

## Что уже умеет (наследие Imperium)

- In-game консоль с командами и автодополнением
- Спавн, удаление и перемещение врагов, предметов и ценностей
- God mode, бесконечная стамина, невидимость и прочие creative-инструменты
- Визуализаторы: линия видимости врагов, радиусы обнаружения, навмеш, шум
- Freecam с телепортом, ночным видением и настройкой FoV
- Миникарта с трекингом игроков и врагов
- Рулетка для измерения дистанций в юнитах
- Редактор сейвов, настройки арены, генерация уровней
- API для сторонних модов (визуализаторы, лог событий, порталы)

## Установка

1. BepInEx 5.4.2305 (x64, Mono)
2. Зависимости: `Rune580-REPO_SteamNetworking_Lib`, `giosuel-Librarium`, `DiFFoZ-BepInEx_MonoMod_Debug_Patcher`
3. Положить `noxorzzz.Overseer.dll` в `BepInEx/plugins/`

Мультиплеер: работает, если мод стоит у хоста. Всем остальным тоже рекомендуется.

## Сборка

```powershell
git clone --recurse-submodules https://github.com/noxorzzz/overseer-repo.git
cd overseer-repo
dotnet build .\Overseer\Overseer.csproj -c Release
```

Нужен .NET SDK 8+ и интернет для восстановления NuGet-пакетов (`R.E.P.O.GameLibs.Steam`, BepInEx, Unity).

## Лицензия

GPL-3.0-or-later, как и оригинал. Исходники открыты, изменения помечены в [NOTICE.md](NOTICE.md).
