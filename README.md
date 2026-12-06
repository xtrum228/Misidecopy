# Cozy House: оригинальная мини-игра (стиль «уютный дом + жутковатая героиня»)

Unity 2022.3 LTS, C#. Всё (комната, героиня Люми, интерфейс, диалоги) создаётся кодом, ассеты не нужны.

## Как собрать APK на GitHub
1. Создай репозиторий и залей туда всё содержимое этой папки.
2. Для сборки Unity на GitHub нужна лицензия. Инструкция: https://game.ci/docs/github/activation
   (создаёшь secrets: UNITY_LICENSE, UNITY_EMAIL, UNITY_PASSWORD в Settings → Secrets → Actions).
3. Пуш в main (или Actions → Build Android APK → Run workflow). Готовый APK будет в Artifacts.

## Как запустить локально
Открой папку в Unity Hub (2022.3 LTS, с модулем Android). Нажми Play. WASD + ПКМ (мышь) + E.

## Управление на телефоне
Левая половина экрана: ходьба. Правая: камера. Кнопка «Взаимодействовать» появляется, когда смотришь на предмет.

## Оптимизация под Kirin 980 (Mali-G76)
ARM64 + IL2CPP, OpenGL ES 3, ASTC, без теней и MSAA, шейдер Mobile/Diffuse, один точечный свет, рендер в 75% разрешения, 60 FPS. Меняй в Assets/Editor/BuildScript.cs и Assets/Scripts/Game.cs.

## Куда развивать
- Story.cs: диалоги и ветки
- HouseBuilder.cs: новые комнаты и предметы
- CompanionBuilder.cs: внешний вид героини (потом можно заменить на свою 3D-модель из Blender, .fbx)
