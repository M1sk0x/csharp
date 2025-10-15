//string name = "Volám sa Michal";
//Console.WriteLine(name);
//string vek = "mám 15 rokov";
//Console.WriteLine(vek);

//int i = 0; 
//while (i < 1000)
//{
//    Console.WriteLine(i+1);
//    i++;
//}

//for (int i = 1; i <= 1000; i++);
//{
//    int modulo = i % 2;
//    if (modulo == 0)
//    {
//        Console.WriteLine(i);
//    }
//}

//int[] numbers = new int[5];

//numbers[0] = 10;
//numbers[1] = 15;
//numbers[2] = 20;
//numbers[3] = 40;
//numbers[4] = 60;

//int index = 0;
//while (index < 5)
//{
//    Console.WriteLine(numbers[index++]);
//    index++;
//}
//for (int i = 0; i < 5; i++)
//{
//    Console.WriteLine(numbers[i]);
//}
//foreach (int number in numbers)
//{
//    Console.WriteLine(number);
//}

//int[] numbers = new int[] { 10, 300, 20, 40, 50 };
//string[] names = new string[] { "Janko", "Fero", "Miro", "Laco", "Palo" };

//string[,] matrix = new string[30, 5];
//matrix[0, 2] = "Janko";
//matrix[1, 2] = "Fero";
//matrix[25, 4] = "Miro";

//for (int i = 0; i < 30; i++)
//{
//    for (int j = 0; j < 5; j++)
//    {
//        Console.WriteLine(matrix[i, j] + ", ");
//    }
//    Console.WriteLine();
//}

//Console.WriteLine("*");
//Console.WriteLine("**");
//Console.WriteLine("***");
//Console.WriteLine("****");
//Console.WriteLine("*****");
//Console.WriteLine("****");
//Console.WriteLine("***");
//Console.WriteLine("**");
//Console.WriteLine("*");

//string i = ("*");
//while (i.Length < 5)
//{
//    Console.WriteLine(i);
//    i = (i + "*");
//}

//List<int> numbers = new List<int>();
//numbers.Add(42);

//foreach (var number in numbers)
//{
//    Console.WriteLine(number);
//}



    Console.WriteLine("Zadaj čislo");
string? prveCislo = Console.ReadLine();
Console.WriteLine("Zadaj Operator (+, -, , /, %)");
string oper = Console.ReadLine();
Console.WriteLine("Zadaj čislo");
string? druheCislo = Console.ReadLine();
double n1 = double.Parse(prveCislo);
double n2 = double.Parse(druheCislo);
double sucet = 0;
if (oper == "+")
{
    sucet = n1 + n2;
}
else if (oper == "-")
{
    sucet = n1 - n2;
}
else if (oper == "")
{
    sucet = n1 * n2;
}
else if (oper == "/")
{
    sucet = n1 / n2;
}
else if (oper == "%")
{
    sucet = n1 % n2;
}
else
{
    Console.WriteLine("Neplatna operacia!");
    return;
}
