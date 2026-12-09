public class PayrollCalculator
{
    // Polimorfisms ir redzams foreach ciklā, kur katrs Employee objekts 
    // (vai tas būtu FullTimeEmployee, HourlyEmployee vai SalesEmployee)
    // izsauc savu paša realizēto CalculateSalary() metodi. PayrollCalculator nav jāmaina,
    // jo tas strādā ar abstrakto klasi Employee un tās CalculateSalary() metodi,
    // nevis ar konkrētām klasēm. Tas atbilst Liskovas aizvietošanas principam - jebkura 
    // klase, kas manto Employee, var aizvietot to bez koda izmaiņām.
    public decimal TotalSalary(List<Employee> employees)
    {
        decimal total = 0m;
        foreach (Employee employee in employees)
        {
            total += employee.CalculateSalary();
        }
        return total;
    }
}