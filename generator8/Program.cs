Console.WriteLine("Podaj liczbe zadan: ");
string liczbaZadan=Console.ReadLine();


int liczbaZadan1=int.Parse(liczbaZadan);
Console.WriteLine(liczbaZadan1);


if(liczbaZadan1<1 || liczbaZadan1>20)
{
    Console.WriteLine("Bledna wartosc");
}
else
{
    for (int i = 1; i < liczbaZadan1+1; i++)
    {
        if (i % 2 == 0)
        {
            Console.WriteLine($"Zadanie {i} Priorytet wysoki");
        }
        else
        {
            Console.WriteLine($"Zadanie {i} Priorytet normalny");
        }
    }
}
   
