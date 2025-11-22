# 📘 Notes API
### .NET 8 · Minimal API · Clean Architecture · EF Core InMemory

This is a lightweight Notes CRUD API built using .NET 8 Minimal API with a clean, simple architecture.
It uses EF Core InMemory, meaning no database setup and no migrations are required.

The project runs instantly with:
```bash
dotnet run
```

## 🚀 Features

- ✔ Built using **.NET 8 Minimal API**  
- ✔ EF Core InMemory database 
- ✔ Clean, maintainable folder structure
- ✔ Repository pattern 
- ✔ Global error handling middleware  
- ✔ CRUD operations for Notes  
- ✔ Keyword search (GET /notes?keyword=...)
- ✔ Swagger UI enabled

---

## 📁 Project Structure

```
NotesApi/
 ├── Application/
 │    └── Interfaces/
 │         └── INoteRepository.cs
 │
 ├── Domain/
 │    └── Note.cs
 │
 ├── DTOs/
 │    ├── CreateNoteDto.cs
 │    └── UpdateNoteDto.cs
 │
 ├── Endpoints/
 │    └── NotesEndpoints.cs
 │
 ├── Infrastructure/
 │    ├── Data/
 │    │    └── NotesDbContext.cs
 │    └── Repositories/
 │         └── NoteRepository.cs
 │
 ├── Middleware/
 │    └── ErrorHandlingMiddleware.cs
 │
 ├── Program.cs
 ├── NotesApi.csproj
 └── README.md

```

---

## 🛠️ Prerequisites

- Install **.NET 8 SDK**  
  https://dotnet.microsoft.com/download/dotnet/8.0

---

## ▶️ How to Run

### **1. Restore dependencies**
```bash
dotnet restore
```

### **2. Run the project**
```bash
dotnet run
```

### **3. Open API documentation**
Open Swagger UI in your browser:

```
http://localhost:5000/swagger
```

---

## 📌 API Endpoints

### ➕ Create Note  
**POST** `/notes`

**Request Body:**
```json
{
  "title": "My First Note",
  "content": "Something optional..."
}
```

---

### 📄 Get All Notes  
**GET** `/notes`  
**GET** `/notes?keyword=search`

---

### 🔍 Get Note by ID  
**GET** `/notes/{id}`

---

### ✏️ Update Note  
**PUT** `/notes/{id}`
**Request Body:**
```json
{
  "title": "Updated Title",
  "content": "Updated content."
}
```

---

### ❌ Delete Note  
**DELETE** `/notes/{id}`

