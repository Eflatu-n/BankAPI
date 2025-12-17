using System;
using System.Collections.Generic;
using System.Text;

namespace BankAPI
{
    public class AuthService
    {
        private readonly UserManagement userManagement;
        public User? CurrentUser { get; private set; }

        public AuthService(UserManagement userManagement)
        {
            this.userManagement = userManagement;
        }

        public Result Register(
    string name,
    string surName,
    DateTime birthDay,
    string userName,
    string password)
        {
            // İsim kontrolü
            if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            {
                return Result.Fail("İsim en az 2 karakter olmalı.");
            }

            // Soyisim kontrolü
            if (string.IsNullOrWhiteSpace(surName) || surName.Length < 2)
            {
                return Result.Fail("Soyisim en az 2 karakter olmalı.");
            }

            // Kullanıcı adı uzunluk
            if (string.IsNullOrWhiteSpace(userName) ||
                userName.Length < 3 ||
                userName.Length > 15)
            {
                return Result.Fail("Kullanıcı adı 3-15 karakter arasında olmalı.");
            }

            // Kullanıcı adı karakter seti
            if (!userName.All(char.IsLetterOrDigit))
            {
                return Result.Fail("Kullanıcı adı sadece harf ve rakamlardan oluşmalı.");
            }

            // Kullanıcı adı benzersiz mi?
            if (userManagement.GetAll().Any(u => u.UserName == userName))
            {
                return Result.Fail("Bu kullanıcı adı zaten alınmış.");
            }

            // Şifre uzunluk
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                return Result.Fail("Şifre en az 6 karakter olmalı.");
            }

            // Şifre karmaşıklık
            if (!password.Any(char.IsUpper) ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsDigit))
            {
                return Result.Fail(
                    "Şifre en az 1 büyük harf, 1 küçük harf ve 1 rakam içermeli."
                );
            }

            // Kullanıcı oluştur
            User newUser = new User(name, surName, birthDay, userName, password);

            userManagement.AddUser(newUser);

            return Result.Ok("Kayıt başarılı.");
        }



        public Result Login(string userName, string password)
        {
            string hashedInput = PasswordHasher.Hash(password);

            var user = userManagement
                .GetAll()
                .FirstOrDefault(u =>
                    u.UserName == userName &&
                    u.PasswordHash == hashedInput 
                );

            if (user == null)
            {
                return Result.Fail("Login Unsuccesfull");
            }

            CurrentUser = user;
            Console.WriteLine($"Welcome {user.Name}");

            return Result.Ok("Login Succesfull");
        }

        public void Logout()
        {
            CurrentUser = null;
            Console.WriteLine("Logged Out.");
        }
    }
}
