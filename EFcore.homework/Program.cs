using EFcore.homework;

Efcoreservice cus = new Efcoreservice();

Console.WriteLine("data is reading");
cus.Read();

Console.WriteLine("data is creating");
cus.create();

Console.WriteLine("data is updating");
cus.update();

Console.WriteLine("data is deleting");
cus.delete();