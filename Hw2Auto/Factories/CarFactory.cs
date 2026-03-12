using CarFactoryProject.Models;
using Hw2Auto.Enums;
using Hw2Auto.Interfaces;
namespace Hw2Auto.Factories;

public class CarFactory {
    public static ICar CreateCar(CarType type) {
        return type switch { 
            CarType.BMW => new BmwCar(),
            CarType.Tesla => new TeslaCar(),
            CarType.Toyota => new ToyotaCar(),
            CarType.Lada => new LadaCar(),
            CarType.UAZ => new UazCar(),
            CarType.Porsche => new PorscheCar(),
            _ => throw new ArgumentException("Неизвестный тип автомобиля")
        };
    }
}
