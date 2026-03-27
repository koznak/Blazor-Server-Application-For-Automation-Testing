# 🧪 TestingApp — QA Practice Web Application

A comprehensive **Blazor Server** web application designed for practicing **manual testing** and **automation testing** (Selenium, Playwright, etc.). Every interactive element has a unique `id` attribute, making it ideal for writing reliable test scripts.

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or later)

### Run Locally

```bash
cd ForTesting
dotnet run --project TestingApp
```

The app will start at `https://localhost:5001` (or the port shown in the console).

---

## 📄 Pages Overview

| # | Page | Route | Category | Key Testing Scenarios |
|---|------|-------|----------|----------------------|
| 1 | **Home Dashboard** | `/` | — | Search/filter cards, navigation links |
| 2 | **Form Inputs & Validation** | `/forms` | Forms | Text, email, password, number, radio buttons, checkboxes, dropdowns, date picker, time picker, phone, textarea with char counter, validation errors, form submit/reset |
| 3 | **Form Submission Summary** | `/forms-summary` | Forms | Cross-page data verification — confirms submitted form values |
| 4 | **Multi-Step Wizard** | `/wizard` | Forms | 3-step workflow (Personal → Preferences → Review), step validation, progress indicator, radio buttons, checkboxes, dropdowns, submit |
| 5 | **Interactive Elements** | `/interactive` | Interactions | Buttons (click counter), double-click, right-click context menu, hover reveal, toggle switches, tabs, accordion, dropdown, range slider, color picker |
| 6 | **Modals & Dialogs** | `/modals` | Dialogs | Basic modal, form modal, confirm modal, alert modal, nested modal (inner/outer) |
| 7 | **Alerts, Toasts & Notifications** | `/alerts` | Dialogs | Dismissible static alerts (4 types), auto-dismiss toast stack (3s), inline notification, confirm-before-delete flow |
| 8 | **Dynamic Content** | `/dynamic` | Async | Async loading (2s delay), progress bar, countdown timer, notifications, auto-refresh counter, delayed element appearance (3s — for `WebDriverWait` practice) |
| 9 | **Table Manipulation** | `/table` | Data | Sorting (3 columns), filtering/search, pagination, row checkbox selection, select-all, inline edit (save/cancel), add new user form, delete row, delete selected |
| 10 | **Special Elements** | `/special` | Advanced | Drag & drop, file upload (`InputFile`), autocomplete, checkbox multi-select, tooltips, enable/disable toggle, show/hide elements |
| 11 | **Navigation Practice** | `/navigation` | Advanced | Internal/external links, iframe with embedded page, URL query parameter reader, keyboard input capture, anchor links, viewport size display |
| 12 | **iFrame Content** | `/iframe-content` | Advanced | Simple page loaded inside an iframe — input, button, and output for iframe switching practice |
| 13 | **Login** | `/login` | Auth | Username/password inputs, "Remember Me" checkbox, credential validation, error/success messages, redirect on success |
| 14 | **Login Dashboard** | `/login-dashboard` | Auth | Protected page (auth guard), welcome message, session info, quick action buttons, logout |

---

## 🆔 Element ID Naming Convention

Every interactive element has a unique, stable `id` attribute following this pattern:

```
{page}-{element-type}-{descriptor}
```

### Examples

| Element | ID |
|---------|-----|
| Login username input | `login-input-username` |
| Login submit button | `login-btn-submit` |
| Form first name field | `forms-input-firstName` |
| Form radio button (Free plan) | `forms-radio-plan-free` |
| Table delete button for user 3 | `table-btn-delete-3` |
| Table row checkbox for user 2 | `table-checkbox-2` |
| Wizard "Next" button | `wizard-btn-next` |
| Toast notification | `alerts-toast-{id}` |
| Modal close button (basic) | `modals-close-basic` |
| Nav link to Forms page | `nav-forms` |

### Using IDs in Test Frameworks

