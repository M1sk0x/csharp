int mojeCislo = 20;
string mojeSlovo = "Ahoj Svet!";
bool mojaBoolHodnota = true;
DateTime dnesnyDatum = DateTime.Now;
float myFloat = 5.75f;
int sucet = mojeCislo + 5;
var myvar = "Toto je var string";


Console.WriteLine(mojeCislo.ToString("000000"));
Console.WriteLine(mojeSlovo);
Console.WriteLine($"Súčet je: {sucet}");
Console.WriteLine($"Dnes je: {dnesnyDatum.ToString("yyyy-mm-dd")}");
Console.WriteLine($"Bool hodnota je: {mojaBoolHodnota}");
Console.WriteLine($"Float hodnota je: {myFloat}");
Console.WriteLine(myvar);
