//Tootia
//Practice1
//Part1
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

//Part2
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

//part3
Console.WriteLine("as each month come with a number, ");
Console.WriteLine("i want you to enter a number");
Console.Write("then enter a number: ");
var number = Convert.ToSByte(Console.ReadLine());
try
{
    if (number >= 1)

        if (number >= 4)
            if (number >= 7)
                if (number >= 10)
                    if (number <= 12)
                        Console.WriteLine("winter");
                    else
                        Console.WriteLine("!ERROR!");
                else
                    Console.WriteLine("fall");
            else
                Console.WriteLine("summer");
        else
            Console.WriteLine("spring");
    else
        Console.WriteLine("!ERROR!");
}
catch (FormatException)
{
    Console.WriteLine("that's not a number!");
}
finally
{
    Console.WriteLine("DONE!");
}
