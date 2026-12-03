string productNavn = "Lenovo ThinkPad";

decimal prisEkslMoms = 12000d;
decimal momsSats = 0.25d;

Console.WriteLine(0.25 + 0.75);

decimal momsBeloeb = prisEkslMoms * momsSats;
decimal prisInklMoms = prisEkslMoms + momsBeloeb;

Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");
Console.WriteLine("                 Pris Beregninger");
Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");


Console.WriteLine($"Produkt: {productNavn}");
Console.WriteLine($"Pris exl. moms: {prisEkslMoms:N2} kr.");
Console.WriteLine($"Moms Beloeb: {momsBeloeb:N2} kr.");
Console.WriteLine($"Pris inkl. moms: {prisInklMoms:N2}");


Console.WriteLine("&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&");//Hi


