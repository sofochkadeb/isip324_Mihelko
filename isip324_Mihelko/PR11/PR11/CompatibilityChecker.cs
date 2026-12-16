using System.Collections.Generic;
using System.Linq;

namespace PR11
{
    public static class CompatibilityChecker
    {
        public static List<string> CheckCompatibility(List<basepart_> parts)
        {
            var errors = new List<string>();

            // Получаем basepart для каждого типа
            var cpuBase = parts.FirstOrDefault(p => p.parttypeid == 1);
            var gpuBase = parts.FirstOrDefault(p => p.parttypeid == 2);
            var ramBase = parts.FirstOrDefault(p => p.parttypeid == 3);
            var mbBase = parts.FirstOrDefault(p => p.parttypeid == 4);
            var caseBase = parts.FirstOrDefault(p => p.parttypeid == 5);
            var psuBase = parts.FirstOrDefault(p => p.parttypeid == 6);
            var coolerBase = parts.FirstOrDefault(p => p.parttypeid == 7);

            // Получаем специфичные объекты через навигационные свойства
            var cpu = cpuBase?.cpu_;
            var gpu = gpuBase?.gpu_;
            var ram = ramBase?.ram_;
            var motherboard = mbBase?.motherboard_;
            var case_ = caseBase?.case_;
            var psu = psuBase?.powersupply_;
            var cooler = coolerBase?.processorcooler_;

            // 1. Сокет CPU ↔ Материнская плата
            if (cpu != null && motherboard != null)
            {
                if (cpu.socketid != motherboard.socketid)
                {
                    var cpuSocket = Core.Context.socket_.FirstOrDefault(s => s.id == cpu.socketid);
                    var mbSocket = Core.Context.socket_.FirstOrDefault(s => s.id == motherboard.socketid);
                    errors.Add($"Несовместим сокет: CPU ({cpuSocket?.name}) и материнская плата ({mbSocket?.name})");
                }
            }

            // 2. Сокет CPU ↔ Кулер
            if (cpu != null && cooler != null)
            {
                bool supports = Core.Context.socketprocessorcooler_
                    .Any(spc => spc.socketid == cpu.socketid && spc.processorcoolerid == cooler.id);
                if (!supports)
                {
                    var cpuSocket = Core.Context.socket_.FirstOrDefault(s => s.id == cpu.socketid);
                    errors.Add($"Кулер не поддерживает сокет {cpuSocket?.name}");
                }
            }

            // 3. Форм-фактор материнки ↔ Корпус
            if (motherboard != null && case_ != null)
            {
                bool compatible = Core.Context.boardformfactorcase_
                    .Any(bffc => bffc.caseid == case_.id && bffc.formfactorid == motherboard.formfactorid);
                if (!compatible)
                {
                    var ff = Core.Context.formfactor_.FirstOrDefault(f => f.id == motherboard.formfactorid);
                    errors.Add($"Материнская плата ({ff?.name}) не подходит к корпусу");
                }
            }

            // 4. Тип памяти материнки ↔ RAM
            if (motherboard != null && ram != null)
            {
                if (motherboard.memorytypeid != ram.memorytypeid)
                {
                    var mbMemType = Core.Context.memorytype_.FirstOrDefault(m => m.id == motherboard.memorytypeid);
                    var ramMemType = Core.Context.memorytype_.FirstOrDefault(m => m.id == ram.memorytypeid);
                    errors.Add($"Несовместим тип памяти: плата ({mbMemType?.name}) и RAM ({ramMemType?.name})");
                }
            }

            // 5. Мощность БП ↔ потребление GPU
            if (psu != null && gpu != null && gpu.recommendpower.HasValue)
            {
                if (psu.power < gpu.recommendpower.Value)
                    errors.Add($"Блок питания ({psu.power} Вт) слабее рекомендуемого для GPU ({gpu.recommendpower} Вт)");
            }

            return errors;
        }
    }
}
