// daxil olma proqrami
Console.Write("Salam Adinizi daxil edin: ");
var name = Console.ReadLine();
Console.WriteLine("salam " + name );
Console.Write("Gmail Hesabnizi yazin");
var gmail = Console.ReadLine();
Console.WriteLine( gmail );

Console.Write("Salam Adinizi daxil edin: ");
var name1 = Console.ReadLine();
Console.WriteLine( name );
Console.Write("Gmail Hesabnizi yazin: ");
var gmail1 = Console.ReadLine();
Console.WriteLine( gmail1 );

if (name == name1 && gmail == gmail1)
{
    Console.WriteLine("Hesabniza xos geldiniz");
}
else { Console.WriteLine("tekrar cehd edin"); }