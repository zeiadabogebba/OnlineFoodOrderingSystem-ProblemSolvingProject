# Online Food Ordering System

A full ordering flow in plain C++, saved to text files between runs.

## Overview

A console food-ordering system for the Computer Programming and Problem Solving course at MIU (2024/2025), built by a team of five: Zeiad Ahmed, Farah Ahmed Abdelsamea, Farah Ahmed ElSayed, Mohab Ibrahim El Sayed and Youssef Mohammed Refaat.

Customers register or log in, browse a 16-item menu in four categories, build a cart, check out, track the order and look back at their order history. It was written before the course reached object-oriented programming, so the whole domain is modelled with structs and fixed-size arrays, and each flow is a set of small functions working on that shared data.

## Technical deep dive

**Structs instead of classes.** An `order` struct is one line item. A `FinalOrder` groups line items with a total and an `OrderStatus` enum (preparing, on the way, delivered). A `customer` struct holds the account details plus a fixed-size array of that customer's past orders.

**Text files as the database.** `customers.txt` and `orders.txt` are comma-separated files written by hand. Each line of `orders.txt` repeats a group of item fields for however many items that order had. At startup both files are read back with `istringstream` and a mix of `>>` and `getline(..., ',')`.

**Business rules as constants.** Checkout multiplies the subtotal by `TAX_RATE` (1.12, so 12% tax) and adds a flat `DELIVERY_CHARGE` of 50 EGP. A cart holds at most `MAX_ITEMS_PER_ORDER` (20) items, and the system holds up to 50 customers. Checking out marks the customer's previous order as delivered before the new one is created.

**Input checks on sign-up.** Each field has its own rule: names allow letters and spaces only, an email needs an `@` plus at least one letter and one digit, and a phone number must be digits only. The customer is only added once every field passes.

## Features

- Register, log in, view and update account details
- Menu of 16 items in 4 categories (appetizers, main courses, desserts, drinks)
- Cart with quantities, item removal and a 20-item limit
- Checkout with 12% tax and a flat delivery charge
- Order status tracking and per-customer order history
- Data saved between runs in `customers.txt` and `orders.txt`

## Tech

C++ · Structs and enums · Fixed-size arrays · File I/O (fstream, sstream) · Console UI

## At a glance

- 698 lines of C++
- 16 menu items in 4 categories
- 3 order statuses

## How to run

Compile and run the single source file with any C++ compiler, for example:

```bash
g++ OnlineFoodOrderingSystemCode.cpp -o food-ordering
./food-ordering
```

Keep `customers.txt` and `orders.txt` in the same folder. They hold a couple of sample customers and orders.

## Repo contents

- `OnlineFoodOrderingSystemCode.cpp`: the whole program
- `customers.txt`, `orders.txt`: sample data the program loads at startup
- `Problem solving project documentation.pdf`: the project documentation

---

Part of [Zeiad Abogebba's portfolio](https://github.com/zeiadabogebba). The full write-up is on the portfolio site.
