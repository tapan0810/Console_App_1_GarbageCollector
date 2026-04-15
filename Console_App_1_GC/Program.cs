using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

class Program
{
    static List<SomeClass> myList = new List<SomeClass>();

    static void Main(string[] args)
    {
        Console.WriteLine("Press Enter to start");
        Console.ReadLine();

        // ✅ Version 1: Proper unmanaged resource handling using IDisposable
        for (int i = 0; i < 1000000; i++) // reduced for safety
        {
            using (SomeClass x = new SomeClass())
            {
                x.SomeData = DateTime.Now.ToString();
            }
        }

        Console.WriteLine("Completed Version 1");

        // ✅ Version 2: If no unmanaged resource, simple allocation (GC handles it)
        for (int i = 0; i < 1000000; i++)
        {
            SomeClass x = new SomeClass();
            x.SomeData = DateTime.Now.ToString();
        }

        Console.WriteLine("Completed Version 2");

        // ✅ Version 3: Optimized (reuse object to reduce allocations)
        SomeClass reusable = new SomeClass();
        for (int i = 0; i < 1000000; i++)
        {
            reusable.SomeData = DateTime.Now.ToString();
        }
        reusable.Dispose(); // manually cleanup

        Console.WriteLine("Completed Version 3");

        Console.WriteLine("Done. Press Enter to exit.");
        Console.ReadLine();
    }
}

class SomeClass : IDisposable
{
    private IntPtr unmanagedResource;
    private bool disposed = false;

    public string SomeData { get; set; }

    public SomeClass()
    {
        // Simulating unmanaged memory allocation
        unmanagedResource = Marshal.AllocHGlobal(100);
    }

    // Public Dispose method
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    // Core dispose logic
    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
            {
                // Cleanup managed resources here (if any)
            }

            // Cleanup unmanaged resources
            if (unmanagedResource != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(unmanagedResource);
                unmanagedResource = IntPtr.Zero;
            }

            disposed = true;
        }
    }

    // Finalizer (fallback safety)
    ~SomeClass()
    {
        Dispose(false);
    }
}