using PayrollApp.Models;
using PayrollApp.Services;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var storage = new JsonStorage();

app.MapGet("/", () => "✅ Payroll App API is running!");

app.MapGet("/employees", () => storage.GetEmployees());
app.MapPost("/employees", (Employee emp) => { storage.AddEmployee(emp); return Results.Ok(emp); });

app.MapGet("/payrolls", () => storage.GetPayrolls());
app.MapPost("/payrolls", (Payroll pay) => { storage.AddPayroll(pay); return Results.Ok(pay); });

app.Run();
