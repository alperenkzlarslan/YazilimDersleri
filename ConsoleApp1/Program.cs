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


//string username = "alperen";
//string password = "12345";

//Console.WriteLine("Kullanıcı Adı: ");
//string inputUsername = Console.ReadLine();

//Console.WriteLine("Şifre: ");
//string inputPassword = Console.ReadLine();

//if ( inputUsername == username && inputPassword == password)
//{
//    Console.WriteLine("Giriş Başarılı! Hoşgeldiniz");
//}

//else if ( inputUsername == username && inputPassword != password)
//{     
//    Console.WriteLine("Şifre Hatalı! Lütfen tekrar deneyiniz.");
//}
//else if ( inputUsername != username && inputPassword == password)
//{
//    Console.WriteLine("Kullanıcı Adı Hatalı! Lütfen tekrar deneyiniz.");
//}
//else
//{
//    Console.WriteLine("Kullanıcı Adı ve Şifre Hatalı! Lütfen tekrar deneyiniz.");
//}

//Console.WriteLine("ALPERENBANKA HOŞGELDİNİZ...");
//Console.WriteLine("Lütfen yapmak istediğiniz işlemi seçiniz: ");

//Console.WriteLine();

//double balance = 10000;

//Console.WriteLine("1- Para Çekme");
//Console.WriteLine("2- Para Yatırma");
//Console.WriteLine("3- Bakiye Görüntüleme");

//Console.WriteLine();

//int choice = Convert.ToInt32(Console.ReadLine());   

//if (choice == 1)

//    { Console.WriteLine("Çekmek İstediğiniz Tutarı Giriniz: "); 
//    double withdrawAmount = Convert.ToDouble(Console.ReadLine()); 

//    if (withdrawAmount < 0)
//    {
//        Console.WriteLine("Geçersiz Tutar! İşlem Başarısız.");
//    }
//    else if (withdrawAmount > balance)
//    {
//        Console.WriteLine("Yetersiz Bakiye! İşlem Başarısız.");
//    }
//    else
//    {
//        balance -= withdrawAmount;
//        Console.WriteLine($"İşlem Başarılı! Kalan Bakiye: {balance}");
//    }

//}

//else if (choice == 2)
//{ Console.WriteLine("Lütfen Yatırmak İstediğiniz Tutarı Giriniz: "); 
//    double depositAmount = Convert.ToDouble(Console.ReadLine());
//    balance += depositAmount;
//    Console.WriteLine($"İşlem Başarılı! Yeni Bakiye: {balance}");
//}
//else if (choice == 3)
//{
//    Console.WriteLine($"Mevcut Bakiye: {balance}");
//}
//else
//{
//    Console.WriteLine("Geçersiz Seçim! Lütfen 1, 2 veya 3 numaralı işlemlerden birini seçiniz.");
//}


//Console.WriteLine("Lütfen bir sayı giriniz: ");
//int number = Convert.ToInt32(Console.ReadLine());

//int counter = 1;

//while (counter <= number)
//{
//    Console.WriteLine();
//    Console.WriteLine(counter);
//    counter++;
//}


Console.WriteLine("ALPERENBANKA HOŞGELDİNİZ...");
Console.WriteLine("Lütfen yapmak istediğiniz işlemi seçiniz: ");

Console.WriteLine();

double balance = 10000;

while (true)
{

    Console.WriteLine("1- Para Çekme");
    Console.WriteLine("2- Para Yatırma");
    Console.WriteLine("3- Bakiye Görüntüleme");
    Console.WriteLine("4- Menüden Çıkış");

    Console.WriteLine();

    int choice = Convert.ToInt32(Console.ReadLine());

    if (choice == 1)

    {
        Console.WriteLine("Çekmek İstediğiniz Tutarı Giriniz: ");
        double withdrawAmount = Convert.ToDouble(Console.ReadLine());

        if (withdrawAmount <= 0)
        {
            Console.WriteLine("Geçersiz Tutar! İşlem Başarısız.");
        }
        else if (withdrawAmount > balance)
        {
            Console.WriteLine("Yetersiz Bakiye! İşlem Başarısız.");
        }
        else
        {
            balance -= withdrawAmount;
            Console.WriteLine($"İşlem Başarılı! Kalan Bakiye: {balance}");
        }

    }

    else if (choice == 2)
    {
        Console.WriteLine("Lütfen Yatırmak İstediğiniz Tutarı Giriniz: ");
        double depositAmount = Convert.ToDouble(Console.ReadLine());
        if (depositAmount <= 0)
        {
            Console.WriteLine("Geçersiz Tutar! İşlem Başarısız.");
        }
        else
        {
            balance += depositAmount;
            Console.WriteLine($"İşlem Başarılı! Yeni Bakiye: {balance}");
        }
    }
    else if (choice == 3)
    {
        Console.WriteLine($"Mevcut Bakiye: {balance}");
    }
    else if (choice == 4)
    {
        Console.WriteLine("Menüden çıkılıyor...");
        break;
    }
    else
    {
        Console.WriteLine("Geçersiz Seçim! Lütfen 1, 2, 3 veya 4 numaralı işlemlerden birini seçiniz.");
    }
}
