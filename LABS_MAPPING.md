# SmartPlan — Mapping to the 7 Course Labs

This document provides an explicit, line-by-line guide demonstrating how **SmartPlan** incorporates and proves every concept taught across **Lab 01 through Lab 07**.

---

## 🏛️ Architecture Overview (Lab 06 Foundation)

The solution follows the strict decoupled **Three-Project Architecture**:
```
C:\medterm
├── SmartPlan.sln / SmartPlan.slnx
├── SmartPlan.Core/                  (net10.0 Pure Class Library — No MAUI references)
│   ├── Models/                      (CourseItem, AcademicTaskItem, StudySessionItem, DraftSnapshot)
│   ├── Services/                    (IDraftStore, IMainThread, INavigationService, ISmartPlanService)
│   └── ViewModels/                  (StudentHomeViewModel, StudentPlannerViewModel, AddTaskViewModel, CourseDetailViewModel)
├── frontend/SmartPlan.Mobile/       (.NET MAUI Application — Targets Android & Windows)
│   ├── Services/                    (MauiDraftStore, MauiMainThread, ShellNavigation, LocalSmartPlanService)
│   ├── Views/                       (StudentHomePage, StudentPlannerPage, CourseDetailPage, AddTaskModalPage, BenchmarkPage)
│   ├── App.xaml.cs                  (Window Lifecycle Event Logging)
│   └── MauiProgram.cs               (IoC / Dependency Injection Configuration)
└── SmartPlan.Tests/                 (xUnit Automated Test Suite — Targets SmartPlan.Core)
    ├── Fakes.cs                     (FakeDraftStore, InlineMainThread, FakeNavigationService, ScriptedSmartPlanService)
    ├── DraftStoreTests.cs           (Lab 02 State Restoration tests)
    ├── NavigationTests.cs           (Lab 04 navigation tests)
    ├── ValidationMvvmTests.cs       (Lab 05 CanExecute MVVM tests)
    └── PlannerConcurrencyTests.cs   (Lab 07 Cancellation & Latest-Only Concurrency tests)
```

---

## 🔍 Explicit Verification of the 7 Labs

### 1. Lab 01 — Window Lifecycle Logging & Safe Save Points
- **Files:** `frontend/SmartPlan.Mobile/App.xaml.cs`
- **What is implemented:**
  - Overrides `CreateWindow(IActivationState?)`.
  - Hooks all **6 Window Lifecycle Events**:
    `window.Created`, `window.Activated`, `window.Deactivated`, `window.Stopped`, `window.Resumed`, `window.Destroying`.
  - Logs timestamps to debug output: `[Lifecycle] HH:mm:ss.fff {EventName}`.
  - Automatically triggers draft auto-save during `Stopped` / `Deactivated` because Android can kill processes without firing `Destroying`.

### 2. Lab 02 — State Restoration & Draft Persistence
- **Files:** `DraftSnapshot.cs`, `IDraftStore.cs`, `MauiDraftStore.cs`, `AddTaskViewModel.cs`, `MauiProgram.cs`, `DraftStoreTests.cs`
- `DraftSnapshot` carries a `Version`; a snapshot from another version, or a corrupt one, is ignored.
- `AddTaskViewModel` is a **singleton**, so `App` (save points) and the page share one instance.
- The draft is restored once per process, when the New Task page first appears.
- Saving an emptied form removes the stale draft; backgrounding before the page was opened keeps it.

### 3. Lab 03 — Adaptive Layout & Accessibility
- **Files:** `AddTaskModalPage.xaml`, `StudentHomePage.xaml`, `BenchmarkPage.xaml(.cs)`, `FormFactory.cs`
- The task form is one flat `Grid` inside a `ScrollView`; `AdaptiveTrigger` switches to two columns from 700 units.
- Headings, hints and descriptions use `SemanticProperties`; buttons are at least 48 units high.
- The Benchmark tab times nested stacks against the flat Grid (run it in Release).

### 4. Lab 04 — Navigation Architecture
- **Files:** `Routes.cs`, `INavigationService.cs`, `ShellNavigation.cs`, `AppShell.xaml(.cs)`, `CourseDetailPage.xaml.cs`, `NavigationTests.cs`
- ViewModels navigate through `INavigationService`; only `ShellNavigation.cs` uses `Shell.Current`.
- Only the course code travels in the route; the detail page loads its data in `OnAppearing`.

### 5. Lab 05 — State and MVVM
- **Files:** `AddTaskViewModel.cs`, `ValidationMvvmTests.cs`
- `[ObservableProperty]`, `[RelayCommand(CanExecute)]`, `[NotifyCanExecuteChangedFor]`, `[NotifyPropertyChangedFor]`.
- Validation lives in the ViewModel; the page code-behind only forwards its lifecycle events.

### 6. Lab 06 — Dependency Injection & Testing
- **Files:** `MauiProgram.cs`, `Fakes.cs`, all tests
- Core has no MAUI reference. Store, navigation and main thread are injected through constructors.
- `TitleError` and `CourseCodeError` are ViewModel properties; `SaveTaskAsync` guards itself.
- 19 unit tests run without an emulator.

### 7. Lab 07 — UI Thread and Concurrency
- **Files:** `StudentPlannerViewModel.cs`, `LocalSmartPlanService.cs`, `MauiMainThread.cs`, `PlannerConcurrencyTests.cs`
- Typing, a new search and leaving the page cancel the running work; `cts == _cts` lets only the latest reply write.
- The schedule is computed in `Task.Run`; progress is a `Func<int, Task>` marshalled through `IMainThread` (no `async void` lambda).
- The cancellation tests never release the fake reply: only the token can end the search.

---

## 🚀 How to Run

### 1. Launch Mobile Preview on Windows
Double-click `Run-Mobile-UI.bat` or run:
```powershell
dotnet run --project frontend/SmartPlan.Mobile/SmartPlan.Mobile.csproj -f net10.0-windows10.0.19041.0
```

### 2. Run All Automated Unit Tests (100% Passing)
```powershell
dotnet test SmartPlan.Tests/SmartPlan.Tests.csproj
```
