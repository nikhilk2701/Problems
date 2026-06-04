public class Employee
{
    public int id { get; set; }
    public string Name { get; set; }
    public DateTime dateOfBirth { get; set; }
    public Gender Gender { get; set; }

    public Employee(int id, string name, DateTime dateOfBirth, Gender gender)
    {
        this.id = id;
        this.Name = name;
        this.dateOfBirth = dateOfBirth;
        this.Gender = gender;
    }

    public int GetAge()
    {
        DateTime today = DateTime.Today;
        int year = today.Year - dateOfBirth.Year;
        return year;
    }

}

public enum Gender
{
    Male,
    Female,
    Other
}