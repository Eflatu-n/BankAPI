namespace BankAPI
{
    public class AccountService
    {
        private readonly AuthService auth;
        private readonly UserManagement userManagement;

        public AccountService(AuthService auth, UserManagement userManagement)
        {
            this.auth = auth;
            this.userManagement = userManagement;
        }

        public void Deposit(decimal amount)
        {
            if (auth.CurrentUser == null)
            {
                Console.WriteLine("Önce login ol.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Geçersiz tutar.");
                return;
            }

            auth.CurrentUser.Deposit(amount);
            userManagement.SaveChanges();

            Console.WriteLine($"{amount}₺ yatırıldı. Yeni bakiye: {auth.CurrentUser.Balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (auth.CurrentUser == null)
            {
                Console.WriteLine("Önce login ol.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Geçersiz tutar.");
                return;
            }

            if (amount > auth.CurrentUser.Balance)
            {
                Console.WriteLine("Yetersiz bakiye.");
                return;
            }

            auth.CurrentUser.Withdraw(amount);
            userManagement.SaveChanges();

            Console.WriteLine($"{amount}₺ çekildi. Yeni bakiye: {auth.CurrentUser.Balance}");
        }

        public decimal GetBalance()
        {
            if (auth.CurrentUser == null)
            {
                throw new InvalidOperationException("Login required");
            }

            return auth.CurrentUser.Balance;
        }
    }
}
