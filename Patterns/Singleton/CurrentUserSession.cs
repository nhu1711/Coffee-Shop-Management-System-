namespace CoffeeShopManagement.Patterns.Singleton
{
    public sealed class CurrentUserSession
    {
        private static CurrentUserSession _instance;
        private static readonly object _lock = new object();

        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }

        private CurrentUserSession() { }

        public static CurrentUserSession Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new CurrentUserSession();
                    return _instance;
                }
            }
        }

        public void Clear()
        {
            UserId = 0;
            Username = null;
            FullName = null;
            RoleName = null;
            Email = null;
            Phone = null;
            IsActive = false;
        }
    }
}