**Selenium (C#)**
```csharp
driver.FindElement(By.Id("login-input-username")).SendKeys("testuser");
driver.FindElement(By.Id("login-input-password")).SendKeys("password123");
driver.FindElement(By.Id("login-btn-submit")).Click();

// Verify redirect
var welcome = driver.FindElement(By.Id("dashboard-welcome"));
Assert.IsTrue(welcome.Text.Contains("testuser"));
```

**Selenium (Python)**
```python
driver.find_element(By.ID, "login-input-username").send_keys("testuser")
driver.find_element(By.ID, "login-btn-submit").click()

# Wait for delayed element
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC
element = WebDriverWait(driver, 5).until(
    EC.presence_of_element_located((By.ID, "dynamic-delayed-element"))
)
```

**Playwright (JavaScript)**
```javascript
await page.locator('#login-input-username').fill('testuser');
await page.locator('#login-btn-submit').click();
await expect(page.locator('#dashboard-welcome')).toContainText('testuser');
```

---

## 🔐 Test Credentials

| Field | Value |
|-------|-------|
| Username | `testuser` |
| Password | `password123` |

---

## 🧩 Testing Scenarios by Skill

### Beginner
- Fill out forms and verify validation messages
- Click buttons and verify state changes (counters, toggles)
- Navigate between pages using the sidebar
- Submit a form on `/forms` and verify data on `/forms-summary`

### Intermediate
- Complete the 3-step wizard and verify the review step
- Sort, filter, and paginate the user table
- Dismiss alerts and verify toast auto-dismiss (timing)
- Login with valid/invalid credentials and verify error/success flows
- Use select-all checkbox and delete multiple selected rows

### Advanced
- Switch to iframe and interact with elements inside it
- Handle right-click context menus
- Wait for delayed elements (`WebDriverWait` / `expect`)
- Drag and drop items between containers
- Inline edit a table row (click Edit → modify → Save/Cancel)
- Verify query parameters by navigating to `/navigation?user=John&role=admin`
- Test enable/disable toggling and verify disabled elements are not interactable

---

## 📁 Project Structure

```
ForTesting/
├── ForTesting.sln
└── TestingApp/
    ├── Program.cs                          # Service registration & app config
    ├── Components/
    │   ├── App.razor
    │   ├── Routes.razor
    │   ├── _Imports.razor
    │   ├── Layout/
    │   │   ├── MainLayout.razor            # Page layout (sidebar + content)
    │   │   ├── MainLayout.razor.css
    │   │   ├── NavMenu.razor               # Sidebar navigation (all pages)
    │   │   └── NavMenu.razor.css           # Sidebar styling & icons
    │   └── Pages/
    │       ├── Home.razor                  # Dashboard with page cards
    │       ├── FormInputsPage.razor        # Form inputs & validation
    │       ├── FormSubmissionSummaryPage.razor  # Cross-page data display
    │       ├── WizardFormPage.razor         # Multi-step wizard
    │       ├── InteractiveElementsPage.razor    # Buttons, tabs, accordion
    │       ├── ModalDialogPage.razor        # Modal dialogs
    │       ├── AlertsToastsPage.razor       # Alerts & toast notifications
    │       ├── DynamicContentPage.razor     # Async/loading/timers
    │       ├── TableManipulationPage.razor  # Table CRUD operations
    │       ├── SpecialElementsPage.razor    # Drag-drop, file upload
    │       ├── NavigationPracticePage.razor  # Links, iframe, query params
    │       ├── IFrameContent.razor          # Content loaded in iframe
    │       ├── LoginPage.razor              # Login page
    │       └── LoginDashboardPage.razor     # Protected dashboard
    ├── Models/
    │   ├── FormData.cs
    │   ├── FormSubmissionData.cs            # Form model with validation
    │   ├── Product.cs
    │   ├── User.cs
    │   ├── ValidationError.cs
    │   └── WizardFormData.cs               # Wizard form model
    └── Services/
        ├── FileHandlingService.cs
        ├── FormSubmissionStateService.cs    # Cross-page form state
        ├── FormValidationService.cs
        ├── LoginStateService.cs            # Auth state (login/logout)
        ├── NotificationService.cs
        └── TestDataService.cs
```

---

## 🛠 Built With

- **Blazor Server** (.NET 10) — interactive server-side rendering
- **Bootstrap 5** — responsive UI components
- **Scoped CSS** — component-isolated styles with SVG icons

---

## 📝 License

This project is for educational and testing practice purposes.
"# Blazor-Server-Application-For-Automation-Testing" 
