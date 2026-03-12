using Hw2Auto.interfaces;
using Hw2Auto.Models;

namespace CarFactoryProject.Models;

public class TeslaCar : ACar, IElectric, IAutomaticalGearbox
{
    public TeslaCar()
    {
        Brand = "Tesla";
        SeatsCount = 5;
        MultimediaSystem = "Андроид";
    }

    public override string GetDescription() =>
        $"{Brand}: electrical car с автоматической коробкой передач, {SeatsCount} местами, {MultimediaSystem} на борту.";
}