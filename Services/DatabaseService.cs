using Microsoft.EntityFrameworkCore;
using OOO_Posuda.DB;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OOO_Posuda.Services
{
    public class DatabaseService
    {
        private readonly TradeContext _context;

        public DatabaseService()
        {
            _context = new TradeContext();
        }

        // Пользователи - используем правильное название навигации
        public List<User> GetUsers()
        {
            return _context.Users
                .Include(u => u.UserRoleNavigation)  // Вместо Role
                .ToList();
        }

        public User? GetUserByLogin(string login, string password)
        {
            return _context.Users
                .Include(u => u.UserRoleNavigation)  // Вместо Role
                .FirstOrDefault(u => u.UserLogin == login && u.UserPassword == password);
        }

        // Товары
        public List<Product> GetProducts()
        {
            return _context.Products.ToList();
        }

        public List<string> GetManufacturers()
        {
            return _context.Products
                .Select(p => p.ProductManufacturer)
                .Where(m => !string.IsNullOrEmpty(m))
                .Distinct()
                .OrderBy(m => m)
                .ToList();
        }

        public Product? GetProductByArticle(string article)
        {
            return _context.Products.Find(article);
        }

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            _context.Entry(product).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteProduct(Product product)
        {
            // Проверяем наличие в заказах через правильное навигационное свойство
            bool inOrders = _context.OrderProducts
                .Any(op => op.ProductArticleNumber == product.ProductArticleNumber);

            if (inOrders)
            {
                throw new Exception("Нельзя удалить товар, который присутствует в заказах");
            }

            _context.Products.Remove(product);
            _context.SaveChanges();
        }

        public List<Product> SearchProducts(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return GetProducts();

            searchText = searchText.ToLower();

            return _context.Products
                .Where(p =>
                    (p.ProductName != null && p.ProductName.ToLower().Contains(searchText)) ||
                    (p.ProductDescription != null && p.ProductDescription.ToLower().Contains(searchText)) ||
                    (p.ProductManufacturer != null && p.ProductManufacturer.ToLower().Contains(searchText)) ||
                    (p.ProductCategory != null && p.ProductCategory.ToLower().Contains(searchText)))
                .ToList();
        }

        // Заказы - используем правильные названия
        public List<Order> GetOrders()
        {
            return _context.Orders
                .Include(o => o.OrderProducts)
                .ThenInclude(op => op.ProductArticleNumberNavigation)  // Вместо Product
                .ToList();
        }

        public void AddOrder(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }

        // Проверка соединения
        public bool TestConnection()
        {
            try
            {
                return _context.Database.CanConnect();
            }
            catch
            {
                return false;
            }
        }
    }
}