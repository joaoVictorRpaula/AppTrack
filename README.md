# AppTrack

Guide to run the **AppTrack** project locally

---

## 🧩 Prerequisites

Before starting, make sure you have installed:

- [.NET SDK 9](https://dotnet.microsoft.com/)
- [Node.js (with npm)](https://nodejs.org/)

---

## 🧩 Technologies Used

- **.NET 9**
- **Entity Framework Core** (ORM)
- **SQLite** (local database)
- **Angular v20**
- **xUnit / Moq** (unit testing)

---

## 📁 Project Structure

The project is divided into layers following a clean architecture approach, making the code modular, testable, and easy to maintain.

### Explanation

- **AppTrack.API** → Handles HTTP requests, routes, and exposes endpoints through controllers.  
- **AppTrack.DOMAIN** → Contains the main business entities and interfaces.  
- **AppTrack.CORE** → Implements business rules and orchestrates the use cases.  
- **AppTrack.INFRA** → Manages data persistence, repository implementations, and database mappings.  
- **AppTrack.Tests** → Contains unit tests for services, repositories, and controllers.

This structure promotes **separation of concerns**, **scalability**, and **testability** across the application.

## 🚀 How to Run the Project

Follow the steps below to run the **AppTrack** project locally.

---

### 1- Clone the Repository
```bash
git clone https://github.com/joaoVictorRpaula/AppTrack.git
cd AppTrack
```
### 2- Run Unit Tests
```bash
cd AppTrack/AppTrack.Tests
dotnet test
```
### 3- Run the Back-End (.NET API)
```bash
cd ../../ (Just if you are in AppTrack/AppTrack.Tests go back two folders)
cd AppTrack/AppTrack.API
dotnet restore
dotnet run
```
The API will start automatically at:
👉 http://localhost:5189

The Swagger interface with all available API endpoints is available at http://localhost:5189/index.html

### 4- Run the Front-End (Angular)
```bash
cd UI/AppTrack
npm install
npm start
```
The Angular app will run at:
👉 http://localhost:4200
