// Console.WriteLine("Nhap ten: ");
// string Name = Console.Readine();
// Console.WriteLine($"Xin chao {Name}");
Console.Write("Nhap so tien: ");
const decimal Rate = 25500m;
decimal vnd = decimal.Parse(Console.ReadLine());
decimal usd = Math.Round(vnd / Rate , 2) ;
Console.WriteLine($"{vnd}VND = {usd}USD ");