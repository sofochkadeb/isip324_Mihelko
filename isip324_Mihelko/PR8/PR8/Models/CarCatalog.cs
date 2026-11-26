using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR8.Models
{
    public class CarCatalog
    {
        public static List<CarModel> Models { get; } = new List<CarModel>
        {
            new CarModel { Name = "Lada Vesta", BasePrice = 1500000 },
            new CarModel { Name = "Kia Rio", BasePrice = 2000000 },
            new CarModel { Name = "Toyota Camry", BasePrice = 3500000 }
        };

        public static List<EngineOption> Engines { get; } = new List<EngineOption>
        {
            new EngineOption { Name = "1.6 Бензин (МТ)", ExtraPrice = 0 },
            new EngineOption { Name = "2.0 Бензин (АТ)", ExtraPrice = 150000 },
            new EngineOption { Name = "2.5 Бензин (АТ)", ExtraPrice = 300000 }
        };

        public static List<ColorOption> Colors { get; } = new List<ColorOption>
        {
            new ColorOption { Name = "Белый", ExtraPrice = 0, ColorHex = "#FFFFFF" },
            new ColorOption { Name = "Черный металлик", ExtraPrice = 25000, ColorHex = "#000000" },
            new ColorOption { Name = "Красный", ExtraPrice = 40000, ColorHex = "#FF0000" }
        };

        public static List<ExtraOption> ExtraOptions { get; } = new List<ExtraOption>
        {
            new ExtraOption { Name = "Кожаный салон", Price = 80000},
            new ExtraOption { Name = "Подогрев сидений", Price = 30000 },
            new ExtraOption { Name = "Камера заднего вида", Price = 25000}
        };
    }
}
