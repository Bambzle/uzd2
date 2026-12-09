using System.Collections.Generic;

public class EmployeeListInitializer
{
    // Privāts statisks saraksts, kurā tiks glabāti visi darbinieku objekti
    private static List<Employee> _employees;

    // Metode, kas inicializē un atgriež darbinieku sarakstu
    public static List<Employee> GetEmployees()
    {
        // Pārbauda, vai saraksts jau ir inicializēts
        if (_employees == null)
        {
            // Inicializē sarakstu ar dažādiem darbinieku objektiem
            _employees = new List<Employee>
            {
                new FullTimeEmployee("Anna", 1200m), // Pilna laika darbinieks ar fiksētu algu
                new HourlyEmployee("Jânis", 8m, 100), // Stundas darbinieks ar stundu likmi un nostrādātām stundām
                new SalesEmployee("Marta", 600m, 2000m) // Pārdošanas darbinieks ar pamatalgu un pārdošanas apjomu
            };
        }
        // Atgriež inicializēto darbinieku sarakstu
        return _employees;
    }
}