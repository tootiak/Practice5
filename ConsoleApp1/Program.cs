//Tootia
//Practice1
try
{
    Console.WriteLine("as each month come with a number, ");
    Console.WriteLine("i want you to enter a number");
    Console.Write("then enter a number: ");
    var number = Convert.ToSByte(Console.ReadLine());
    if (number >= 1 && number <= 3)
        Console.WriteLine("spring");
    if (number >= 4 && number <= 6)
        Console.WriteLine("summer");
    if (number >= 7 && number <= 9)
        Console.WriteLine("fall");
    if (number >= 10 && number <= 12)
        Console.WriteLine("winter");
    if (number > 12)
        Console.WriteLine("!Error!");
}
catch (FormatException)
{
    Console.WriteLine("Do i need to spell it out for you? \"NUMBER\"");
}
finally
{
    Console.Write("");
}
