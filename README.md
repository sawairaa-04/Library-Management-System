# 📚 Library Management System — .NET 8 WinForms

A beginner-level desktop application built for the Advanced Programming course (SP26).
Covers every concept from the semester syllabus.

---

## Project Structure

```
LibraryMS/
├── App.Core/                    ← Business logic & data access (no UI)
│   ├── Models/
│   │   ├── Book.cs              (BookGenre enum + Book class)
│   │   ├── Member.cs            (MemberType enum + Member class)
│   │   └── BorrowRecord.cs      (BorrowStatus enum + BorrowRecord class)
│   ├── Interfaces/
│   │   ├── IBookService.cs      (contract — UI depends only on this)
│   │   ├── IMemberService.cs
│   │   └── IBorrowService.cs
│   └── Services/
│       ├── DbBookService.cs     (ADO.NET connected model — async/await)
│       ├── DbMemberService.cs
│       └── DbBorrowService.cs
│
├── App.WinForms/                ← Windows Forms UI
│   ├── Forms/
│   │   ├── MainForm.cs          (shell + sidebar + Cache-Aside navigation)
│   │   ├── BookForm.cs          (Add/Edit dialog — ShowDialog() pattern)
│   │   └── MemberForm.cs
│   ├── Views/
│   │   ├── DashboardView.cs     (stats overview UserControl)
│   │   ├── BooksView.cs         (CRUD + search UserControl)
│   │   ├── MembersView.cs       (CRUD + search UserControl)
│   │   └── BorrowView.cs        (Issue + Return UserControl)
│   └── Program.cs               ([STAThread] entry point)
│
└── Database_Setup.sql           ← Run this ONCE in SSMS
```

---

## Quick Setup (5 steps)

### Step 1 — Run the SQL script
Open **SQL Server Management Studio (SSMS)**, connect to `localhost`, open
`Database_Setup.sql` and press **F5**. This creates `LibraryDB` with sample data.

### Step 2 — Open the solution
Double-click `LibraryMS.sln` in Visual Studio 2022.

### Step 3 — Check the connection string
In `App.WinForms/Forms/MainForm.cs`, find:
```csharp
private readonly string _connStr =
    "Server=localhost; Database=LibraryDB; Integrated Security=True; TrustServerCertificate=True;";
```
Change `Server=localhost` if your SQL Server instance has a different name
(e.g. `Server=.\SQLEXPRESS`).

### Step 4 — Restore NuGet packages
Visual Studio does this automatically on first build.
Or run: `dotnet restore` in the solution folder.

### Step 5 — Run
Press **F5**. The app opens on the Dashboard.

---

## Syllabus Concepts Demonstrated

| Concept from Lectures | Where in this project |
|---|---|
| WinForms Forms + Controls + Events | All Views and Forms |
| Event handler pattern (btnX_Click) | BooksView, MembersView, BorrowView |
| UI thread / async void event handlers | All button handlers |
| ADO.NET connected model | DbBookService, DbMemberService, DbBorrowService |
| `Microsoft.Data.SqlClient` (not deprecated) | App.Core.csproj |
| `using` block for connection + reader | Every service method |
| Connection pooling | Automatic — using blocks close connections |
| `SqlParameter` — prevents SQL injection | Every service method |
| `ExecuteReader` / `ExecuteNonQuery` / `ExecuteScalar` | Used in all three services |
| `SqlDataReader` + `ReadAsync()` loop | GetAllAsync, SearchAsync |
| `MapRow()` private helper — DRY | All three services |
| `Enum.ToString()` / `Enum.Parse<T>()` | BookGenre, MemberType, BorrowStatus |
| Dynamic SQL (conditional WHERE) | SearchAsync in all services |
| LIKE `%text%` for search | SearchAsync — mirrors LINQ Contains() |
| Nullable parameters for optional filters | `BookGenre? genre`, `MemberType? type` |
| `ExecuteNonQuery` return value check | Update/Delete return `bool` |
| `async / await` throughout | Every service method + UI handlers |
| `async void` only on event handlers | All button Click handlers |
| Task<T> return types | All service interface methods |
| Disable button while async runs | SetBusy() helper in each view |
| Constructor injection | Services injected into Views via constructor |
| Interface-based design (IProductService pattern) | IBookService, IMemberService, IBorrowService |
| Explicit interface implementation | `Task<List<Book>> IBookService.GetAllAsync()` |
| Cache-Aside Pattern | MainForm._viewCache + ShowView<T>() |
| Factory Pattern (Func<T>) | `ShowView(() => new BooksView(_bookService))` |
| Multi-form navigation (Show/ShowDialog) | MainForm shows views; BookForm/MemberForm are dialogs |
| BindingSource + DataGridView | All views use `_bs.DataSource = list` |
| Value types vs Reference types | Models use classes (reference types) |
| Partial classes | WinForms forms are partial classes |

---

## Features

- **Dashboard** — total books, available copies, member count, active borrows, overdue count
- **Books** — Add, Edit, Delete, Search (by title/author/ISBN + genre filter)
- **Members** — Add, Edit, Delete, Search (by name/email + type filter)
- **Borrow/Return** — Issue book to member (checks availability), return, see active + history
- Overdue rows highlighted red automatically
- All database operations are **async** — UI never freezes
