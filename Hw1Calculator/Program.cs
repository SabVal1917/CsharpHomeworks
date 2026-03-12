Console.WriteLine("Starting calculator, to stop execution type \"q\"");
bool isExit = false;
while (!isExit)
{
    (isExit, var n1) = InputNumber("Type first number");
    if (isExit) { break; }

    (isExit, var n2) = InputNumber("Type second number");
    if (isExit) { break; }

    Console.WriteLine("Type command: +, -, *, /");
    string? command = Console.ReadLine()?.ToLower();
    if (command == "q")
    {
        break;
    }
    try
    {
        double result = command switch
        {
            "+" => n1 + n2,
            "-" => n1 - n2,
            "*" => n1 * n2,
            "/" when n2 == 0 => throw new DivideByZeroException("Division by zero!"),
            "/" => n1 / n2,
            _ => throw new InvalidOperationException("Unknown operation")
        };
        Console.WriteLine($"result: {n1} {command} {n2} = {result}");
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Error: {ex.Message}\n");
        Console.ResetColor();
    }
}

(bool isExit, double number) InputNumber(string message)
{
    Console.WriteLine(message);
    while (true)
    {
        string? input = Console.ReadLine();
        if (input?.ToLower() == "q")
        {
            return (true, 0);
        }
        double number = 0;
        if (double.TryParse(input, out number))
        {
            return (false, number);
        }
        Console.WriteLine("Wrong format, try again...");
    }
}