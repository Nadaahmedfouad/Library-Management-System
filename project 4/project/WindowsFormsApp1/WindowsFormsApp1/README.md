# 📚 Library Management System (C# WinForms + SQL Server, OOP-Based)

## 📌 Project Idea
The **Library Management System** is a Windows Forms Application developed in **C#** that demonstrates how **Object-Oriented Programming (OOP)** principles can be applied to build a real-world management system.  
It simulates a digital library where administrators can manage books, employees, and students, while also handling borrowing and returning of books.

---

## 🧑‍💻 Object-Oriented Design
This project was built around **core OOP principles**:

- **Encapsulation** – Each entity (Book, Student, Employee) is modeled as a class with its own attributes and methods.
- **Inheritance** – Specialized classes extend base classes.
    - Example: `Employee` → `PaidEmployee` (inherits employee properties and adds salary).
- **Polymorphism** – Shared methods like `insert()` are overridden in subclasses to provide entity-specific behavior.
- **Abstraction** – Higher-level operations (like managing data) are separated from UI logic.

---

## ✨ Features
- **Books Management** – add, edit, delete, and search books.
- **Students Management** – register and manage student information.
- **Employees Management** – manage staff; supports both generic employees and `PaidEmployee` with salary data.
- **Borrow & Return** – track issued books, due dates, and returns.
- **Custom UI** – Tooltips and custom controls (e.g., `CircularPictureBox`) for user-friendly navigation.

---

## 🛠️ Tools & Technologies
- **C#** with **.NET Framework (Windows Forms)**
- **Microsoft SQL Server** as the database backend
- **ADO.NET (SqlConnection, SqlCommand)** for database interaction
- **Visual Studio** as the IDE

---

