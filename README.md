# MiLauncher

Исходный проект Windows-лаунчера на .NET 8 WPF.

## Что уже есть в этом исходном проекте
- Интерфейс MiLauncher в тёмной красно-чёрной теме.
- Получение официального списка **релизных** версий Minecraft Java из Mojang version manifest.
- Выбор версии и сохранение настроек.
- Настройка никнейма для локального профиля интерфейса и объёма RAM.
- Выбор папки игры.
- Быстрый переход к папкам `mods` и `resourcepacks`.
- Профили визуальных настроек (Low / Balanced / Performance), которые сохраняются в конфигурации.

## Важно
Это исходники первого рабочего этапа, а не готовый EXE и не полностью завершённый игровой загрузчик.
В этой версии ещё нет полноценного скачивания всех игровых библиотек/assets, запуска JVM, Microsoft OAuth, а также установки Fabric/Forge/NeoForge/Quilt. Эти части нельзя честно обозначить как готовые: для них нужны отдельные проверенные компоненты и обработка разных форматов установщиков.
Лаунчер не обходит лицензионную авторизацию. Для серверов с online-mode потребуется официальный Microsoft/Minecraft аккаунт.

## Сборка на Windows
1. Установи .NET 8 SDK.
2. Открой `MiLauncher.sln` в Visual Studio 2022 (workload **.NET desktop development**) либо открой терминал в этой папке.
3. Выполни:
   ```powershell
   dotnet restore
   dotnet build -c Release
   ```
4. Для публикации Windows x64:
   ```powershell
   dotnet publish .\MiLauncher\MiLauncher.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
   ```
   EXE появится в `MiLauncher\bin\Release\net8.0-windows\win-x64\publish\`.

## Структура
- `MiLauncher/App.xaml` — тема приложения.
- `MiLauncher/MainWindow.xaml` — интерфейс.
- `MiLauncher/MainWindow.xaml.cs` — логика интерфейса и загрузка списка релизов.
- `MiLauncher/Models/` — модели данных.
- `MiLauncher/Services/` — manifest и хранение настроек.
