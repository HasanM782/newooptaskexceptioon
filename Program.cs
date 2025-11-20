using enumstructertasks.EmployeeList;
using enumstructertasks.Exceptions;
using enumstructertasks.HotelReservationSystem;
using System.Diagnostics;
using System.Diagnostics.Metrics;
#region Employee List

Employee[] employees = new Employee[]
{
    new Employee("John", "Doe", new DateTime(1990, 5, 24), 2500),
    new Employee("Jane", "Smith", new DateTime(1985, 10, 12), 2000),
    new Employee("Alice", "Johnson", new DateTime(1992, 3, 8), 2200),
    new Employee("Bob", "Brown", new DateTime(1988, 7, 19),1800)
};

static int GetEmployeeCount(Employee[] employees, DateTime start, DateTime end, double minSalary)
{
    int count = 0;
    foreach (var employee in employees)
    {
        if (employee.Birthday >= start && employee.Birthday <= end && employee.Salary >= minSalary)
        {
            Console.WriteLine($"{employee.Name} {employee.Surname}");
            count++;
        }
    }
    return count;
}
DateTime start = new DateTime(1985, 1, 1);
DateTime end = new DateTime(1990, 12, 31);
int result = GetEmployeeCount(employees, start, end, 2000);


#endregion
//Hotel Reservation System
Hotel hotel = new Hotel("Grand Hotel");
Room r1 = new Room("Single Room", 100, 1);
Room r2 = new Room("Deluxe", 250, 3);
Room r3 = new Room("King Suite", 500, 6);
hotel.AddRoom(r1);
hotel.AddRoom(r2);
hotel.AddRoom(r3);
Console.WriteLine("===All Rooms===");
for (int i=0;i <3;i++)
{
    Console.WriteLine(hotel[i]);
}
Console.WriteLine("\n===Reservation Test===");
try
{
    hotel.Reserve(2);
    hotel.Reserve(2);
}
catch (NotAvailableException ex)
{
    Console.WriteLine("NotAvailableException:+ ex.Message");

}
catch (NotFoundException ex)
{
    Console.WriteLine("NotFoundException:+ ex.Message");
}
Console.WriteLine("\n=== Room Found Test===");
try
{
    hotel.Reserve(5);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
Console.WriteLine("\n===Null Id Test===");
try
{
    hotel.Reserve(null);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}