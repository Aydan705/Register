namespace Register.Entity
{
    internal class UserService
    {
        //private List<User> _Users;

        //public UserService(List<User> users)
        //{
        //    _Users = users;
        //}

        //public void AddUser(User user)
        //{
        //    _Users.Add(user);
        //}

        private User[] _Users = Array.Empty<User>();

        public UserService(User[] users)
        {
            _Users = users;
        }

        public void AddUser(User user)
        {
            Array.Resize(ref _Users, _Users.Length + 1);
            _Users[_Users.Length - 1] = user;
        }

        public void ShowUsers()
        {
            foreach (User u in _Users)
            {
                Console.WriteLine($"Name: {u.Name}, Username: {u.UserName}");
                Console.WriteLine("--------------------------------------------");
            }
        }

    }
}
