using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BankAPI
{
    public class UserRepository
    {
        private readonly string filePath = string.Empty;
        public UserRepository(string path)
        {
            filePath = path;
        }

        public void Save(List<User> users)
        {
            string jsonString = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath,jsonString);
            Console.WriteLine("Users Saved into Json File.");
        }

        public List<User> Load()
        {
            if (!File.Exists(filePath))
            {
                return new List<User>(); // dosya yoksa boş liste
            }

            string readJson = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(readJson))
                return new List<User>(); // dosya boşsa da boş liste

            return JsonSerializer.Deserialize<List<User>>(readJson) ?? new List<User>();
        }


    }
}
