Console.WriteLine("Adınızı Giriniz: ");
string name = Console.ReadLine();

Console.WriteLine("Yaşınızı Giriniz: ");
int age = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Boyunuzu Giriniz: ");
double height = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Mesleğinizi Giriniz: ");
string job = Console.ReadLine();

Console.WriteLine();
Console.WriteLine("--- Kullanıcı Bilgileri ---");
Console.WriteLine($"Ad: {name}");
Console.WriteLine($"Yaş: {age}");
Console.WriteLine($"Boy: {height} metre");
Console.WriteLine($"Meslek: {job}");

Console.WriteLine();
Console.WriteLine("---------------------------");