using Hw2Auto.Enums;
using Hw2Auto.Factories;
using Hw2Auto.Interfaces;

Console.WriteLine("Доступные марки: Tesla, Toyota, Lada, BMW, UAZ, Porsche");

while (true)
{
    Console.Write("\nВведите марку автомобиля или 'done' для остановки ввода: ");
    string? input = Console.ReadLine();
    if (input?.ToLower() == "done")
    {
        break;
    }
    if (Enum.TryParse(input, true, out CarType selectedCarType))
    {
        ICar myCar = CarFactory.CreateCar(selectedCarType);
        Console.WriteLine($"\"{myCar.GetDescription()}\"");
    }
    else
    {
        Console.WriteLine("Ошибка! Такой марки нет в нашей фабрике. Попробуйте снова.");
    }
}

Console.WriteLine("Программа завершена.");