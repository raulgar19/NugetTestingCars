using NugetCarsRGM;

Console.WriteLine("Mis coches de Nuget");
Console.WriteLine("-------------------");

Garage g = new Garage();
List<Coche> coches = g.GetCoches();

foreach (Coche c in coches)
{
    Console.WriteLine(c.Marca + " " + c.Modelo);
}

Console.WriteLine("-------------------");
Console.WriteLine("Fin del programa");