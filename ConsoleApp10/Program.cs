// See https://aka.ms/new-console-template for more information

using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

class UserInputDTO
{
    public DateTime Date { get; set; }
    public string Action { get; set; }
    public string Unit { get; set; }
    public int Value { get; set; }
    
}

class Program
{
    static void Main()
    {      
        var input= GetInput();
        var output = Calc(input);
        Display(output);

    }
    private static UserInputDTO GetInput()
    {
        var result = new UserInputDTO();
        Console.WriteLine("Enter the date (DD/MM/YYYY): ");
        var input = Console.ReadLine();
        DateTime date;
        if (!DateTime.TryParseExact(input, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        {
            Console.WriteLine("Invalid date format");
        }
        result.Date = date;

        Console.WriteLine("Do you want to add or minus ?");
        var action = Console.ReadLine();
        var isValid = false;
        while (!isValid)
        {
            isValid = true;
            if (action != "add" && action != "minus")
            {
                Console.WriteLine("Invalid action");
                isValid = false;
            }
        }
         result.Action = action;

        Console.WriteLine("days or months ?");
        var units = Console.ReadLine();
        if (units != "days" && units != "months")
        {
            Console.WriteLine("Invalid action");
        }
        result.Unit  = units;

        Console.WriteLine($"How many {units}?");
        var val = int.Parse(Console.ReadLine());
        result.Value = val;

        return result;


    }

    private static DateTime Calc(UserInputDTO input)
    {
        if (input.Unit == "days")
        {
            return input.Action == "add" ? input.Date.AddDays(input.Value) : input.Date.AddDays(-input.Value);
        }
        else if (input.Unit == "months")
        {
            return input.Action == "add" ? input.Date.AddMonths(input.Value) : input.Date.AddMonths(-input.Value);
        }
        throw new Exception("invalid action ");
       
    }
    private static void Display(DateTime resdate)
    {
        Console.WriteLine("reult date is: " + resdate.ToString("dd/MM/yyyy"));
    }
}
