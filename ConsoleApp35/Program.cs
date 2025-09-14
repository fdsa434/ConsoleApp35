using ConsoleApp35.context;
using ConsoleApp35.models;

namespace ConsoleApp35
{
    internal class Program
    {
        static void Main(string[] args)
        {
            contextclass context = new contextclass();
            #region tpc add
            //fulltimeemp emp = new fulltimeemp()
            //{
            //    name = "mohamed",
            //    Salary = 15520
            //};
            //context.fulltimes.Add(emp);
            #endregion
            #region tph add
            //fulltimeemp emp = new fulltimeemp()
            //{
            //    name = "ahmed",
            //    Salary = 8456
            //};
            //context.employees.Add(emp);

            #endregion

            context.SaveChanges();

        }
    }
}
