//Console.WriteLine("Adınızı Giriniz: ");
//string name = Console.ReadLine();

//Console.WriteLine("Yaşınızı Giriniz: ");
//int age = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Boyunuzu Giriniz: ");
//double height = Convert.ToDouble(Console.ReadLine());

//Console.WriteLine("Mesleğinizi Giriniz: ");
//string job = Console.ReadLine();

//Console.WriteLine();
//Console.WriteLine("--- Kullanıcı Bilgileri ---");
//Console.WriteLine($"Ad: {name}");
//Console.WriteLine($"Yaş: {age}");
//Console.WriteLine($"Boy: {height} metre");
//Console.WriteLine($"Meslek: {job}");

//Console.WriteLine();
//Console.WriteLine("---------------------------");

//Console.WriteLine("Lütfen bir sayı giriniz: ");

//int number = Convert.ToInt32(Console.ReadLine());

//if (number > 0)
//{
//    Console.WriteLine("Girdiğiniz sayı pozitiftir.");
//}
//else if (number < 0)
//{
//    Console.WriteLine("Girdiğiniz sayı negatiftir.");
//}
//else
//{
//    Console.WriteLine("Girdiğiniz sayı sıfırdır.");
//}

//Console.WriteLine("Lütfen Sınav Notunuzu Giriniz: ");

//int examScore = Convert.ToInt32(Console.ReadLine());

//if (examScore < 0 || examScore > 100)
//{
//    Console.WriteLine("Geçersiz bir not girdiniz. Lütfen 0 ile 100 arasında bir değer giriniz.");
//}
//else if (examScore >= 85)
//{
//    Console.WriteLine("Notunuz: Çok İyi");
//}
//else if (examScore >= 70)
//{     Console.WriteLine("Notunuz: İyi");
//}
//else if (examScore >= 50)
//{
//    Console.WriteLine("Notunuz: Geçti");
//}
//else
//{
//    Console.WriteLine("Notunuz: Kaldı");
//}


string username = "alperen";
int password = 12345;

Console.WriteLine("Kullanıcı Adı: ");
string inputUsername = Console.ReadLine();

Console.WriteLine("Şifre: ");
int inputPassword = Convert.ToInt32(Console.ReadLine());

if ( inputUsername == username && inputPassword == password)
{
    Console.WriteLine("Giriş Başarılı! Hoşgeldiniz");
}

else if ( inputUsername == username && inputPassword != password)
{     
    Console.WriteLine("Şifre Hatalı! Lütfen tekrar deneyiniz.");
}
else if ( inputUsername != username && inputPassword == password)
{
    Console.WriteLine("Kullanıcı Adı Hatalı! Lütfen tekrar deneyiniz.");
}
else
{
    Console.WriteLine("Kullanıcı Adı ve Şifre Hatalı! Lütfen tekrar deneyiniz.");
}