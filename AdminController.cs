using System;
using System.Collections.Generic;

namespace UniRide.Controllers
{
    public class StudentAccount
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string UniEmail { get; set; }
        public string Status { get; set; } = "Active";
    }

    public class AdminController
    {
        private static List<StudentAccount> users = new List<StudentAccount>();

        public void RegisterUser(StudentAccount user)
        {
            users.Add(user);
        }

        public void BlockUser(int userId)
        {
            var user = users.Find(u => u.UserId == userId);
            if (user != null)
            {
                user.Status = "Blocked";
                Console.WriteLine($"User {user.Name} ({user.UniEmail}) has been blocked.");
            }
        }

        public List<StudentAccount> GetAllUsers()
        {
            return users;
        }
    }
}
