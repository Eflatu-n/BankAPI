using BankAPI;
using System.Globalization;

internal class Program
{
    static void Main(string[] args)
    {
        string path = "users.json";
        UserRepository repo = new UserRepository(path);
        UserManagement userMgmt = new UserManagement(repo);
        AuthService auth = new AuthService(userMgmt);
        AccountService account = new AccountService(auth, userMgmt);

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n--- Bank API ---");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.Write("Choice: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Name: "); string name = Console.ReadLine()!;
                    Console.Write("Surname: "); string surName = Console.ReadLine()!;
                    Console.Write("Username: "); string userName = Console.ReadLine()!;
                    Console.Write("Password: "); string password = Console.ReadLine()!;

                    Console.Write("Birthdate (yyyy-MM-dd): ");
                    string? input = Console.ReadLine();

                    DateTime birth;
                    try
                    {
                        birth = DateTime.ParseExact(
                            input!,
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture
                        );

                        Console.WriteLine($"Doğum tarihi alındı: {birth:yyyy-MM-dd}");
                    }
                    catch
                    {
                        throw new Exception("Invalid format. Please enter the information in the format shown.");
                    }

                    var result = auth.Register(name, surName, birth, userName, password);

                    if (!result.Success)
                    {
                        Console.WriteLine(result.Message);
                        break;
                    }

                    break;

                case "2":
                    Console.Write("Username: "); string loginUser = Console.ReadLine()!;
                    Console.Write("Password: "); string loginPass = Console.ReadLine()!;

                    var resultLogin = auth.Login(loginUser, loginPass);

                    if (!resultLogin.Success)
                    {
                        bool logout = false;
                        while (!logout)
                        {
                            Console.WriteLine("\n1. Show Balance");
                            Console.WriteLine("2. Deposit");
                            Console.WriteLine("3. Withdraw");
                            Console.WriteLine("4. Logout");
                            Console.Write("Choice: ");
                            var sec = Console.ReadLine();

                            switch (sec)
                            {
                                case "1":
                                    Console.WriteLine($"Balance: {account.GetBalance()}₺");
                                    break;
                                case "2":
                                    Console.Write("Amount Of Deposit: ");
                                    decimal dep = decimal.Parse(Console.ReadLine()!);
                                    account.Deposit(dep);
                                    break;
                                case "3":
                                    Console.Write("Amount of Withdraw: ");
                                    decimal wd = decimal.Parse(Console.ReadLine()!);
                                    account.Withdraw(wd);
                                    break;
                                case "4":
                                    auth.Logout();
                                    logout = true;
                                    break;
                                default:
                                    Console.WriteLine("Invalid Choice.");
                                    break;
                            }
                        }
                    }
                    break;

                case "3":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid Choice.");
                    break;
            }
        }
    }
}
