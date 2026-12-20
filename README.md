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

<p align="center">
  <img src="assets/screenshot.png" alt="Интерфейс RequierEDR (демо)" width="880"/>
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

## Что можно проверить прямо здесь

| Возможность | В этом репозитории |
|---|---|
| Граф процессов: зум, панорама, выделение цепочки | Реализован, запускается в демо |
| Полный интерфейс разделов RequierEDR | Демо 1:1 по разметке, без логики |
| Детектирование, сканеры, карантин | Не входят: закрытая часть |
| Ядерный сенсор (RequierCore.sys) | Не входит: закрытая часть |
| Сетевой и облачный контур | Не входят: закрытая часть |

Демо — не продукт защиты: оно не сканирует файлы, не реагирует на угрозы и не
подключается к ядру. Это витрина интерфейса.

## Как устроен граф

`ProcessGraphControl` получает дерево `ProcessNode`, считает раскладку в
`GraphLayout.Compute`, рисует её через `GraphTheme`, а взаимодействие (зум
вокруг курсора, панорама, попадание в узел) держат `GraphViewport` и
`GraphHitTester`. Компонент не знает ничего о том, откуда взялись процессы,
поэтому его можно использовать с любым источником событий.

Avalonia выбрана ради одного UI-кода на Windows и Linux: EDR работает на обеих
платформах, а у ядерных сенсоров остаются платформенные реализации.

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
