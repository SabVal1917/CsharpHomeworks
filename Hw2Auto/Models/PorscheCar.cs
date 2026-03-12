using Hw2Auto.interfaces;
using Hw2Auto.Models;

public class PorscheCar : ACar, IGas, IMechanicalGearbox
{
    public PorscheCar()
    {
        Brand = "Porsche";
        SeatsCount = 2;
        MultimediaSystem = "PCM (Porsche Communication Management)";
    }

    public override string GetDescription() =>
        $"{Brand}: спортивное бензиновое авто с механической коробкой передач, {SeatsCount} местами, {MultimediaSystem} на борту.";
}