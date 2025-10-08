//Console.WriteLine("Ako sa voláš?");
//string? meno = Console.ReadLine();
//Console.WriteLine("Ahoj, " + meno + "Koľko máš rokov?");

//string vstup = Console.ReadLine() ?? "0";
//int vek = int.Parse(vstup);
//Console.WriteLine("Aha máš teda " + vek + " rokov svojho uboheho života?.");

//Console.WriteLine("Ake je tvoje oblúbené jedlo ?");
//string jedlo = Console.ReadLine();
//Console.WriteLine(" mmm" + jedlo + " je chutné jedlo." );


//Console.WriteLine("Vitaj v kalkulačke!");
//string? prveCislo = Console.ReadLine();
//string? druheCislo = Console.ReadLine();
//int sucet = int.Parse(prveCislo) + int.Parse(druheCislo);
//Console.WriteLine($"Sucet: + {sucet}");

//int a = 2;
//int b = 3;

//int sum = a + b;
//int differnce = a - b;
//int product = a * b;
//double division = (double)a / b;
//int remainder = (int)a % b;

//bool equality = a == b;
//bool inequality = a != b;
//bool greater = a > b;
//bool leaser = a < b;
//bool greaterEqual = a >= b;
//bool lesserEqual = a <= b;

//bool a = true;
//bool b = false;

//bool andbool = a && b;
//bool orBool = a || b;
//bool notA = !a;

//bool a = true;
//int b = 64;
//int c = 74;

//bool andBool = a && (b > c);
//bool andBool2 = a && (b == c);
//bool andBool3 = a && (b == c) || (c < b);
//bool andBool4 = a && ((b == c) || (c < b));

//bool a = false;
//int b = 60;
//int c = 20;
//bool d = true;
//int e = 0;

//bool vysledok2 = (!(a && d) || (!(b < e) && !vysledok2));

//bool vysledok = ((c <= b) || !a) && (a == (e == b));
//Console.WriteLine

//int age = 18;
//if (age == 18);
//{
//    Console.WriteLine("Som dospelý");
//    Console.WriteLine("Dám si pivečko");
//}


//string number;  
//number = Console.ReadLine();
//int n = int.Parse(number);
//if (n >= 1 && n <= 6)
//{
//    Console.WriteLine("máš kocku");
//}
//else
//{
//    Console.WriteLine(" Fuj ! daj mi kocku");
//}

//Console.WriteLine("Ahoj vitaj v Kalkulačke");
//string? prveCislo = Console.ReadLine();
//Console.WriteLine("Operacie ( +,-,*,/ )");
//string oper = Console.ReadLine();
//string? druheCislo = Console.ReadLine();
//int sucet;
//int n1 = int.Parse.(prveCislo);
//int n2 = int.Parse.(druheCislo);
//if (oper == "+")
//{
//    sucet = n1 + n2;
//}
//else if (oper == "-")
//{
//    sucet = n1 - n2;
//}
//else if (oper == "*")
//{
//    sucet = n1 * n2;
//}
//else if (oper == "/")
//{
//    sucet = n1 / n2;
//}
//Console.WriteLine($"Sucet:");
//Console.WriteLine(sucet);

//string text = "qwerty";
//text = "iny text";
//text += "pridany text";

//int vek = 10;
//int vek1 = 20;
//vek = 30;
//vek += 5;

//if (vek > 18)
//{
//    Console.WriteLine("Máš dostatočný vek");
//}
//else if (vek <= 18)
//{
//    Console.WriteLine("Si mladý");
//}

//Console.WriteLine("Napíš 1. číslo");
//decimal cislo1 = int.Parse(Console.ReadLine());

//Console.WriteLine("Zadajte 2. číslo");
//decimal cislo2  = int.Parse(Console.ReadLine());

//Console.WriteLine("Zadajte operaciu");
//string operacia  = Console.ReadLine();

//decimal vysledok = 0;

//switch (operacia)
//{
//    case "-":
//        vysledok = cislo1 - cislo2;
//        break;

//        case "+":
//        vysledok = cislo1 + cislo2;
//        break;

//        case "*":
//        vysledok = cislo1 * cislo2;
//        break;

//        case "/": 
//        vysledok = cislo1 / cislo2;
//        break;
//}
//Console.WriteLine($"výsledok je {vysledok}");

int number = 3;

string numberDescription = number switch
{
    1 => "jeden",
    2 => "dva",
    3 => "tri",
    _ => "neznáme číslo"
};
Console.WriteLine(numberDescription); //vypíše: tri