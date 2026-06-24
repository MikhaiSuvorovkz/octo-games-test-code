# Optional Bonus

## How would you scale these systems for larger projects?

Для более крупного проекта я бы масштабировал эти решения не через усложнение каждого отдельного класса, а через более четкие границы ответственности.

- save/load вынес бы в отдельный persistent data layer с versioning данных
- popup-system расширил бы очередью окон, типами popup и prefab-конфигурацией
- UI updates перевел бы на event-driven или dirty-state подход там, где это оправдано
- gameplay entity tracking дополнил бы группировкой, фильтрацией и доменными сервисами

Главный принцип здесь для меня такой: сначала простое рабочее решение, потом расширение только там, где появляется реальная нагрузка или complexity pressure.

## How would designers interact with this code?

Я бы старался оставлять дизайнерам работу через prefab, inspector и конфигурационные данные, а не через прямое редактирование runtime-кода.

- popup можно настраивать через prefab и serialized references
- save/load обычно скрыт от дизайнеров, но данные могут идти через сериализуемые модели
- gameplay systems удобнее раскрывать через простые компоненты, настройки и ScriptableObject-конфиги

То есть для дизайнеров лучше давать точки настройки, а не требовать от них заходить в код для обычных итераций.

## How would you profile or debug performance issues?

Я бы начал с практичного базового набора:

- Unity Profiler
- Frame Debugger, если проблема визуальная или UI-related
- Deep Profile точечно, а не постоянно
- проверка `GC Alloc`
- проверка частоты `Update`/`LateUpdate`/`FixedUpdate`
- поиск лишних `GetComponent`, `Instantiate`, `Destroy`, логов и частых аллокаций строк/коллекций

Сначала я бы локализовал проблему по профайлеру, потом убрал бы самые дорогие операции из hot path, а уже после этого думал бы о более глубоком архитектурном изменении.
