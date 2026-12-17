\# Practice Submission — Roman Kapitan



This archive contains the completed solutions for all practice tasks: C# / .NET 10 console applications for Discrete Analysis, Algorithms \& Data Structures, and Object-Oriented Programming, alongside a responsive modular portfolio website.



\## Folder Structure



```text

Practice/

├── Discrete Analysis/     # Task 1 (Variant 14) — Wave algorithm (BFS) on a directed graph

├── AnS/                   # Task 2 — Algorithms \& Data Structures: Custom doubly linked list

├── Programming \& OOP/     # Tasks 3–4 — Sports Competition Management System

├── portfolio/             # Tasks 5–6 — Modular developer portfolio landing page

└── README.md

```



\## Live Links (Task 5–6)



\* \*\*Live Portfolio (GitHub Pages):\*\* `https://YOUR\_USERNAME.github.io/portfolio/`

\* \*\*Portfolio Source Repository:\*\* `https://github.com/YOUR\_USERNAME/portfolio`

\* \*\*Contact Email:\*\* `roman.kapitan.cc@gmail.com`



\*(Note: Featured project \*\*Eminence (DraftCompanion)\*\* is currently in a private repository during early development; only screenshots and architectural details are included in the portfolio.)\*



\## Prerequisites



\* \[.NET 10 SDK](https://dotnet.microsoft.com/download) (required to build and run Tasks 1, 2, and 3–4)

\* Any modern web browser (to view Task 5–6 locally via HTTP server or online via GitHub Pages)



\## How to Run Each Task



\### Tasks 1, 2, and 3–4 (C# / .NET 10)



You can open the solution file (`.sln`) inside each folder in \*\*Visual Studio\*\* and press \*\*F5\*\*, or run them from a terminal inside this root directory:



```bash

\# Task 1 — Wave Algorithm on a Directed Graph (v3 -> v8)

dotnet run --project "Discrete Analysis"



\# Task 2 — Custom Doubly Linked List (interactive menu)

dotnet run --project AnS



\# Tasks 3–4 — Sports Competition Management System (OOP)

dotnet run --project "Programming \& OOP"

```



\### Task 5–6 (Portfolio Website)



Because the site uses ES modules (`type="module"`), run it over a local HTTP server instead of double-clicking `index.html`:



```bash

cd portfolio

dotnet serve -o -p 8000

```



\*(Alternatively, open `portfolio/` with \*\*VS Code Live Server\*\* or visit the live GitHub Pages URL above.)\*



\## Summary of Implementations



\### Task 1 — Wave Algorithm (`Discrete Analysis/`, Variant 14)



\* Represents the 8-vertex directed graph ($V = \\{v\_1 \\dots v\_8\\}$) as an adjacency matrix.

\* Finds the shortest path from $v\_3$ to $v\_8$ using BFS-based wave propagation (`Queue<int>` + `distance\[]` + `parent\[]`).

\* \*\*Result:\*\* `v3 -> v5 -> v4 -> v6 -> v8` (length: `4`).

\* \*\*Complexity:\*\* $O(V^2)$ time, $O(V)$ space.



\### Task 2 — Linear Doubly Linked List (`AnS/`)



\* Custom `Node` (`Value`, `Prev`, `Next`) and `DoublyLinkedList` classes using dynamic memory allocation (no built-in `LinkedList<T>`).

\* Interactive console menu supporting random generation in a user-defined range, unified `Print(bool reverse)` traversal, `FindFirst` search (returning a `ValueTuple`), pointer-rewiring `InsertAfter`, and bidirectional `RemoveAt` (`index < Count / 2` optimization).

\* Handles empty-list and not-found edge cases.

\* \*\*Complexity:\*\* Creation/Print/Search/InsertAfter/RemoveAt are $O(n)$ worst-case ($O(1)$ best-case for head/tail operations).



\### Tasks 3–4 — Sports Competition Management System (`Programming \& OOP/`)



\* Clean separation between domain models/services (`CompetitionManager`) and console UI layer (ready for a WPF UI layer).

\* Polymorphic `CompetitionResult` hierarchy (`PointsResult`, `TimeResult`, `DistanceResult`) implementing `IComparable<CompetitionResult>` for automatic standings.

\* Shared `Participant` registry allowing athletes to compete in multiple events, full CRUD, and multi-criteria LINQ search/filtering.

\* Includes pre-seeded demo data and supports custom tournaments (e.g., \*Gothamchess Summer Competition\*).



\### Tasks 5–6 — Developer Portfolio Website (`portfolio/`)



\* Modular structure: `index.html`, `/css`, `/js` (`main.js`, `theme.js`, `navigation.js`, `projectsData.js`, `projects.js`, `animations.js`, `form.js`), `/img`, `/assets`.

\* Responsive layout (desktop, tablet, mobile) with dark/light theme switcher persisted in `localStorage`.

\* Scroll reveal animations (`IntersectionObserver`), mobile burger menu, project category filtering, details modal with click-to-zoom lightbox, and validated contact form with `localStorage` draft \& submission history.

