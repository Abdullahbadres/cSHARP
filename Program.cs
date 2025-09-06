// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

// class Program
// {
//     static void Main(string[] args)
//     {
//         Console.WriteLine("Hello from Main method!");
//     }
// }

class Program2
{
    static void Main(string[] args)
    {
        #region basic
        //basic if
        // var age = 25;
        // if (age < 18)
        // {
        //     Console.WriteLine("You are a minor.");
        // }
        // else
        // {
        //     Console.WriteLine("You are an adult.");
        // }

        // //if else
        // if (age < 13)
        // {
        //     Console.WriteLine("You are a child.");
        // }
        // else if (age < 30)
        // {
        //     Console.WriteLine("You are a teenager.");
        // }
        // else
        // {
        //     Console.WriteLine("You are an mature.");
        // }

        // //nested if
        // var score = 80;
        // var grade = 'F';
        // if (score >= 0 && score <= 100)
        // {
        //     if (score >= 90)
        //     {
        //         grade = 'A';
        //     }
        //     else if (score >= 80)
        //     {
        //         grade = 'B';
        //     }
        //     else if (score >= 70)
        //     {
        //         grade = 'C';
        //     }
        //     else if (score >= 60)
        //     {
        //         grade = 'D';
        //     }
        //     else
        //     {
        //         grade = 'F';
        //     }
        //     Console.WriteLine($"Your grade is {grade}.");
        // }
        // else
        // {
        //     Console.WriteLine("Invalid score.");
        // }

        // //switch case vanilla / basic
        // var day = 1;
        // switch (day)
        // {
        //     case 1:
        //         Console.WriteLine("Monday");
        //         break;
        //     case 2:
        //         Console.WriteLine("Tuesday");
        //         break;
        //     case 3:
        //         Console.WriteLine("Wednesday");
        //         break;
        //     case 4:
        //         Console.WriteLine("Thursday");
        //         break;
        //     case 5:
        //         Console.WriteLine("Friday");
        //         break;
        //     case 6:
        //         Console.WriteLine("Saturday");
        //         break;
        //     case 7:
        //         Console.WriteLine("Sunday");
        //         break;
        //     default:
        //         Console.WriteLine("Invalid day.");
        //         break;
        // }


        // //multiple switchcase labels
        // var month = 4;
        // switch (month)
        // {
        //     case 1:
        //     case 2:
        //     case 3:
        //         Console.WriteLine("Winter");
        //         break;
        //     case 4:
        //     case 5:
        //     case 6:
        //         Console.WriteLine("Spring");
        //         break;
        //     case 7:
        //     case 8:
        //     case 9:
        //         Console.WriteLine("Summer");
        //         break;
        //     case 10:
        //     case 11:
        //     case 12:
        //         Console.WriteLine("Fall");
        //         break;
        //     default:
        //         Console.WriteLine("Invalid month.");
        //         break;
        // }

        // //basic loop ada 3 komponen index, kondisi, increment/decrement atau counter/penghitung
        // for (int i = 1; i <= 5; i++)
        // {
        //     Console.WriteLine($"Iteration : {i}");
        // }

        // //multiple variables in loop
        // for (int i = 1, j = 5; i <= 5 && j >= 1; i++, j--)
        // {
        //     Console.WriteLine($"i: {i}, j: {j}");
        // }


        // //while loop pengecekan kondisi di awal
        // int count = 1;
        // while (count <= 5)
        // {
        //     Console.WriteLine($"Count: {count}");
        //     count++;
        // }

        // //while input validation
        // string? input;
        // while (true)
        // {
        //     Console.Write("Enter a number between 1 and 10: ");
        //     input = Console.ReadLine();
        //     if (int.TryParse(input, out int number) && number >= 1 && number <= 10)
        //     {
        //         Console.WriteLine($"You entered: {number}");
        //         break;
        //     }
        //     else
        //     {
        //         Console.WriteLine("Invalid input. Please try again.");
        //     }
        // }

        // //quit condition
        // string? input2;
        // while (true)
        // {
        //     Console.Write("Type 'exit' to quit: ");
        //     input2 = Console.ReadLine();
        //     if (input2?.ToLower() == "exit")
        //     {
        //         Console.WriteLine("Exiting the loop.");
        //         break;
        //     }
        //     else
        //     {
        //         Console.WriteLine("You typed: " + input2);
        //     }
        // }

        // //do while loop pengecekan kondisi di akhir
        // int attempts = 0;
        // do
        // {
        //     Console.WriteLine("enter your pin:");
        //     string password = Console.ReadLine();
        //     attempts++;
        //     if (password == "12345")
        //     {
        //         Console.WriteLine("Access granted.");
        //         break;
        //     }
        //     else
        //     {
        //         Console.WriteLine("Incorrect password. Try again.");
        //     }
        // } while (attempts < 3);


        // int choice;
        // do
        // {
        //     Console.WriteLine("Menu");
        //     Console.WriteLine("1. Option 1");
        //     Console.WriteLine("2. Option 2");
        //     Console.WriteLine("0. Exit");
        //     int.TryParse(Console.ReadLine(), out choice);
        //     switch (choice)
        //     {
        //         case 1:
        //             Console.WriteLine("You selected Option 1.");
        //             break;
        //         case 2:
        //             Console.WriteLine("You selected Option 2.");
        //             break;
        //         case 0:
        //             Console.WriteLine("Exiting the menu.");
        //             break;
        //         default:
        //             Console.WriteLine("Invalid choice. Please try again.");
        //             break;
        //     }
        // } while (choice != 0);

        // //foreach loop untuk tipe data array , string, collection / map
        // //array iteration
        // int[] numbers = { 1, 2, 3, 4, 5 };
        // foreach (var num in numbers)
        // {
        //     Console.WriteLine($"Number: {num}");
        // }

        // //string iteration
        // string name = "John Doe";
        // foreach (var letter in name)
        // {
        //     Console.WriteLine($"Letter: {letter}");
        // }

        // //collection iteration
        // var fruits = new List<string> { "Apple", "Banana", "Cherry" };
        // foreach (var fruit in fruits)
        // {
        //     Console.WriteLine($"Fruit: {fruit}");
        // }
        // #endregion

        // // #region calculator

        // // //calculator sederhana
        // // Console.WriteLine("Simple Calculator");
        // // Console.Write("Enter first number: ");
        // // double num1 = Convert.ToDouble(Console.ReadLine());
        // // Console.Write("Enter second number: ");
        // // double num2 = Convert.ToDouble(Console.ReadLine());
        // // Console.Write("Enter an operator (+, -, *, /): ");
        // // string op = Console.ReadLine();
        // // double result;
        // // switch (op)
        // // {
        // //     case "+":
        // //         result = num1 + num2;
        // //         break;
        // //     case "-":
        // //         result = num1 - num2;
        // //         break;
        // //     case "*":
        // //         result = num1 * num2;
        // //         break;    
        // //     case "/":
        // //         if (num2 != 0)
        // //             result = num1 / num2;
        // //         else
        // //         {
        // //             Console.WriteLine("Error: Division by zero.");
        // //             return;
        // //         }
        // //         else
        // //         break;

        // //     #endregion

        //string iteration and count character 
        string text = "Hello World";
        int wordCount = 0;
        foreach (var ch in text)
        {
            if (!char.IsWhiteSpace(ch))
            {
                wordCount++;
            }
        }
        Console.WriteLine($"Number of words: {wordCount}");

        //pin , login validation , deposit and withdrawal simulation
        string correctPin = "1234";
        int attempts = 0;
        const int maxAttempts = 3;
        double balance = 1000.0;
        while (attempts < maxAttempts)
        {
            Console.WriteLine("Enter your pin:");
            string enteredPin = Console.ReadLine();
            if (enteredPin == correctPin)
            {
                Console.WriteLine("Login successful!");
                break;
            }
            else
            {
                Console.WriteLine("Incorrect pin. Try again.");
                attempts++;
            }
        }
        if (attempts == maxAttempts)
        {
            Console.WriteLine("Too many incorrect attempts. Access denied.");
            return;
        }
        while (true)
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Enter deposit amount: ");
                    if (double.TryParse(Console.ReadLine(), out double depositAmount) && depositAmount > 0)
                    {
                        balance += depositAmount;
                        Console.WriteLine($"Deposited: {depositAmount}. New balance: {balance}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount.");
                    }
                    break;
                case "2":
                    Console.Write("Enter withdrawal amount: ");
                    if (double.TryParse(Console.ReadLine(), out double withdrawAmount) && withdrawAmount > 0)
                    {
                        if (withdrawAmount <= balance)
                        {
                            balance -= withdrawAmount;
                            Console.WriteLine($"Withdrew: {withdrawAmount}. New balance: {balance}");
                        }
                        else
                        {
                            Console.WriteLine("Insufficient funds.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount.");
                    }
                    break;
                case "3":
                    Console.WriteLine($"Current balance: {balance}");
                    break;
                case "0":
                    Console.WriteLine("Exiting...");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
        #endregion
    }
}