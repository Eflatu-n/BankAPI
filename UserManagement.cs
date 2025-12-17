using System;
using System.Collections.Generic;
using System.Text;

namespace BankAPI
{
    public class UserManagement
    {
        private readonly UserRepository repository;
        private List<User> users;

        public UserManagement(UserRepository repo)
        {
            repository = repo;
            users = repository.Load();
        }

        public void AddUser(User user)
        {
            users.Add(user);
            repository.Save(users);
            Console.WriteLine($"User {user.Name} {user.SurName} added.");
        }

        public void RemoveUser(Guid userId)
        {
            var user = users.FirstOrDefault(u => u.Id == userId);

            if (user != null)
            {
                users.Remove(user);
                repository.Save(users);
                Console.WriteLine($"User {user.Name} {user.SurName} removed.");
            }
            else
            {
                Console.WriteLine("User not found.");
            }

        }
        public void ListUsers()
        {
            Console.WriteLine("All Users:");
            foreach (var u in users)
            {
                Console.WriteLine($"{u.Id} - {u.Name} {u.SurName} - Balance: {u.Balance}");
            }
        }

        public User? FindUser(Guid userId)
        {
            return users.FirstOrDefault(u => u.Id == userId);
        }

        public IReadOnlyList<User> GetAll()
        {
            return users;
        }

        public void SaveChanges()
        {
            repository.Save(users);
        }

    }
}
