# Advanced C# Stack-Based Calculator

A robust **Windows Forms** application built with **.NET Framework** that evaluates complex mathematical expressions. Unlike standard calculators, this tool handles operator precedence and nested parentheses by implementing the **Shunting-yard algorithm** to convert expressions from Infix to Postfix notation.

---

## 🚀 Features

*   **Complex Expression Parsing:** Supports nested parentheses and standard arithmetic operators (+, -, *, /).
*   **Precision Handling:** Full support for floating-point (decimal) numbers.
*   **Advanced Logic:** Utilizes **Stack** data structures for expression evaluation.
*   **Operator Precedence:** Correctly handles Order of Operations (PEMDAS/BODMAS).
*   **User-Friendly Interface:** Clean WinForms UI designed in Visual Studio 2022.

---

## 🛠️ Built With

*   **Language:** C#
*   **Framework:** .NET Framework
*   **IDE:** Visual Studio 2022
*   **UI:** Windows Forms (WinForms)

---

## 🧠 How It Works

The core of this application relies on a two-step mathematical evaluation process using a Stack data structure:

### 1. Infix to Postfix Conversion
The application takes the raw input string (e.g., `3 + 4 * (2 - 1)`) and converts it into **Reverse Polish Notation (RPN)** using the **Shunting-yard algorithm**. This eliminates the need for parentheses and makes operator precedence explicit.

---

### 2. Postfix Evaluation
Using a **Stack** data structure, the postfix expression is evaluated:
*   **Operands** (numbers) are pushed onto the stack.
*   When an **Operator** is encountered, the necessary operands are popped, the operation is performed, and the result is pushed back.
*   The final value remaining on the stack is the result.

---

## 💻 Usage Example

1.  Enter a complex expression: `10.5 + (2 * 3.2) / 2`.
2.  The application processes the string and converts it to postfix: `10.5 2 3.2 * 2 / +`.
3.  The result `13.7` is displayed instantly.

---

## 👤 About the Author

**Ebrahim Hasan**
A passionate Software Developer with a solid foundation in Computer Science. My journey started with learning the basics of the C++ language (Functional programming), then mastering **Algorithms, Object Oriented Programming and Data Structures** in C++, then learning C#, .NET and SQL Server Database, which paved the way for building complex systems using **C# and .NET**.

* **Expertise:** Desktop Applications (WinForms), SQL Server Database Design, and Logic Automation.
* **Key Projects:** Driver License Management System, Code Generator Tool.
* **Current Goal:** Transitioning into Web Full-stack Development (C#/.NET Backend).

---
📫 **Connect with me:**
* 📧 **Email:** [ebrahim.hasan.dev@gmail.com](mailto:ebrahim.hasan.dev@gmail.com)
* 💼 **LinkedIn:** [Your Profile Name](https://linkedin.com/in/ebrahim-hasan-dev)
