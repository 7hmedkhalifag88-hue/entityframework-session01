using assignment_EF_CORE_1.Classes;
using Microsoft.EntityFrameworkCore;

namespace assignment_EF_CORE_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Requirement 3
            //Console.WriteLine("Requirement 3: SQL Server provider");
            #endregion

            #region Requirement 4
            //Console.WriteLine("Requirement 4: Entities (Book, Author, Category)");
            #endregion

            #region Requirement 5
            //Console.WriteLine("Requirement 5: AppDbContext");
            #endregion

            #region Requirement 6
            using AppDbContext context = new AppDbContext();

            Console.WriteLine($"Can connect: {context.Database.CanConnect()}");

            Console.WriteLine("Applied migrations:");
            foreach (string migration in context.Database.GetAppliedMigrations())
            {
                Console.WriteLine($"- {migration}");
            }
            #endregion

        }
    }
}