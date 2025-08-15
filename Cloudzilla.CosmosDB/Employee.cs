class Employee
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public double? Salary { get; set; } = 0.0;
    public string Department { get; set; } = string.Empty;  

    public override string ToString()
    {
        return $"{FirstName} {LastName} works in {Department} and earns {Salary:C}.";
    }
}