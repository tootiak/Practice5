//Tootia
//Practice1
//Part1(simple if)
// try
// {
//     Console.WriteLine("as each month come with a number, ");
//     Console.WriteLine("i want you to enter a number");
//     Console.Write("then enter a number: ");
//     var number = Convert.ToSByte(Console.ReadLine());
//     if (number >= 1 && number <= 3)
//         Console.WriteLine("spring");
//     if (number >= 4 && number <= 6)
//         Console.WriteLine("summer");
//     if (number >= 7 && number <= 9)
//         Console.WriteLine("fall");
//     if (number >= 10 && number <= 12)
//         Console.WriteLine("winter");
//     if (number > 12)
//         Console.WriteLine("!Error!");
// }
// catch (FormatException)
// {
//     Console.WriteLine("Do i need to spell it out for you? \"NUMBER\"");
// }
// finally
// {
//     Console.Write("");
// }
//13

//Part2(nested if)
// try
// {
// Console.WriteLine("as each month come with a number, ");
// Console.WriteLine("i want you to enter a number");
// Console.Write("then enter a number: ");
// var number = Convert.ToSByte(Console.ReadLine());
//     if (number >= 1)
//     {
//         if (number >= 4)
//         {
//             if (number >= 7)
//             {
//                 if (number >= 10)
//                 {
//                     if (number <= 12)
//                     {
//                         Console.WriteLine("winter");

//                     }
//                 }
//                 if (!(number >= 10))
//                 {
//                     Console.WriteLine("fall");
//                 }
//             }
//             if (!(number >= 7))
//             {
//                 Console.WriteLine("summer");
//             }
//         }
//         if (!(number >= 4))
//         {
//             Console.WriteLine("spring");
//         }
//     }
//     if (number == 0 || number > 12)
//     {
//         Console.WriteLine("!ERROR!");
//     }
// }
// catch (FormatException)
// {
//     Console.WriteLine("that's not a number!");
// }
// finally
// {
//     Console.WriteLine("DONE!");
// }

//part3(if-else)
// try
// {
//     Console.WriteLine("as each month come with a number, ");
//     Console.WriteLine("i want you to enter a number");
//     Console.Write("then enter a number: ");
//     var number = Convert.ToSByte(Console.ReadLine());
//     if (number >= 1)
//         if (number >= 4)
//             if (number >= 7)
//                 if (number >= 10)
//                     if (number <= 12)
//                         Console.WriteLine("winter");
//                     else
//                         Console.WriteLine("!ERROR!");
//                 else
//                     Console.WriteLine("fall");
//             else
//                 Console.WriteLine("summer");
//         else
//             Console.WriteLine("spring");
//     else
//         Console.WriteLine("!ERROR!");
// }
// catch (FormatException)
// {
//     Console.WriteLine("that's not a number!");
// }
// finally
// {
//     Console.WriteLine("DONE!");
// }

//part4(else-if)
// try
// {
//     Console.WriteLine("as each month come with a number, ");
//     Console.WriteLine("i want you to enter a number");
//     Console.Write("then enter a number: ");
//     var number = Convert.ToSByte(Console.ReadLine());
//     if (number > 12)
//         Console.WriteLine("!ERROR!");
//     else if (number >= 10)
//         Console.WriteLine("Winter");
//     else if (number >= 7)
//         Console.WriteLine("Fall");
//     else if (number >= 4)
//         Console.WriteLine("Summer");
//     else if (number >= 1)
//         Console.WriteLine("Spring");
//     else
//         Console.WriteLine("!ERROR!");
// }
// catch (FormatException)
// {
//     Console.WriteLine("that's not a number!");
// }
// finally
// {
//     Console.WriteLine("DONE!");
// }

//Practice2
//part1(if)
// try
// {
//     Console.WriteLine("You'll be entering a number that represents a month!");
//     Console.WriteLine("And i'll tell you how many days that month has.");
//     Console.Write("Enter the number : ");
//     var number = Convert.ToSByte(Console.ReadLine());
//     if (number >= 1 && number <= 6)
//         Console.WriteLine("31 days");
//     if (number >= 7 && number <= 11)
//         Console.WriteLine("30 days");
//     if (number == 12)
//         Console.WriteLine("29 days");
//     if (number <= 1 || number > 12)
//         Console.WriteLine("Error");
// }
// catch (FormatException)
// {
//     Console.WriteLine("This is not a number!");
// }
// finally
// {
//     Console.WriteLine("Done");
// }

//part2(if-else)
// try
// {
//     Console.WriteLine("You'll be entering a number that represents a month!");
//     Console.WriteLine("And i'll tell you how many days that month has.");
//     Console.Write("Enter the number : ");
//     var number = Convert.ToSByte(Console.ReadLine());
//     if (number != 12)
//         if (number <= 11)
//             if (number < 7)
//                 if (number < 1)
//                     Console.WriteLine("Error");
//                 else
//                     Console.WriteLine("31 days");
//             else
//                 Console.WriteLine("30 days");
//         else
//             Console.WriteLine("Error");
//     else
//         Console.WriteLine("29 days");
// }
// catch (FormatException)
// {
//     Console.WriteLine("This is not a number!");
// }
// finally
// {
//     Console.WriteLine("Done");
// }

//part3(else-if)
try
{
    Console.WriteLine("You'll be entering a number that represents a month!");
    Console.WriteLine("And i'll tell you how many days that month has.");
    Console.Write("Enter the number : ");
    var number = Convert.ToSByte(Console.ReadLine());
    if (number < 1)
        Console.WriteLine("Error");
    else if (number <= 6)
        Console.WriteLine("31 days");
    else if (number <= 11)
        Console.WriteLine("30 days");
    else if (number == 12)
        Console.WriteLine("29 days");
    else
        Console.WriteLine("Error");
}
catch (FormatException)
{
    Console.WriteLine("This is not a number!");
}
finally
{
    Console.WriteLine("Done");
}
