# Online Food Ordering System

A full ordering flow in plain C++, saved to text files between runs, with a Windows Forms frontend I added after the course.

## Overview

A console food-ordering system for the Computer Programming and Problem Solving course at MIU (2024/2025), built by a team of five: Zeiad Ahmed, Farah Ahmed Abdelsamea, Farah Ahmed ElSayed, Mohab Ibrahim El Sayed and Youssef Mohammed Refaat.

Customers register or log in, browse a 16-item menu in four categories, build a cart, check out, track the order and look back at their order history. It was written before the course reached object-oriented programming, so the whole domain is modelled with structs and fixed-size arrays, and each flow is a set of small functions working on that shared data.

The course version runs in the console. After the course ended, I (Zeiad) built a desktop frontend for it on my own in C# and Windows Forms, the same toolkit our Hangman project used. It isn't part of the graded submission. The team's C++ program is unchanged, and both versions read and write the same data files.

## Technical deep dive

**Structs instead of classes.** An `order` struct is one line item. A `FinalOrder` groups line items with a total and an `OrderStatus` enum (preparing, on the way, delivered). A `customer` struct holds the account details plus a fixed-size array of that customer's past orders.

**Text files as the database.** `customers.txt` and `orders.txt` are comma-separated files written by hand. Each line of `orders.txt` repeats a group of item fields for however many items that order had. At startup both files are read back with `istringstream` and a mix of `>>` and `getline(..., ',')`.

**Business rules as constants.** Checkout multiplies the subtotal by `TAX_RATE` (1.12, so 12% tax) and adds a flat `DELIVERY_CHARGE` of 50 EGP. A cart holds at most `MAX_ITEMS_PER_ORDER` (20) items, and the system holds up to 50 customers. Checking out marks the customer's previous order as delivered before the new one is created.

**Input checks on sign-up.** Each field has its own rule: names allow letters and spaces only, an email needs an `@` plus at least one letter and one digit, and a phone number must be digits only. The customer is only added once every field passes.

**The WinForms frontend.** Windows Forms can't call into a console C++ program, so `FoodStore.cs` ports the logic to C# line for line: the same menu and prices, the same validation rules, tax, delivery charge, cart limit and "previous order becomes delivered" rule, and the same comma-separated file format. Everything sits in one window: a dark sidebar for navigation and the signed-in customer, then pages for logging in or signing up, the menu, the cart, orders and the account. The rounded cards, pill buttons, quantity steppers and order tracker are drawn in code in `UiKit.cs`, with no designer files or third-party packages.

## Features

- Register, log in, view and update account details
- Menu of 16 items in 4 categories (appetizers, main courses, desserts, drinks)
- Cart with quantities, item removal and a 20-item limit
- Checkout with 12% tax and a flat delivery charge
- Order status tracking and per-customer order history
- Data saved between runs in `customers.txt` and `orders.txt`

Added in the WinForms version:

- Menu cards with category filters and a quantity picker on each item
- A cart that updates its totals as you change quantities, plus a delivery address you can edit per order
- A three-step tracker on each order (preparing, on the way, delivered)
- Inline validation messages on sign-up and account edits
- A cart badge in the sidebar and short confirmation toasts

## Tech

Course version: C++ · Structs and enums · Fixed-size arrays · File I/O (fstream, sstream) · Console UI

Frontend (added later, solo): C# · .NET 10 · Windows Forms · GDI+ custom-drawn controls

## At a glance

- 698 lines of C++ in the course version
- About 1,800 lines of C# in the WinForms frontend
- 16 menu items in 4 categories
- 3 order statuses

## How to run

### Console version (C++)

Compile and run the single source file with any C++ compiler, for example:

```bash
g++ OnlineFoodOrderingSystemCode.cpp -o food-ordering
./food-ordering
```

Keep `customers.txt` and `orders.txt` in the same folder. They hold a couple of sample customers and orders.

### Desktop version (WinForms)

Needs Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download). From the repo root:

```bash
dotnet run --project FoodOrderingWinForms
```

The app looks for the data files in the repo root, so both versions share the same customers and orders. Log in with customer ID `1` to see the sample data.

## Repo contents

- `OnlineFoodOrderingSystemCode.cpp`: the whole course program
- `FoodOrderingWinForms/`: the desktop frontend I added after the course
  - `FoodStore.cs`: the C++ logic ported to C#, plus loading and saving the data files
  - `UiKit.cs`: colours, fonts and the custom-drawn controls
  - `MainForm.cs`: the window and its pages
- `customers.txt`, `orders.txt`: sample data the program loads at startup (mock customers and past orders)
- `Test Cases/`: 18 screenshots of the WinForms frontend, one per scenario (sign-up, login, ordering, checkout, order history and account edits, including the error cases)
- `Problem solving project documentation.pdf`: the project documentation

---

Part of [Zeiad Abogebba's portfolio](https://github.com/zeiadabogebba). The full write-up is on the portfolio site.
