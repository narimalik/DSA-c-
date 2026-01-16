using System.Data.SqlTypes;
using System.Text;
using Tests;
using System.Collections.Generic;

Console.WriteLine("");
Console.WriteLine("Please enter 1 For Elemental Words example...");
Console.WriteLine("Please enter 2 For Roman Numbers example...");
Console.WriteLine("Please enter 3 For Reverse Roman Numbers example...");
string inputOption = Console.ReadLine();

switch (inputOption)
{
    
    case "1": 
            ElementalWords el = new ElementalWords(new Storage());
            el.InitiateProcess();
            break;
    case "2":
            RomanNumerals romanNumber = new RomanNumerals(new Storage());
            romanNumber.InitiateProcess();
            break;
    case "3":
            break;
}


Console.WriteLine("Press Key to continur...");
Console.ReadKey();