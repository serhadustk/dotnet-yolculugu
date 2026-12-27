Console.WriteLine("Adın ne?");
string? ad = Console.ReadLine();

Console.WriteLine("Kaç yıllık deneyimin var?");
int yil;
while (!int.TryParse(Console.ReadLine(), out yil))
{
    Console.WriteLine("Lütfen sayı gir:");
}

Console.WriteLine($"Merhaba {ad}, {yil} yıllık deneyimle .NET'e hoş geldin!");