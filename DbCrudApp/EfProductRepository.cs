using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbCrudApp
{
    /// <summary>
    /// Репозиторий для работы с товарами через Entity Framework
    /// Выполняет CRUD-операции с использованием ORM
    /// </summary>
    public class EfProductRepository
    {
        private readonly AppDbContext _context;

        public EfProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Create(string name, decimal price)
        {
            _context.Products.Add(new Product { Name = name, Price = price });
            _context.SaveChanges();
            Console.WriteLine("Товар добавлен через EF.");
        }
        public void ReadAll()
        {
            foreach (var p in _context.Products.ToList())
            {
                Console.WriteLine($"Id: {p.Id}, Название: {p.Name}, Цена: {p.Price} руб.");
            }
        }
        public void Update(int id, string newName, decimal newPrice)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                product.Name = newName;
                product.Price = newPrice;
                _context.SaveChanges();
                Console.WriteLine("Товар обновлён через EF.");
            }
            else
            {
                Console.WriteLine("Товар не найден.");
            }
        }
        public void Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
                Console.WriteLine("Товар удалён через EF.");
            }
            else
            {
                Console.WriteLine("Товар не найден.");
            }
        }
    }
}