using Register;
using Register.Entity;

bool isRunning = true;
UserService userService = new UserService(new User[0]);
while (isRunning)
{
    Console.WriteLine("\n******** REGISTER ********");
    Console.WriteLine("1. Yeni qeydiyyat");
    Console.WriteLine("2. İstifadəçiləri göstər");
    Console.WriteLine("0. Çıxış");
    Console.Write("Seçiminiz: ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            {
                User user = new User();
                Console.WriteLine("Telefonunuzu ve ya Email adresinizi daxil edin");
                string mobileOrEmail = Console.ReadLine();
                user.MobileOrEmail = mobileOrEmail;
                Console.WriteLine("Şifrənizi daxil edin");
                string password = Console.ReadLine();
                user.Password = password;
                Console.WriteLine("Doğum tarixinizi daxil edin (yyyy-MM-dd)");
                DateTime dateOfBirth = DateTime.Parse(Console.ReadLine());
                user.DateOfBirth = dateOfBirth;
                Console.WriteLine("Adinizi daxil edin");
                string name = Console.ReadLine();
                user.Name = name;
                Console.WriteLine("İstifadəçi adınızı daxil edin");
                string userName = Console.ReadLine();
                user.UserName = userName;

                
                userService.AddUser(user);
                //userService.ShowUsers();

                break;
            }

        case "2":
            userService.ShowUsers();
            break;

        case "0":
            isRunning = false;
            Console.WriteLine("Proqramdan çıxılır...");
            break;

        default:
            Console.WriteLine("Yanlış seçim! Yenidən cəhd edin.");
            break;
    }
}