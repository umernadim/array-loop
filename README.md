# 🧮 C# Arrays & Loops Practice

This repository contains my **C# practice exercises** focused on mastering **arrays** and **loops (foreach)**.
These small programs helped me understand how to store, access, and process collections of data efficiently using arrays.

## 🧩 Topics Practiced

### 🔹 1. One-Dimensional Arrays

Created and iterated through integer, string, and character arrays using `foreach` loops.
Example:

```csharp
string[] names = { "Umer", "Danish", "Sameer", "Zain" };
foreach (var name in names)
{
    Console.WriteLine(name);
}
```

### 🔹 2. Array Methods and Properties

Practiced common array operations such as:

* `.Length` → Find total elements
* `.Contains()` → Check if an element exists
* `Array.IndexOf()` → Find index of an element
* `Array.Clear()` → Clear all elements
* `.Reverse()` → Reverse array elements
* `.Distinct()` → Remove duplicates

### 🔹 3. Multidimensional Arrays

Learned how to store data in multiple dimensions (like a table).
Example:

```csharp
int[,] numbers = {
    {1, 2, 3, 4},
    {5, 6, 7, 8},
    {9, 10, 11, 12}
};

foreach (var num in numbers)
{
    Console.WriteLine(num);
}
```

### 🔹 4. Jagged Arrays

Practiced arrays of arrays with different lengths.
Example:

```csharp
char[][] fullName = new char[3][];
fullName[0] = new char[] { 'M', 'u', 'h', 'a', 'm', 'm', 'a', 'd', ' ' };
fullName[1] = new char[] { 'U', 'm', 'e', 'r', ' ' };
fullName[2] = new char[] { 'N', 'a', 'd', 'e', 'e', 'm' };
```

## 🧠 Logic Building Exercises

### ✅ Sum of Array Elements

Calculate total sum of elements in an integer array.

### ✅ Find the Maximum Number

Find the largest element using if-conditions.

### ✅ Count Even Numbers

Count total even numbers in the array.

### ✅ Average of Numbers

Compute the average of all elements.

## 🛠️ Concepts Practiced

* One-dimensional arrays
* Multidimensional arrays
* Jagged arrays
* `foreach` loops
* Conditional logic with arrays
* Array manipulation methods

## 💻 Technologies Used

* **Language:** C#
* **Platform:** .NET Console Application

## 🎯 Learning Objective

The main goal was to understand **array structures** and **iteration logic** in C#.
These exercises strengthen skills in data processing and logic building — essential for problem-solving and algorithm design.
