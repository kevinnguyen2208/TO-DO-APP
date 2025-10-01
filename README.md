# TODO App

A simple TODO list application built with **Angular (frontend)** and **.NET (backend)**. The app allows users to view, add, and delete TODO items. Data is stored in memory (no database setup required).

---

## Features

- View your TODO list
- Add new TODO items
- Delete TODO items
- Backend managed in-memory (stateless storage)
- Follows best practices for clean code, architecture, and testing
- Angular 20 Frontend
- .NET 9 Backend

---

## Project Structure

```
todo-app/
├── todo-api/   # .NET 9 backend
└── todo-ui/    # Angular 20 frontend
```

---

## Backend Setup (todo-api)

### 1. Open the solution

```bash
cd todo-api
```

Open `todo-api.sln` in Visual Studio or Rider.

### 2. Restore NuGet packages

```bash
dotnet restore
```

### 3. Run the project

```bash
dotnet run
```

The API will be available at: **http://localhost:5282/api/system**

---

## Frontend Setup (todo-ui)

### 1. Navigate to the frontend folder

```bash
cd todo-ui
```

### 2. Install dependencies

```bash
npm install
```

### 3. Start the Angular dev server

```bash
ng serve
```

The UI will be available at: **http://localhost:4200**

---

## Prerequisites

- .NET 9 SDK
- Node.js (LTS)
- Angular CLI

---

## Testing

### Backend
Run unit tests via:

```bash
dotnet test
```

### Frontend
Run Angular tests via:

```bash
ng test
```

---

## Notes

- Data is stored in-memory only — restarting the backend will reset the TODO list.
- No additional setup beyond `npm install` and restoring NuGet packages.
