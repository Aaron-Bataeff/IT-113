/*
design pattern: builder
type: creational

description:
builder separates the construction of a complex object from its representation
so the same construction process can create different variants. it solves the
telescoping constructor problem and keeps object creation readable and safe.

why i found it interesting:
it reminds me of designing games something i’ve just started learning as a hobby.
the idea of assembling different parts step by step to create a complete object
feels similar to how you build game levels or characters from individual components.

future use:
i could use builder for assembling configurable objects like PCs, HTTP requests,
game characters/loadouts.

UML link:
https://refactoring.guru/design-patterns/builder
*/

using System;
using System.Collections.Generic;

// product
public sealed class Computer
{
    private readonly List<string> _parts = new();
    public void AddPart(string part) => _parts.Add(part);
    public override string ToString() => string.Join(", ", _parts);
}

// builder interface
public interface IComputerBuilder
{
    void Reset();
    void AddCPU();
    void AddGPU();
    void AddRAM();
    void AddStorage();
    void AddPSU();
    void AddCase();
    Computer GetResult();
}

// builders
public sealed class GamingPCBuilder : IComputerBuilder
{
    private Computer _pc = new();
    public void Reset() => _pc = new Computer();
    public void AddCPU() => _pc.AddPart("CPU: Ryzen 9");
    public void AddGPU() => _pc.AddPart("GPU: RTX 4090");
    public void AddRAM() => _pc.AddPart("RAM: 32GB DDR5");
    public void AddStorage() => _pc.AddPart("Storage: 2TB NVMe");
    public void AddPSU() => _pc.AddPart("PSU: 1000W Gold");
    public void AddCase() => _pc.AddPart("Case: Airflow ATX");
    public Computer GetResult() => _pc;
}

public sealed class OfficePCBuilder : IComputerBuilder
{
    private Computer _pc = new();
    public void Reset() => _pc = new Computer();
    public void AddCPU() => _pc.AddPart("CPU: Core i5");
    public void AddGPU() => _pc.AddPart("iGPU: UHD Graphics");
    public void AddRAM() => _pc.AddPart("RAM: 16GB DDR4");
    public void AddStorage() => _pc.AddPart("Storage: 512GB SSD");
    public void AddPSU() => _pc.AddPart("PSU: 450W Bronze");
    public void AddCase() => _pc.AddPart("Case: mATX Quiet");
    public Computer GetResult() => _pc;
}

// director (to help show the pattern)
public sealed class ComputerShopDirector
{
    public void BuildStandard(IComputerBuilder builder)
    {
        builder.Reset();
        builder.AddCPU();
        builder.AddGPU();
        builder.AddRAM();
        builder.AddStorage();
        builder.AddPSU();
        builder.AddCase();
    }
}

public class Program
{
    public static void Main()
    {
        var director = new ComputerShopDirector();

        // build a gaming rig using the same construction steps
        IComputerBuilder gaming = new GamingPCBuilder();
        director.BuildStandard(gaming);
        Computer gamingPC = gaming.GetResult();
        Console.WriteLine("Gaming PC:   " + gamingPC);

        // swap the builder to produce a different variant
        IComputerBuilder office = new OfficePCBuilder();
        director.BuildStandard(office);
        Computer officePC = office.GetResult();
        Console.WriteLine("Office PC:   " + officePC);

        // customize steps if needed/wanted
        office.Reset();
        office.AddCPU();
        office.AddRAM();
        office.AddStorage();
        Computer tinyOffice = office.GetResult();
        Console.WriteLine("Mini Office: " + tinyOffice);
    }
}