# 🧠 .NET Memory Management & GC Analysis

This project demonstrates core **memory management concepts in .NET**, including managed vs unmanaged memory, the IDisposable pattern, and Garbage Collector (GC) behavior under heavy allocation.

---

## 📌 Objective

To simulate high object allocation and analyze:

- GC Heap Size
- Allocation Rate
- GC Collections
- CPU Usage

Using Visual Studio Diagnostic Tools.

---

## ⚙️ Tech Stack

- .NET Console Application
- C#
- Visual Studio Diagnostics Tools

---

## 🏗️ Project Structure


Console_App_1_GC/
│
├── Program.cs # Main execution logic
├── SomeClass.cs # IDisposable + unmanaged memory handling
└── README.md


---

## 🧩 Core Concepts

### Managed Memory
Handled automatically by the .NET Garbage Collector.

### Unmanaged Memory
Allocated manually using:
```csharp
Marshal.AllocHGlobal()

Freed manually using:

Marshal.FreeHGlobal()
IDisposable Pattern
public void Dispose()
{
    Dispose(true);
    GC.SuppressFinalize(this);
}

Ensures deterministic cleanup of unmanaged resources.

Finalizer (Fallback)
~SomeClass()
{
    Dispose(false);
}
🔬 Experiment Scenarios
✅ Version 1: Using IDisposable (Recommended)
using (SomeClass x = new SomeClass())
{
    x.SomeData = DateTime.Now.ToString();
}
Immediate resource cleanup
Prevents memory leaks
⚠️ Version 2: Without Dispose
SomeClass x = new SomeClass();
Relies on GC
Higher memory pressure
🚀 Version 3: Optimized Reuse
var reusable = new SomeClass();
Reduces allocations
Improves performance
📊 Diagnostics Observations
GC Heap Size fluctuates due to rapid allocations
Allocation Rate peaked around ~462 MB/sec
GC Collections observed up to ~74 cycles
Working Set stabilized around ~46 MB
📉 Key Insights
High allocation rate leads to frequent GC cycles
IDisposable ensures deterministic cleanup
GC is efficient but not a replacement for proper resource handling
Object reuse significantly improves performance
🚀 How to Run
dotnet run

<img width="1918" height="1055" alt="image" src="https://github.com/user-attachments/assets/f1c59b72-d07f-4895-8d24-ff11f956bcc3" />
<img width="1908" height="980" alt="image" src="https://github.com/user-attachments/assets/1c62ff21-0851-4433-9ac3-c76c7c2fc4c5" />

