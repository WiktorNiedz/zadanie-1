using System;

class Student
{
    // Atrybuty
    public string imie;
    public string nazwisko;
    private double[] oceny = new double[10];
    private int liczbaOcen = 0;

    // Dodawanie oceny
    public void dodajOcene(double ocena)
    {
        if (liczbaOcen < oceny.Length)
        {
            oceny[liczbaOcen] = ocena;
            liczbaOcen++;
        }
        else
        {
            Console.WriteLine("Brak miejsca na oceny!");
        }
    }

    // Liczenie średniej
    public double obliczSrednia()
    {
        if (liczbaOcen == 0)
            return 0;

        double suma = 0;

        for (int i = 0; i < liczbaOcen; i++)
        {
            suma += oceny[i];
        }

        return suma / liczbaOcen;
    }

    // Wyświetlanie ocen
    public void wyswietlOceny()
    {
        Console.WriteLine("Oceny studenta:");

        for (int i = 0; i < liczbaOcen; i++)
        {
            Console.Write(oceny[i] + " ");
        }

        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Student s = new Student();

        s.imie = "Jan";
        s.nazwisko = "Kowalski";

        s.dodajOcene(4.5);
        s.dodajOcene(3.0);
        s.dodajOcene(5.0);

        Console.WriteLine("Student: " + s.imie + " " + s.nazwisko);

        s.wyswietlOceny();

        Console.WriteLine("Średnia: " + s.obliczSrednia());
    }
}
