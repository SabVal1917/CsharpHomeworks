using Hw2Auto.interfaces;
using Hw2Auto.Models;

public class UazCar : ACar, IGas, IMechanicalGearbox
{
    public UazCar()
    {
        Brand = "UAZ";
        SeatsCount = 9;
        MultimediaSystem = "Отсутствует (только шум мотора)";
    }

    public override string GetDescription() =>
        $"{Brand}: суровый бензиновый вездеход с надежной механической коробкой передач, {SeatsCount} местами, мультимедиа: {MultimediaSystem}.";
}