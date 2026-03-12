using Hw2Auto.interfaces;
using Hw2Auto.Models;

public class BmwCar : ACar, IGas, IAutomaticalGearbox
{
    public BmwCar()
    {
        Brand = "BMW";
        SeatsCount = 5;
        MultimediaSystem = "iDrive 8";
    }

    public override string GetDescription() =>
        $"{Brand}: премиальное бензиновое авто с автоматической коробкой передач, {SeatsCount} местами, {MultimediaSystem} на борту.";
}