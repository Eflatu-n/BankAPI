using System;
using System.Collections.Generic;
using System.Text;

namespace BankAPI;

public class User
{
    public event Action<decimal>? LowBalance;

    public string Name { get; set; } = string.Empty;
    public string SurName { get; set; } = string.Empty;
    public DateTime BirthDay { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty; // sadece setPassword ile değişir

    public Guid Id { get; set; } = Guid.NewGuid();

    private decimal balance;
    public decimal Balance
    {
        get => balance;
        set
        {
            balance = value;
            if (balance < 100)
                LowBalance?.Invoke(balance);
        }
    }

    // Parametresiz constructor JSON için gerekli
    public User() { }

    // Deposit ve Withdraw metotları
    public void Deposit(decimal amount) => Balance += amount;
    public void Withdraw(decimal amount) => Balance -= amount;

    // Şifreyi set etmek için fonksiyon

    public User(string name, string surName, DateTime birthDay, string userName, string password)
    {
        Id = Guid.NewGuid();
        Name = name;
        SurName = surName;
        BirthDay = birthDay;
        UserName = userName;
        SetPassword(password);
        Balance = 0; // varsayılan
    }


    public void SetPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new ArgumentException("Şifre en az 6 karakter olmalı ve boş olamaz.");

        using var sha = System.Security.Cryptography.SHA256.Create();
        var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        PasswordHash = Convert.ToHexString(hash);
    }
}
