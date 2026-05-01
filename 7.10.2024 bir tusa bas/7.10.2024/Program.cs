Console.WriteLine("Bir tuşa basınız");
System.ConsoleKeyInfo TUS = Console.ReadKey(true);

if(TUS.Key == ConsoleKey.Escape)
{
    Console.WriteLine(TUS.Key.ToString() + "tuşuna basınız");
    Console.WriteLine("admin adm");
}



