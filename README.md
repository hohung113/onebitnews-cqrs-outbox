# onebitnews-cqrs-outbox

# OneBit News - CQRS & Outbox Demo

## Overview

This project demonstrates a modern backend architecture using **CQRS (Command Query Responsibility Segregation)**, **Outbox Pattern**, and **Event-Driven Architecture** built with **.NET 8** and **React (Vite)**.

The system ensures reliable event processing and decoupled design by storing domain events in an Outbox table and processing them asynchronously using a background worker.

---

## Architecture

```
Client (React)
        ↓
API (ASP.NET Core)
        ↓
Command Handler (MediatR)
        ↓
Domain Event
        ↓
Outbox Table (SQL Server)
        ↓
Background Service (OutboxProcessor)
        ↓
Event Handlers
   ├── Update Read Model
   ├── Send Email (Fake)
   └── Logging
```

---

## 🔄 Flow

### 📝 Create Article

- User creates article via API
- Domain event is raised
- Event stored in Outbox table

### 🚀 Submit Article

- ArticleSubmittedEvent is added to Outbox
- Background service processes event
- Multiple handlers are triggered:
  - Update article status → Submitted
  - Send email notifications
  - Write logs

---

## ✨ Features

- ✅ CQRS (Separate read & write models)
- ✅ Outbox Pattern (Reliable event delivery)
- ✅ Background processing (HostedService)
- ✅ Event-driven architecture
- ✅ Multiple handlers per event
- ✅ Read model synchronization
- ✅ Email notification simulation
- ✅ React UI demo (Create / View / Submit)
- ✅ Status lifecycle:

  ```
  Draft → Submitted → Review → Accepted → Published
  ```

---

## 🛠️ Tech Stack

### Backend

- .NET 8 (ASP.NET Core Web API)
- MediatR
- Entity Framework Core
- SQL Server

### Frontend

- React (Vite)
- Fetch API

---

## 📁 Project Structure

```
OneBitNews.Domain          → Domain entities & events
OneBitNews.Application     → CQRS (Commands, Queries, Handlers)
OneBitNews.Infrastructure  → Outbox, BackgroundService, Handlers
OneBitNews.Persistence     → DbContext
OneBitNews.Article.Api     → Main API
OneBitNews.Notification.Api→ Notification service (optional)
OneBitGateway              → API Gateway
fe                         → React frontend
```

---

## ⚙️ Setup & Run

### 1️⃣ Backend

```bash
cd OneBitNews.Article.Api
dotnet run
```

API run:

```
https://localhost:7182
```

---

### 2️⃣ Frontend

```bash
cd fe
npm install
npm run dev
```

---

## 📡 API Endpoints

### Write API

```
POST   /api/articles
POST   /api/articles/{id}/submit
```

### Read API

```
GET    /api/articles/read
GET    /api/articles/read/{id}
```

---

## 🧪 Demo Steps

1. Create a new article
2. View article list
3. Click "View Detail"
4. Click "Submit"
5. Observe logs:

   ```
    Submitting article...
    Event pushed to Outbox
    Sending email...
    Completed
   ```

---

## 💡 Key Concepts

- Eventual Consistency
- Decoupled Architecture
- Reliable Messaging (Outbox Pattern)
- Background Processing
- Idempotent Event Handling

---

## 🔥 Why Outbox Pattern?

- Prevents event loss
- Ensures atomic transaction with DB
- Supports retry & fault tolerance
- Enables async processing

---

## 📸 Demo UI

- Create article
- Table view
- View detail
- Submit article
- Real-time log simulation

---

## 🎯 Purpose

This project is built for:

- Learning advanced backend architecture
- Demonstrating CQRS + Outbox pattern
- Portfolio / Interview showcase

---

## 💬 Author

**OneBit Solutions**

---

## ⭐ Final Note

> This project showcases how to ensure reliable event processing using the Outbox pattern while maintaining a clean and scalable architecture with CQRS.
