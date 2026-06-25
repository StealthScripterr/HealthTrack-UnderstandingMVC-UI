## 🎯 Assignment Brief

**Client:** HealthTrack — a fitness tracking SaaS platform

**Your job:** Build the **view layer** of their web application from scratch. No starter code. You architect it, you wire it, you build it.

---

## 📋 Requirements

### Layout Requirements

```
1. Public layout (_Layout.cshtml)
   - Navbar with: Home, Plans, About links
   - Footer with copyright year
   - Optional Scripts section

2. Member layout (_MemberLayout.cshtml)
   - Nested inside _Layout
   - Left sidebar with: Dashboard, Workouts, Nutrition, Progress links
   - Scripts section relay pattern

3. _ViewStart at root → public layout
   _ViewStart in Views/Member/ → member layout
```

---

### Partial View Requirements

```
4. _WorkoutCard.cshtml (strongly typed)
   ViewModel must include:
   - WorkoutName    (string)
   - DurationMins   (int)
   - CaloriesBurned (int)
   - Difficulty     (enum: Easy, Medium, Hard)
   - IsCompleted    (bool)

   Rendering rules:
   - Completed workouts show a ✅ badge
   - Difficulty renders as colored label:
     Easy → green, Medium → orange, Hard → red
   - Show "Mark Complete" button only if NOT completed
```

---

### View Component Requirements

```
5. StreakCounterViewComponent
   - Reads current streak from session ("CurrentStreak" key)
   - Accepts a parameter: showFlame (bool, default true)
   - If showFlame = true AND streak > 0: renders 🔥 with count
   - If showFlame = false: renders just the number
   - If streak = 0 or session empty: renders "Start your streak today!"
   - Lives in: Views/Shared/Components/StreakCounter/Default.cshtml

6. Dynamic layout switching
   - Views/Member/Dashboard.cshtml sets ViewData["IsWeekendMode"] = true
     on Saturdays and Sundays (use DateTime.Now.DayOfWeek)
   - Layout reads this and adds CSS class "weekend-mode" to <body>
   - Weekday body: <body>
   - Weekend body: <body class="weekend-mode">
```

---

### Controller Requirements

```
7. HomeController
   - Index() → public home page
   - Seeds session: "CurrentStreak" = "12"

8. MemberController
   - Dashboard() → member dashboard
   - Seeds 4 WorkoutCardViewModels (mix of completed/incomplete,
     mix of difficulties)
```

---

### Views Required

```
9.  Views/Home/Index.cshtml
    - Uses public layout (via _ViewStart)
    - Shows: "Welcome to HealthTrack"
    - Invokes StreakCounter with showFlame = true
    - Has Scripts section

10. Views/Member/Dashboard.cshtml
    - Uses member layout (via Member/_ViewStart)
    - ViewData["Title"] = "My Dashboard"
    - Weekend mode logic (requirement 6)
    - Renders 4 workout cards using _WorkoutCard partial
    - Invokes StreakCounter with showFlame = false
    - Has Scripts section
```

---

## ✅ Acceptance Checklist

Before submitting, verify every item:

```
Layout & Nesting
☐ Public layout renders correctly on Home/Index
☐ Member layout nested inside public layout on Member/Dashboard
☐ _ViewStart correctly assigns layouts at each folder level
☐ Scripts section relay works — no runtime errors

Partial View
☐ _WorkoutCard renders for all 4 workouts
☐ ✅ badge appears only on completed workouts
☐ Difficulty label color changes per enum value
☐ "Mark Complete" button hidden on completed workouts

View Component
☐ StreakCounter shows 🔥12 on Home (showFlame=true)
☐ StreakCounter shows 12 on Dashboard (showFlame=false)
☐ "Start your streak today!" renders when streak = 0

Dynamic Layout
☐ <body class="weekend-mode"> on Saturday/Sunday
☐ <body> with no class on weekdays
☐ Verify via View Source in browser

Controllers
☐ Session seeded correctly in HomeController
☐ 4 WorkoutCardViewModels passed from MemberController
```

