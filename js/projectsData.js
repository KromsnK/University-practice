export const PROJECTS = [
    {
        id: 'eminence',
        title: 'Eminence (DraftCompanion)',
        category: 'desktop',
        featured: true,
        badge: 'v1.5.0',
        shortDescription:
            'Десктоп-асистент для League of Legends: синхронізація драфту через LCU, 5v5 AI-аналіз та трекер золота в реальному часі.',
        tags: ['C# / .NET 10', 'WPF / MVVM', 'LCU WebSocket', 'Gemini AI'],
        thumbnail: './img/eminence-draft.png',
        fallbackTitle: 'EMINENCE v1.5.0',
        fallbackSub: 'WPF • LCU • Gemini 5v5 AI',
        gallery: [
            {
                src: './img/eminence-draft.png',
                caption: 'Живий екран Champion Select: 3-колонковий драфт, ролі та матчап'
            },
            {
                src: './img/eminence-build.png',
                caption: '5v5 AI-аналіз композиції, рекомендації рун, спелів і збірки'
            }
        ],
        fullDescription:
            'Особистий проєкт для автоматизації аналізу Champion Select і живого матчу. Архітектура розділена на DraftCompanion.Core, DraftCompanion.UI (CommunityToolkit.Mvvm, .NET Generic Host DI) та заплановані тести DraftCompanion.Tests (xUnit + Moq). Ключі API захищені через .NET User Secrets.',
        highlights: [
            'Синхронізація союзних/ворожих піків і банів у реальному часі через LCU WebSocket та REST.',
            '5-рольовий солвер ворожої команди (Meraki Analytics championrates.json з 24-годинним кешем + ручний override джанглера).',
            '5v5 AI-аналіз композиції через Gemini: рекомендації Flash/Ignite override, рун, збірки та тактики проти матчапу.',
            'Відправлення рун і саммонер-спелів в один клік напряму в клієнт League (PUT на редаговані сторінки).',
            'Трекер золота через Live Client Data API (127.0.0.1:2999), історія матчапів MATCH-V5 і режим Simulate Draft для офлайн-тестування.'
        ],
        repoUrl: null,
        repoStatus: 'Приватний репозиторій (рання стадія розробки)'
    },
    {
        id: 'sports-oop',
        title: 'Система керування спортивними змаганнями',
        category: 'oop',
        featured: false,
        badge: 'OOP',
        shortDescription:
            'ООП-система для створення турнірів (приклад: Gothamchess Summer Competition), обліку учасників, поліморфних результатів і фільтрації.',
        tags: ['C# / .NET 10', 'OOP', 'LINQ', 'SOLID'],
        thumbnail: './img/oop-4.png',
        fallbackTitle: 'Sports Manager',
        fallbackSub: 'Gothamchess Summer Competition • OOP',
        gallery: [
            {
                src: './img/oop-1.png',
                caption: 'Створення турніру «Gothamchess Summer Competition» та базове меню'
            },
            {
                src: './img/oop-2.png',
                caption: 'Реєстрація та додавання учасників до змагання'
            },
            {
                src: './img/oop-3.png',
                caption: 'Внесення результатів та формування турнірної таблиці'
            },
            {
                src: './img/oop-4.png',
                caption: 'Пошук, фільтрація та перегляд деталей «Gothamchess Summer Competition»'
            }
        ],
        fullDescription:
            'Консольний застосунок із повністю відділеним бізнес-шаром (Models + CompetitionManager), готовим до підключення WPF-інтерфейсу. На скріншотах продемонстровано повний цикл роботи на прикладі шахового турніру «Gothamchess Summer Competition».',
        highlights: [
            'Поліморфна ієрархія CompetitionResult (PointsResult, TimeResult, DistanceResult) з IComparable для автоматичного ранжування.',
            'Спільний реєстр учасників: один спортсмен може брати участь у кількох змаганнях без дублювання даних.',
            'Повний CRUD для змагань (створення, перегляд деталей, редагування, видалення).',
            'Багатопараметричний пошук і фільтрація за назвою, датою, видом спорту та країною через LINQ.'
        ],
        repoUrl: null,
        repoStatus: 'Навчальна практика (C# / .NET 10)'
    },
    {
        id: 'doubly-linked-list',
        title: 'Лінійний двозв’язний список',
        category: 'algorithms',
        featured: false,
        badge: 'O(n)',
        shortDescription:
            'Власна реалізація двозв’язного списку з динамічним виділенням пам’яті, двостороннім обходом і Big-O аналізом.',
        tags: ['C# / .NET 10', 'Data Structures', 'Big-O'],
        thumbnail: './img/algorithms-1.png',
        fallbackTitle: 'Head ⇄ Node ⇄ Tail',
        fallbackSub: 'Dynamic Memory • ValueTuple Search',
        gallery: [
            {
                src: './img/algorithms-1.png',
                caption: 'Створення випадкового списку та прямий/зворотний обхід'
            },
            {
                src: './img/algorithms-2.png',
                caption: 'Пошук першого входження елемента та вставка після заданого значення'
            },
            {
                src: './img/algorithms-3.png',
                caption: 'Видалення елемента за позицією та перевірка граничних випадків'
            }
        ],
        fullDescription:
            'Інтерактивний консольний застосунок, реалізований на власних класах Node і DoublyLinkedList замість вбудованих колекцій .NET.',
        highlights: [
            'Динамічне створення вузлів (Value, Prev, Next) та генерація елементів у діапазоні користувача.',
            'Єдиний метод Print(bool reverse) для прямого і зворотного виведення списку.',
            'Пошук першого входження через кортеж ValueTuple та вставка перепризначенням вказівників без зсуву масиву.',
            'Оптимізоване видалення RemoveAt: вибір коротшого шляху від Head або Tail залежно від index < Count / 2.'
        ],
        repoUrl: null,
        repoStatus: 'Навчальна практика (C# / .NET 10)'
    },
    {
        id: 'wave-graph',
        title: 'Хвильовий алгоритм на орграфі',
        category: 'algorithms',
        featured: false,
        badge: 'BFS',
        shortDescription:
            'Пошук найкоротшого шляху з v3 у v8 в орієнтованому графі за матрицею суміжності (хвильовий алгоритм / BFS).',
        tags: ['C# / .NET 10', 'Graph Theory', 'BFS'],
        thumbnail: './img/discrete.png',
        fallbackTitle: 'v3 → v5 → v4 → v6 → v8',
        fallbackSub: 'Adjacency Matrix • Length 4 • O(V²)',
        gallery: [
            {
                src: './img/discrete.png',
                caption: 'Результат роботи хвильового алгоритму: найкоротший маршрут v3 → v5 → v4 → v6 → v8 (довжина 4)'
            }
        ],
        fullDescription:
            'Практична реалізація задачі дискретного аналізу (Варіант 14): побудова найкоротшого маршруту на незваженому орграфі з 8 вершин.',
        highlights: [
            'Поширення хвилі відстаней через чергу Queue<int> і відстеження предків масивом parent[].',
            'Автоматична перевірка досяжності вершини та відновлення маршруту від цілі до старту.',
            'Оцінка складності: O(V²) за часом (перевірка рядка матриці суміжності) та O(V) за пам’яттю.'
        ],
        repoUrl: null,
        repoStatus: 'Навчальна практика (C# / .NET 10)'
    }
];