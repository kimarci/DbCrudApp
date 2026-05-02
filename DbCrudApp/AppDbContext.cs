using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbCrudApp
{
    /// <summary>
    ///  Контекст базы данных для работы с Entity Framework
    ///  Предоставляет доступ к таблицам базы данных
    /// </summary>
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}