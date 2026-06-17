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
