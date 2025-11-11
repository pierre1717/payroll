namespace PayrollApp.Models;

public class Payroll
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public double Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}
