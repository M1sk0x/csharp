Console.WriteLine("Ako sa voláš?");
string? meno = Console.ReadLine();
Console.WriteLine("Ahoj, " + meno + "Koľko máš rokov?");

string vstup = Console.ReadLine() ?? "0";
int vek = int.Parse(vstup);
Console.WriteLine("Aha máš teda " + vek + " rokov svojho uboheho života?.");

Console.WriteLine("Ake je tvoje oblúbené jedlo ?");
string jedlo = Console.ReadLine();
Console.WriteLine("$ mmm" + jedlo + " jedlo chutné jedlo." );
