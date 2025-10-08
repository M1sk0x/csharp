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

int[] numbers = new int[5];

numbers[0] = 10;
numbers[1] = 15;
numbers[2] = 20;
numbers[3] = 40;
numbers[4] = 60;

int index = 0;
while (index < 5)
{
    Console.WriteLine(numbers[index++]);
    index++;
}
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(numbers[i]);
}
foreach (int number in numbers)
{
    Console.WriteLine(number);
}

