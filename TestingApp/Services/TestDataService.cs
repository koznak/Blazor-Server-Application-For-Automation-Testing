using TestingApp.Models;

namespace TestingApp.Services
{
    public class TestDataService
    {
        private static List<User> _users = new();
        private static List<Product> _products = new();

        public TestDataService()
        {
            InitializeData();
        }

        private void InitializeData()
        {
            if (_users.Count == 0)
            {
                _users = new List<User>
                {
                    new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", Department = "Engineering", JoinDate = DateTime.Now.AddYears(-2), Salary = 95000, Status = "Active" },
                    new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com", Department = "Marketing", JoinDate = DateTime.Now.AddYears(-1), Salary = 85000, Status = "Active" },
                    new User { Id = 3, FirstName = "Bob", LastName = "Johnson", Email = "bob@example.com", Department = "Sales", JoinDate = DateTime.Now.AddMonths(-6), Salary = 75000, Status = "Active" },
                    new User { Id = 4, FirstName = "Alice", LastName = "Williams", Email = "alice@example.com", Department = "HR", JoinDate = DateTime.Now.AddYears(-3), Salary = 78000, Status = "Active" },
                    new User { Id = 5, FirstName = "Charlie", LastName = "Brown", Email = "charlie@example.com", Department = "Engineering", JoinDate = DateTime.Now.AddMonths(-8), Salary = 92000, Status = "Inactive" },
                };
            }

            if (_products.Count == 0)
            {
                _products = new List<Product>
                {
                    new Product { Id = 101, Name = "Laptop", Category = "Electronics", Price = 999.99m, Quantity = 15, Description = "High-performance laptop", CreatedDate = DateTime.Now.AddMonths(-3), Status = "Available" },
                    new Product { Id = 102, Name = "Mouse", Category = "Accessories", Price = 29.99m, Quantity = 150, Description = "Wireless mouse", CreatedDate = DateTime.Now.AddMonths(-6), Status = "Available" },
                    new Product { Id = 103, Name = "Keyboard", Category = "Accessories", Price = 79.99m, Quantity = 50, Description = "Mechanical keyboard", CreatedDate = DateTime.Now.AddMonths(-4), Status = "Available" },
                    new Product { Id = 104, Name = "Monitor", Category = "Electronics", Price = 299.99m, Quantity = 25, Description = "4K Monitor", CreatedDate = DateTime.Now.AddMonths(-5), Status = "Available" },
                    new Product { Id = 105, Name = "USB Cable", Category = "Accessories", Price = 12.99m, Quantity = 200, Description = "3m USB-C cable", CreatedDate = DateTime.Now.AddMonths(-2), Status = "Available" },
                };
            }
        }

        public List<User> GetUsers()
        {
            return _users.OrderBy(u => u.Id).ToList();
        }

        public List<Product> GetProducts()
        {
            return _products.OrderBy(p => p.Id).ToList();
        }

        public void AddUser(User user)
        {
            user.Id = _users.Max(u => u.Id) + 1;
            _users.Add(user);
        }

        public void UpdateUser(User user)
        {
            var existing = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existing != null)
            {
                existing.FirstName = user.FirstName;
                existing.LastName = user.LastName;
                existing.Email = user.Email;
                existing.Department = user.Department;
                existing.Salary = user.Salary;
                existing.Status = user.Status;
            }
        }

        public void DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _users.Remove(user);
            }
        }

        public void DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }

        public void ResetData()
        {
            _users.Clear();
            _products.Clear();
            InitializeData();
        }
    }
}
