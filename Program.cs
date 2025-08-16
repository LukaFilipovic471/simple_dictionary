using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        // Test 1: Dodavanje malog broja elemenata
        var dict = new MySimpleDictionary<int, string>();
        dict.dodaj(1, "Jedan");
        dict.dodaj(2, "Dva");
        dict.dodaj(3, "Tri");

        Console.WriteLine("Test 1 - Dodavanje i ispis:");
        dict.ispisi();

        // Test 2: Pristup elementima
        Console.WriteLine("\nTest 2 - Pristup postojećem ključu:");
        Console.WriteLine(dict.dohvati(2));

        Console.WriteLine("Test 2 - Pristup nepostojećem ključu:");
        try
        {
            Console.WriteLine(dict.dohvati(99));
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine(e.Message);
        }

        // Test 3: Provera postojanja
        Console.WriteLine("\nTest 3 - Provera postojanja ključa 3: " + dict.postojiKljuc(3));
        Console.WriteLine("Test 3 - Provera postojanja vrednosti 'Dva': " + dict.postojiVrednost("Dva"));

        // Test 4: Brisanje jednog elementa
        Console.WriteLine("\nTest 4 - Brisanje elementa sa ključem 2:");
        dict.obrisiElement(2);
        dict.ispisi();

        // Test 5: Brisanje celog rečnika
        Console.WriteLine("\nTest 5 - Brisanje svih elemenata:");
        dict.obrisi();
        dict.ispisi();

        // Test 6: Iteracija
        Console.WriteLine("\nTest 6 - Iteracija kroz elemente:");
        dict.dodaj(10, "Deset");
        dict.dodaj(20, "Dvadeset");
        dict.dodaj(30, "Trideset");
        foreach (var kv in dict)
        {
            Console.WriteLine($"{kv.Key} -> {kv.Value}");
        }
    }
}
