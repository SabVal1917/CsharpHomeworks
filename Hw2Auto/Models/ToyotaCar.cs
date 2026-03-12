using Hw2Auto.interfaces;
using Hw2Auto.Models;

public class ToyotaCar : ACar, IGas, IAutomaticalGearbox
{
    public ToyotaCar()
    {
        Brand = "Toyota";
        SeatsCount = 4;
        MultimediaSystem = "Apple CarPlay";
    }

    public override string GetDescription() =>
        $"{Brand}: бензиновое авто с автоматической коробкой передач, {SeatsCount} местами, {MultimediaSystem} на борту.";
}