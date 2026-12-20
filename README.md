<p align="center">
  <img src="assets/logo.png" alt="Requier" width="96"/>
</p>

<h1 align="center">RequierEDR UI</h1>

<p align="center">
  Открытый интерфейс <b>RequierEDR</b> — компоненты GUI-слоя EDR-системы Requier.<br/>
  Движок детекта, сканеры, ядерный сенсор и сервисы платформы остаются закрытыми.
</p>

<p align="center">
  <a href="https://requiersite.vercel.app">Сайт</a> ·
  <a href="https://requiersite.vercel.app/docs">Документация</a> ·
  <a href="https://requiersite.vercel.app/security">Безопасность и данные</a> ·
  <a href="https://requiersite.vercel.app/upgrade">Лицензии</a>
</p>

---

## Что здесь есть

| Компонент | Назначение |
|---|---|
| `ProcessGraphControl` | Граф процессов в стиле Obsidian: зум колесом вокруг курсора, панорама ЛКМ, выделение цепочки предков и потомков |
| `GraphLayout` / `GraphHitTester` / `GraphViewport` / `GraphTheme` | Раскладка, хит-тест, вьюпорт и тема графа |
| `ProcessNode` | Модель процесса, которую рисует граф |
| `demo/` | Демо-приложение: полный интерфейс RequierEDR без логики защиты |

## Что здесь нет

Правила детекта, сканеры, карантин, драйвер ядра, сетевые и облачные сервисы —
это проприетарная часть RequierEDR. Демо показывает интерфейс, но не
содержит механизмов защиты: там, где в продукте работает защита, демо
пишет об этом прямо.

## Сборка

```bash
dotnet build demo/RequierEDR.UI.Demo
dotnet run --project demo/RequierEDR.UI.Demo
```

Нужны .NET 8 SDK и рабочая среда Avalonia (Linux, Windows или macOS).

---

<p align="center">
  <sub>
    © 2026 Requier Platform · Apache-2.0 ·
    <a href="SECURITY.md">Политика безопасности</a> ·
    <a href="https://requiersite.vercel.app/upgrade">Купить лицензию</a>
  </sub>
</p>
