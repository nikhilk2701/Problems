using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

public class Program
{
    public static void Main(string[] args)
    {
        // var res = ReverseString.ReverseStringUsingStringBuilder("Testing");
        // Console.WriteLine(res + " \n");
        // int[] arr = [1, 2, 3, 4, 5];
        // string[] strArr = ["Hello", "World", "C#", "Programming"];
        // ReverseArray.ReverseArrayinPlace(strArr);
        // int result = FindSecondLargestEelement.FindSecondLargest(arr);
        // Console.WriteLine("Second largest element : {0} \n", result);
        // int[] arrWithZeros = [0, 1, 0, 3, 12];
        // int[] resultArr = MoveAllZerosToEnd.MoveZerosToEnd(arrWithZeros);
        // Console.WriteLine("Array after moving zeros to end: {0} \n", string.Join(", ", resultArr));
        // int[] arr1 = [1, 2, 3, 4, 5];
        // int[] arr2 = [4, 5, 6, 7, 8];
        // int[] merged = MergeTwoSortedArrays.MergeSortedArrays(arr1, arr2);
        // Console.WriteLine("Merged array: {0} \n", string.Join(", ", merged));
        // int[] arrForMove = { 1, 2, 3, 4, 5, 6, 7, 8 };
        // int k = 3;
        // MoveElementsByk.MoveElements(arrForMove, k);
        // Console.WriteLine(string.Join(", ", arrForMove) + " \n");

        // var dbContext = new MyDbContext();
        // dbContext.Database.EnsureCreated();

        // // var user = new User { Name = "John Doe" };
        // // dbContext.Users.Add(user);
        // var res = dbContext.SaveChanges();
        // int option = int.MinValue;
        // Console.WriteLine("Select an option:");
        // Console.WriteLine("1. Insert a new user");
        // Console.WriteLine("2. Display all users");
        // Console.WriteLine("4. Delete all users");
        // Console.WriteLine("3. Exit");
        // option = Convert.ToInt32(Console.ReadLine());

        // switch (option)
        // {
        //     case 1:
        //         Console.WriteLine("Enter user name:");
        //         string userName = Console.ReadLine()!;
        //         var newUser = new User { Name = userName! };
        //         dbContext.Users.Add(newUser);
        //         dbContext.SaveChanges();
        //         Console.WriteLine("User added successfully.");
        //         break;
        //     case 2:
        //         var allUsers = dbContext.Users.ToList();
        //         foreach (var u in allUsers)
        //         {
        //             Console.WriteLine($"User ID: {u.Id}, Name: {u.Name}");
        //         }
        //         break;
        //     case 3:
        //         Console.WriteLine("Exiting...");
        //         break;
        //     case 4:
        //         dbContext.Users.ExecuteDelete();
        //         Console.WriteLine("All users deleted successfully.");
        //         break;
        //     default:
        //         Console.WriteLine("Invalid option. Please select a valid option.");
        //         break;
        // }
        // Console.WriteLine("Enter the Todo ID to fetch:");
        // var postId = Console.ReadLine();
        // var result = new Program().GetUserTodoAsync(int.Parse(postId)).Result;
        // Console.WriteLine($"Todo ID: {result.Id}, User ID: {result.UserId}, Title: {result.Title}, Completed: {result.Completed}");

        var accounts = new List<Account>
            {
                new Account { Id = 1, Balance = 1000, Type = "Savings" },
                new Account { Id = 2, Balance = 500, Type = "Checking" },
                new Account { Id = 3, Balance = 5000, Type = "Savings" }
            };
        // Filter: Get all savings accounts
        var allAccounts = accounts.Where(x => x.Type == "Savings").ToList();
        foreach (var acc in allAccounts)
        {
            Console.WriteLine($"{acc.Id} {acc.Type} {acc.Balance}");
        }

        // Transform: Get just the balances
        var balances = accounts.Select(x => x.Balance).ToList();
        Console.WriteLine(string.Join(", ", balances));

        // Aggregate: Sum all balances
        var totalbalance = accounts.Sum(x => x.Balance);
        Console.WriteLine($"Total Balance: {totalbalance}");

        // High-value savings accounts
        var highValueSavings = accounts.Where(x => x.Type == "Savings").Where(x => x.Balance >= 1000).OrderByDescending(x => x.Balance).Select(x => new { x.Id, x.Balance }).ToList();
        foreach (var item in highValueSavings)
        {
            Console.WriteLine($"{item.Id} {item.Balance}");
        }

        var groupedByType = accounts
                                .GroupBy(a => a.Type)
                                .Select(g => new
                                {
                                    Type = g.Key,
                                    Count = g.Count(),
                                    TotalBalance = g.Sum(a => a.Balance)
                                });

        foreach (var group in groupedByType)
        {
            Console.WriteLine($"Type: {group.Type}, Count: {group.Count}, Total Balance: {group.TotalBalance},");
        }

    }

    public async Task<UserTodo> GetUserTodoAsync(int postId)
    {
        var response = await new HttpClient().GetAsync($"https://jsonplaceholder.typicode.com/todos/{postId}");
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine(content);
            var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var userTodo = System.Text.Json.JsonSerializer.Deserialize<UserTodo>(content, options);
            return userTodo!;
        }
        else
        {
            throw new Exception($"Failed to fetch data. Status code: {response.StatusCode}");
        }
    }

}
public class Account
{
    public int Id { get; set; }
    public decimal Balance { get; set; }
    public string Type { get; set; }
}
public class UserTodo
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Completed { get; set; }
}