---

## 📐 Rules

```
1. No ViewData-based partials — use strongly typed ViewModels only
2. No domain entities passed to views — ViewModels only
3. decimal for any money fields (no double)
4. InvokeAsync not Invoke on View Components
5. HttpContext base property — no IHttpContextAccessor injection
6. Empty @section Scripts {} where no scripts needed
7. All properties PascalCase
```

---


## Noted — Moving Forward

Since the assignment is complete and running on your end, I'll trust your implementation and move to the Interview FAQ.

If any question below exposes a gap, we'll trace it back to the relevant chunk.

---

# INTERVIEW FAQ CHUNK

## 📋 FULL INDEX (Always Visible)

| # | Chunk | Status |
|---|-------|--------|
| **1** | Layout Views — Foundations | ✅ |
| **2** | Layout Views — Advanced Wiring | ✅ |
| **3** | Nested Layout Views | ✅ |
| **4** | Partial Views | ✅ |
| **5** | View Components — Foundations | ✅ |
| **6** | View Components — Advanced | ✅ |
| **H** | Hands-On Practice | ✅ |
| **A** | Assignment | ✅ |
| **I** | 👉 **Interview FAQ** | 10 senior-level questions |
| **R** | Quick Revision | 10 cold-recall questions |

---

## 📐 Rules

```
- Answer each question yourself first
- I grade and refine after each answer
- No looking back at notes
- Answer like you're in a real interview
- Type answers one question at a time OR all 10 together
```

---

## 10 Interview Questions

---

**Q1.**
> What is the difference between a Layout View and a Partial View? When would you choose one over the other?

    Layout view - chrome, the template the outer shell of the page, has sections, can have nested layouts, and is invoked by setting Layout = "path" in a view or _ViewStart. 
    Partial view - reusable chunk of UI that can be rendered inside any view or layout, does not have sections, cannot have nested layouts, and is invoked by @Html.Partial("path", model) or @await Html.PartialAsync("path", model). You choose a layout when you want to define the overall structure of a page and reuse it across multiple views. You choose a partial view when you want to encapsulate a specific piece of UI that can be reused within different views or layouts.

**Q2.**
> What does `_ViewStart.cshtml` do, and what happens if you have one at the root `Views/` folder AND one inside `Views/Admin/`?

    `_ViewStart.cshtml` is executed before any view is rendered and is typically used to set the `Layout` property for views. If you have one at the root `Views/` folder, it applies to all views unless overridden. If you have another `_ViewStart.cshtml` inside `Views/Admin/`, it will override the root `_ViewStart.cshtml` for views within the `Admin` folder.

**Q3.**
> A teammate reports that a `@section Scripts` defined in a view is not executing in the browser. The layout has `@RenderSection("Scripts", required: false)`. What are the three possible causes you'd investigate?

---

**Q4.**
> What is the difference between `required: true` and `required: false` on `RenderSection`? Give a real-world example of when you'd use each.

---

**Q5.**
> Why can't a Partial View fetch its own data from a database? How does a View Component solve this?

---

**Q6.**
> A View Component is not rendering when using `<vc:my-component />` Tag Helper syntax, but works fine with `@await Component.InvokeAsync("MyComponent")`. What is the cause and fix?

---

**Q7.**
> What properties does the `ViewComponent` base class expose directly, and why does this matter in production code?

---

**Q8.**
> You have a three-level layout chain: `View → _DashboardLayout → _AdminLayout → _Layout`. A `@section Scripts` defined in the View needs to reach `_Layout`. Walk through exactly what needs to happen at each level.

---

**Q9.**
> What is the difference between `PartialViewResult` and `ViewComponentResult` when returned from a controller? When would you use each?

---

**Q10.**
> A junior dev uses `double` for a `Price` property in a ViewModel. You raise a PR comment blocking it. Explain your reasoning — what specific problem does `double` cause with monetary values, and what is the correct type?

