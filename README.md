# Recipe Book — Full-Stack Take-Home

A small full-stack **Recipe Book** app: log in, then view, create, edit, and delete
recipes.

- **Frontend** — React + [Material UI (MUI)](https://mui.com/), built with Vite.
- **Backend** — ASP.NET Core Web API (.NET 10) with an in-memory EF Core database
  (no external DB or setup needed). Seeds a few sample recipes on startup.

The frontend calls the backend at **`http://localhost:5035`**, so both services must be
running locally for the app to work.

---

## The assignment

This project **runs**, but it has a number of bugs.

Your job:

1. Get **all backend tests passing** (`dotnet test`).
2. Fix **every item** in the checklist below so the app behaves as described.
3. **Do not edit the tests** to make them pass — fix the code under test. That being said, you can always add more tests if you like.

Both services should start cleanly from a fresh clone before you change anything — the
issues are in behavior, not in getting things to run. There is no expectation that you use
or avoid any particular tools; we care about the reasoning and the result.

### Checklist

- [ ] Deleting a recipe that does not exist returns a success response.
- [ ] The login endpoint accepts invalid credentials.
- [ ] Editing a recipe and saving appears to succeed, but the change is not
  actually saved.
- [ ] The **Created** column in the recipe table shows `Invalid Date`.
- [ ] The recipe details does not display the recipe's **ingredients**.
- [ ] After creating a new recipe, it does not appear in the list at first.
- [ ] Clicking **New Recipe** after editing an existing recipe shows the previous
  recipe instead of an empty form.
- [ ] The UI works but is plain. Improve the overall look and feel. Design sense is part of the
  evaluation; there is no single right answer here.

---

## Features (intended behavior)

- Simple login (demo user: **`admin`** / **`password`**)
- List all recipes in a table, newest first
- Double-click a row to open a details dialog
- Create, edit, and delete recipes

### API endpoints

| Method | Route                | Description        |
|--------|----------------------|--------------------|
| POST   | `/api/auth/login`    | Log in, get token  |
| GET    | `/api/recipes`       | List all recipes   |
| GET    | `/api/recipes/{id}`  | Get one recipe     |
| POST   | `/api/recipes`       | Create a recipe    |
| PUT    | `/api/recipes/{id}`  | Update a recipe    |
| DELETE | `/api/recipes/{id}`  | Delete a recipe    |

---

## Running locally

You need **two terminals** — one for the backend, one for the frontend. The frontend only
works when the backend is also running on port **5035**.

### 1. Backend (port 5035)

Requires the .NET 10 SDK.

```bash
cd backend
dotnet run --project RecipesApi/RecipesApi.csproj
```

The API is served at `http://localhost:5035`. It uses an in-memory database, so data
resets every time you restart it.

Run the backend tests:

```bash
cd backend
dotnet test RecipesApi.sln
```

### 2. Frontend (port 5173)

Requires Node.js.

```bash
cd frontend
npm install
npm run dev
```

Open the URL Vite prints (default `http://localhost:5173`). Log in with
`admin` / `password`.

> The backend allows CORS from `http://localhost:5173`, and the frontend calls
> `http://localhost:5035/api` (see `frontend/src/api.js`). Keep those ports in sync if you
> change them.
