public class EmployeeApp
{
    public static void Main(string[] args)
    {
        //     List<Employee> employees = new()
        //     {
        //         new(1, "Alice", new DateTime(1990, 5, 15), Gender.Female),
        //         new Employee(2, "Bob", new DateTime(1985, 10, 20), Gender.Male),
        //         new Employee(3, "Charlie", new DateTime(1992, 3, 10), Gender.Other),
        //         new Employee(4, "David", new DateTime(1988, 7, 25), Gender.Male),
        //         new Employee(5, "Eve", new DateTime(1995, 12, 5), Gender.Female)
        //    };

        //     foreach (var emp in employees)
        //     {
        //         Console.WriteLine($"ID: {emp.id}, Name: {emp.Name}, Date of Birth: {emp.dateOfBirth.ToShortDateString()}, Gender: {emp.Gender}, Age: {emp.GetAge()}");
        //     }

        //     int avgAge = (int)employees.Average(e => e.GetAge());
        //     Console.WriteLine($"Average Age: {avgAge}");

        //     var ans = employees.GroupBy(e => e.Gender).Select(g => new { Gender = g.Key, AvgAge = (int)g.Average(e => e.GetAge()) }).ToList();
        //     foreach (var item in ans)
        //     {
        //         Console.WriteLine($"Gender: {item.Gender}, Average Age: {item.AvgAge}");
        //     }

        //     var ans1 = employees.Where(e => e.Gender == Gender.Male).Average(e => e.GetAge());
        //     Console.WriteLine($"Average Age of Male Employees: {ans1}");
        //     List<int> ages = [12, 10, 20];
        //     Console.WriteLine($"Average Age: {ages.Average()}");


    }
}