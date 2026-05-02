using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using DbCrudApp;

namespace DbCrudApp;
/// <summary>
/// Главный класс программы - консольная утилита для CRUD-операций с БД
/// Поддерживает два режима работы: ADO.NET и Entity Framework
/// </summary>
class Program
{
    /// <summary>
    /// Точка входа в программу
    /// </summary>
    /// <param name="args">Аргументы командной строки</param>
    static void Main(string[] args)
    {
        try
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            string connectionString = config.GetConnectionString("DefaultConnection");
            Console.WriteLine("Выберите режим: 1 - ADO.NET, 2 - Entity Framework");
            string mode = Console.ReadLine();
            if (mode == "1")
            {
                Console.WriteLine("Запущен режим ADO.NET");
                var adoRepo = new AdoNetProductRepository(connectionString);
                RunMenu(adoRepo.Create, adoRepo.ReadAll, adoRepo.Update, adoRepo.Delete);
            }
            else if (mode == "2")
            {
                Console.WriteLine("Запущен режим Entity Framework");
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseSqlServer(connectionString);

                using var efContext = new AppDbContext(optionsBuilder.Options);

                efContext.Database.EnsureCreated();

                var efRepo = new EfProductRepository(efContext);

                RunMenu(efRepo.Create, efRepo.ReadAll, efRepo.Update, efRepo.Delete);
            }
            else
            {
                Console.WriteLine("Неверный выбор. Введите 1 или 2.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ОШИБКА: {ex.Message}");
            Console.WriteLine($"Подробности: {ex.StackTrace}");
        }

        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
    /// <summary>
    /// Отображает интерактивное меню для выполнения CRUD-операций
    /// </summary>
    /// <param name="create">Делегат метода создания товара</param>
    /// <param name="readAll">Делегат метода чтения всех товаров</param>
    /// <param name="update">Делегат метода обновления товара</param>
    /// <param name="delete">Делегат метода удаления товара</param>
    static void RunMenu(Action<string, decimal> create, Action readAll, Action<int, string, decimal> update, Action<int> delete)
    {
        while (true)
        {
            Console.WriteLine("\n--- МЕНЮ CRUD ---");
            Console.WriteLine("1. Создать товар");
            Console.WriteLine("2. Показать все товары");
            Console.WriteLine("3. Обновить товар");
            Console.WriteLine("4. Удалить товар");
            Console.WriteLine("5. Выйти");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Название товара: ");
                        string name = Console.ReadLine();
                        Console.Write("Цена: ");
                        decimal price = decimal.Parse(Console.ReadLine());
                        create(name, price);
                        break;
                    case "2":
                        readAll();
                        break;
                    case "3":
                        Console.Write("ID товара: ");
                        int idUpd = int.Parse(Console.ReadLine());
                        Console.Write("Новое название: ");
                        string newName = Console.ReadLine();
                        Console.Write("Новая цена: ");
                        decimal newPrice = decimal.Parse(Console.ReadLine());
                        update(idUpd, newName, newPrice);
                        break;
                    case "4":
                        Console.Write("ID товара: ");
                        int idDel = int.Parse(Console.ReadLine());
                        delete(idDel);
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при выполнении операции: {ex.Message}");
            }
        }
    }
}