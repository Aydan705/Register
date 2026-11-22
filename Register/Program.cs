using Register;
using Register.Entity;

Console.WriteLine("******************REGISTER******************");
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

UserService userService = new UserService(new User[0]);
userService.AddUser(user);
userService.AddUser(user);
userService.AddUser(user);
userService.ShowUsers();