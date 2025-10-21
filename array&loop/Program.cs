// See https://aka.ms/new-console-template for more information


//int[] numbers = new int[2] { 2, 3 };
//foreach (var number in numbers)
//{
//    Console.WriteLine(number);
//}


//string[] names = new string[4]
//{
//    "Umer", "Danish", "sameer", "zain" 
//};
//foreach (var name in names)
//{
//    Console.WriteLine(name);
//}

//char[] vowels = new char[5] { 'a', 'e', 'i', 'o', 'u'};
//foreach(var vowel in vowels)
//{
//    Console.WriteLine(vowel);
//}

//Console.WriteLine(vowels.Length);
//Console.WriteLine(vowels.Contains('r'));
//Console.WriteLine(vowels.Contains('i'));
//Console.WriteLine(Array.IndexOf(vowels,'a'));
//Array.Clear(vowels);
//Console.WriteLine(string.Join(", ", vowels));
//Console.WriteLine(string.Join(", ", vowels.Reverse()));
//Console.WriteLine(string.Join(", ", vowels.Distinct()));


// Multidimensional array 
//int[,] arys = new int[3, 4]
//{
//    {1,2,3,4 },
//    {5,6,7,8 },
//    {9,10,11,12 }
//};

//foreach (var num in arys)
//{
//        Console.WriteLine(num);
//}   

//char[,] name = new char[4, 5]
//{
//    {'M', 'u', 'h', 'a', 'm'},
//    {'m', 'a', 'd', ' ' , 'U'},
//    {'m', 'e','r',' ', 'N'},
//    {'a', 'd', 'e', 'e', 'm'}
//};

//foreach (var chaar in name)
//{
//    Console.Write(chaar);
//}


// Jagged Array 
//char[][] fullName = new char[3][];
//fullName[0] = new char[9] { 'M', 'u', 'h', 'a', 'm', 'm', 'a', 'd', ' '};
//fullName[1] = new char[5] { 'U', 'm', 'e', 'r', ' '};
//fullName[2] = new char[6] { 'N', 'a', 'd', 'e', 'e', 'm' };

//foreach(var ary in fullName)
//{
//    foreach(var ch in ary)
//    {
//        Console.Write(ch);
//    }
//}

// 1. Sum of Array Elements 

//int[] numbers = new int[] { 2, 3, 4, 5, 6 };
//int sum = 0;
//foreach (var item in numbers)
//{
//    sum += item;
//}
//Console.WriteLine("Sum of Array Elements: " + sum);


// 2. Find the Maximum Number 
//int[] numbers = new int[] { 2, 3, 4, 5, 6 };
//int max = numbers[0];
//foreach(var num in numbers)
//{
//    if (num > max)
//    {
//        max = num;
//    }
//}
//Console.WriteLine("The largest number is: " + max);



//Count Even Numbers 
//int[] numbers = new int[] { 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//int countEven = 0;
//foreach(var num in numbers)
//{
//    if(num % 2 == 0)
//    {
//        countEven++;
//    }
//}

//Console.WriteLine($"There are {countEven} even numbers in an array");


//Average of Numbers 
//int[] numbers = new int[] { 2, 3, 4, 5, 6 };
//int avgNum = 0;
//foreach (var num in numbers)
//{
//    avgNum += num ;
//}

//Console.WriteLine("Average of Numbers: " + (avgNum / numbers.Length));











