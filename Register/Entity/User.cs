using Register;
using System.Text.RegularExpressions;
namespace Register.Entity
{
    internal class User
    {
        //private int _Id;
        private string _MobileOrEmail;
        private string _Password;
        private DateTime _DateOfBirth;
        private string _Name;
        private string _UserName;


        public User()
        {
            
        }

        public User(string mobileOrEmail, string password, DateTime dateOfBirth, string name, string userName)
        {
            //_Id = id;
            _MobileOrEmail = mobileOrEmail;
            _Password = password;
            _DateOfBirth = dateOfBirth;
            _Name = name;
            _UserName = userName;
        }
        //public int Id 
        //{
        //    get { return _Id; }
        //    set { _Id = value; }
        //}
        public string MobileOrEmail 
        {
            get { return _MobileOrEmail;}
            set
            {

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Telefon və ya email boş ola bilməz.");
                    return;
                }
                string input = value.Trim();
                if (input.Length==13 && input.StartsWith("+994")) {
                    Array.ForEach(input.ToCharArray(), c =>
                    {
                        if (!char.IsDigit(c) && c != '+')
                        {
                            Console.WriteLine("Telefon formatı düzgün deyil.");
                            return;
                        }
                    });
                    Console.WriteLine("Telefon nomresi düzgün daxil edildi.");
                    _MobileOrEmail= input;
                }
                else if (input.Length >= 5 && input.Contains("@") && input.Contains("."))
                {
                    Console.WriteLine("Email düzgün daxil edildi.");
                    _MobileOrEmail = input;
                }
                else
                {
                    Console.WriteLine("Telefon və ya email formatı düzgün deyil.");
                    return;
                }
            }
        }
        
        public string Password 
        { 
            get { return _Password; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Şifrə boş ola bilməz.");
                    return;
                }
                string input = value.Trim();
                if (input.Length < 8)
                {
                    Console.WriteLine("Şifrə ən azı 8 simvol olmalıdır.");
                    return;
                }
                else
                {
                    if (input.Any(char.IsUpper)
                        && input.Any(char.IsLower)
                        && input.Any(char.IsDigit)
                        && input.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)))
                    {
                        Console.WriteLine("Şifrə düzgün daxil edildi.");
                        _Password = input;
                    }
                    else
                    {
                        Console.WriteLine("Şifrə ən azı bir böyük hərf, bir kiçik hərf, bir rəqəm və bir xüsusi simvol içerməlidir.");
                        return;
                    }
                }
            }
        }
        public DateTime DateOfBirth
        {
            get { return _DateOfBirth; }
            set
            {
                if (value > DateTime.Today)
                {
                    Console.WriteLine("Doğum tarixi gələcəkdə ola bilməz.");
                    return;
                }
                //.Date tekce ili ayi gunu yoxlayir vaxti yox
                else if (value.Date.AddYears(13) <= DateTime.Today)
                {
                    Console.WriteLine("Doğum tarixi düzgün daxil edildi.");
                    _DateOfBirth = value;
                }
                else
                {
                    Console.WriteLine("İstifadəçi ən azı 13 yaşında olmalıdır.");
                    return;
                }
            }
        }
        public string Name 
        { 
            get { return _Name; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Ad boş ola bilməz.");
                    return;
                }
                string input = value.Trim();
                if (input.Length < 2 || input.Length > 100 )
                {
                    Console.WriteLine("Ad 2 ilə 100 simvol arasında olmalıdır.");
                    return;
                }
                else if (input.Any(char.IsDigit))
                {
                    Console.WriteLine("Ad rəqəm içərməməlidir.");
                    return;
                }
                else
                {
                    Console.WriteLine("Ad düzgün daxil edildi.");
                    _Name = input;
                }
            }
        }
        public string UserName 
        { 
            get { return _UserName; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("İstifadəçi adı boş ola bilməz.");
                    return;
                }
                string input = value.Trim();
                if (input.Length < 3 || input.Length > 50)
                {
                    Console.WriteLine("İstifadəçi adı 3 ilə 50 simvol arasında olmalıdır.");
                    return;
                }
                else if (!input.Any(char.IsLetterOrDigit))
                {
                    Console.WriteLine("İstifadəçi adında ən azı bir hərf və ya rəqəm olmalıdır.");
                    return;
                }
                else if (!input.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '.'))
                {
                    Console.WriteLine("İstifadəçi adı yalnız hərflər, rəqəmlər, alt xətt (_) və nöqtə (.) içərə bilər.");
                    return;
                }
                else
                {
                    Console.WriteLine("İstifadəçi adı düzgün daxil edildi.");
                    _UserName = input;
                }
            }
        }
    }
}
