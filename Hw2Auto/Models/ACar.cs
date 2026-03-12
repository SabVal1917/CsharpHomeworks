using Hw2Auto.Interfaces;

namespace Hw2Auto.Models;

public abstract class ACar : ICar {
    protected string Brand { get; set; } = "Unknown";
    protected int SeatsCount { get; set; } = 4;
    protected string MultimediaSystem { get; set; } = "None";
    public virtual string GetDescription() {
        return $"Марка машины: {Brand}, имеет {SeatsCount} мест, {MultimediaSystem} подключена.";
    }
}