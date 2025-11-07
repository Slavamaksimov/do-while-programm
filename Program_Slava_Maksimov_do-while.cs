using System;

class Program
{
    static void Main()
    {
        string correctName = "Slava";
        string correctPassword = "1234";

        string name;
        string password;

        do
        {
            Console.Write("Sisesta nimi: ");
            name = Console.ReadLine();

            Console.Write("Sisesta parool: ");
            password = Console.ReadLine();

            if (name != correctName && password != correctPassword)
            {
                Console.WriteLine("Vale nimi ja parool!");
            }
            else if (name != correctName)
            {
                Console.WriteLine("Nimi on vale või isik pole registreeritud.");
            }
            else if (password != correctPassword)
            {
                Console.WriteLine("Parool on vale!");
            }

        } while (name != correctName || password != correctPassword);

        Console.WriteLine("Tere tulemast, " + name + "!");

        string[] animals = new string[3];

        int i = 0;
        while (i < animals.Length)
        {
            Console.Write("Sisesta oma " + (i + 1) + ". lemmikloom: ");
            animals[i] = Console.ReadLine();
            i++;
        }

        Console.WriteLine("Sa sisestasid " + animals.Length + " looma nime.");

        Console.Write("Milline neist on su lemmikuim? ");
        string favourite = Console.ReadLine();

        Console.WriteLine(name + ", sinu lemmikloom on: " + favourite);
        Console.WriteLine("Kõik su lemmikloomad olid:");

        foreach (string a in animals)
        {
            Console.WriteLine("- " + a);
        }
    }
}

