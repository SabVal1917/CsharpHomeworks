using Hw2Auto.interfaces;
using Hw2Auto.Models;

public class LadaCar : ACar, IGas, IMechanicalGearbox
{
    public LadaCar()
    {
        Brand = "Lada";
        SeatsCount = 5;
        MultimediaSystem = "Радиоприемник";
    }

    public override string GetDescription() =>
        $"{Brand}: бензиновое авто с механической коробкой передач, {SeatsCount} местами, {MultimediaSystem} на борту.";
}