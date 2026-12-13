
using System;
using SajamKnjiga.Models;

namespace SajamKnjiga.Konzola.ConsoleView;

public class AdresaConsoleView
{
    public Adresa UnesiAdresu()
    {
        Console.Write("Ulica: ");
        string ulica = Console.ReadLine() ?? "";

        Console.Write("Broj: ");
        string broj = Console.ReadLine() ?? "";

        Console.Write("Grad: ");
        string grad = Console.ReadLine() ?? "";

        Console.Write("Drzava: ");
        string drzava = Console.ReadLine() ?? "";

        return new Adresa
        {
            Ulica = ulica,
            Broj = broj,
            Grad = grad,
            Drzava = drzava
        };
    }

    public void PrikaziAdresu(Adresa adresa)
    {
        Console.WriteLine(
            $"{adresa.Ulica} {adresa.Broj}, " +
            $"{adresa.Grad}, {adresa.Drzava}");
    }
}
