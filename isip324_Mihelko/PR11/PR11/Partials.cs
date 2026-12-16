using System.Linq;

namespace PR11
{
    // Расширение сборки ПК
    public partial class assembly_
    {
        public string FullName => $"{name} (автор: {author})";

        public decimal TotalPrice
        {
            get
            {
                if (partassembly_ == null) return 0;
                return partassembly_.Sum(pa => pa.basepart_.price);
            }
        }
    }

    // Расширение базового компонента
    public partial class basepart_
    {
        public string TypeName => parttype_?.name ?? "Неизвестно";
        public string ManufacturerName => manufacturer_?.name ?? "Неизвестно";
        public string FullDescription => GetFullDescription();

        private string GetFullDescription()
        {
            if (cpu_ != null)
                return $"Сокет: {cpu_.socket_?.name}, Ядер: {cpu_.numberofcores}, Частота: {cpu_.basecorefrequency}-{cpu_.maxcorefrequency} ГГц, Кэш L3: {cpu_.cachel3} МБ, TDP: {cpu_.thermalpower} Вт";
            if (gpu_ != null)
                return $"Интерфейс: {gpu_.gpuinterface_?.name}, Частота: {gpu_.chipfrequency} МГц, Память: {gpu_.videomemory} ГБ, Шина: {gpu_.memorybus} бит, Рекомендуемая мощность БП: {gpu_.recommendpower} Вт";
            if (ram_ != null)
                return $"Тип: {ram_.memorytype_?.name}, Ёмкость: {ram_.capacity} ГБ ({ram_.count}x{ram_.capacity / ram_.count} ГБ), Частота: {ram_.ghz} МГц, Тайминги: {ram_.timings}";
            if (motherboard_ != null)
                return $"Сокет: {motherboard_.socket_?.name}, Форм-фактор: {motherboard_.formfactor_?.name}, Слоты памяти: {motherboard_.memoryslots}, Тип памяти: {motherboard_.memorytype_?.name}, PCI: {motherboard_.pcislots}, SATA: {motherboard_.sataports}, USB: {motherboard_.usbports}";
            if (powersupply_ != null)
                return $"Мощность: {powersupply_.power} Вт, Сертификат: {powersupply_.certificate_?.name}, Размер вентилятора: {powersupply_.fandimension_?.name}";
            if (processorcooler_ != null)
                return $"Размер вентилятора: {processorcooler_.fandimension_?.name}, Тепловых трубок: {processorcooler_.heatpipes}, Скорость: {processorcooler_.minspeed}-{processorcooler_.maxspeed} об/мин, Шум: {processorcooler_.noiselevel} дБ";
            if (storagedevice_ != null)
                return $"Ёмкость: {storagedevice_.capacity} ГБ, Интерфейс: {storagedevice_.storagedeviceinterface_?.name}, Тип: {storagedevice_.storagedevicetype_?.name}";
            if (case_ != null)
                return $"Размер: {case_.casesize_?.name}, Слоты расширения: {case_.expansionslots}, Вентиляторы: {case_.fans}";
            return "";
        }
    }
}
