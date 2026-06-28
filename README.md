# ProTask API 🚀

A high-performance, asynchronously decoupled task management REST API built using **.NET 10**, **C#**, **Entity Framework Core**, and **SQLite**. This architecture is explicitly designed around clean coding paradigms, robust request validation, and global defensive fault interception.

---

## 🏗️ Architectural Layout & Separation of Concerns

The project strictly follows the **Separation of Concerns (SoC)** principle to decouple network protocols, domain processing, and physical data persistence layers:

-----------------------

ProTask/
├── Controllers/       # Presentation Layer (HTTP Route Handlers & Content Negotiation)
├── DTOs/              # Data Transfer Objects (Network Over-Posting Security Shields)
├── Models/            # Domain Layer (Database Entities & Core Rules)
├── Data/              # Persistence Context (Entity Framework Configuration & Seed Configs)
├── Repositories/      # Abstraction Layer (Data Access Isolation & Structural Queries)
└── Middleware/        # Pipeline Layer (Centralized Exception Interception)


### 👥 The "Restaurant" Analogy (How it works)
* **The Request (`curl`):** The client placing an order.
* **The DTO (`CreateTaskDto`):** The order slip checking constraints instantly at the door.
* **The Controller (`TasksController`):** The waiter route manager orchestrating incoming requests.
* **The Repository (`TaskRepository`):** The chef isolating backend pantry operations.
* **The Middleware (`ExceptionMiddleware`):** The manager gracefully intercepting mistakes unseen by clients.

---

## ⚡ Core Technical Features

* **Advanced Validation Layers:** Rejects unmapped parameters instantly using declarative Data Annotations inside dedicated `CreateTaskDto` and `UpdateTaskDto` footprints.
* **High-Throughput Asynchrony:** Leverages thread-safe, non-blocking `async/await` patterns up the entire execution stack to maximize pipeline velocity.
* **$O(\log n)$ Query Optimizations:** Implements structural Fluent API composite index rules on target high-frequency foreign keys (`AssignedToUserId`) to protect DB read performance at scale.
* **Centralized Exception Interception:** Features dedicated pipeline middleware that traps unhandled server exceptions globally, formatting safe **HTTP 500 Internal Server Error** contracts.

---

## 🛠️ Local Development & Quick Start

### Prerequisites
* .NET 10 SDK installed on your workstation.

### 1. Build and Compile
Initialize dependencies and build the artifact layout:
```bash
dotnet build