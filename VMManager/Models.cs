using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace VMManager.Models
{
    public enum VMState { Down = 0, Up = 1 }

    public abstract class VirtualMachine
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Version { get; set; }
        public string OperatingSystem { get; set; }
        public VMState State { get; protected set; } = VMState.Down;

        public VirtualMachine(string name, string version, string os)
        {
            Name = name;
            Version = version;
            OperatingSystem = os;
        }

        public abstract Task StartAsync();

        public virtual Task StopAsync()
        {
            State = VMState.Down;
            Console.WriteLine($"[{Name}] -> DOWN (0). Instancia detenida.");
            return Task.CompletedTask;
        }

        public override string ToString() =>
            $"Id: {Id} | Nombre: {Name} | Version: {Version} | SO: {OperatingSystem} | Estado: {(int)State} ({State}) | Tipo: {GetType().Name}";
    }

    public class DataProcessInstance : VirtualMachine
    {
        public string SourceData { get; set; }
        public string DestinationData { get; set; }

        public DataProcessInstance(string name, string version, string os, string sourceData, string destinationData) : base(name, version, os)
        {
            SourceData = sourceData;
            DestinationData = destinationData;
        }

        public override async Task StartAsync()
        {
            Console.WriteLine($"[{Name}] Levantando instancia de proceso de datos...");
            await Task.Delay(300);

            bool hasSource = !string.IsNullOrWhiteSpace(SourceData);
            bool hasDest = !string.IsNullOrWhiteSpace(DestinationData);

            if (hasSource && hasDest)
            {
                State = VMState.Up;
                Console.WriteLine($"[{Name}] UP (1). Acceso OK a origen '{SourceData}' y destino '{DestinationData}'.");

                await Task.Run(async () =>
                {
                    Console.WriteLine($"[{Name}] Procesando datos...");
                    await Task.Delay(600);
                    Console.WriteLine($"[{Name}] Proceso finalizado.");
                });
            }
            else
            {
                Console.WriteLine($"[{Name}] ERROR: No hay acceso a origen o destino.");
            }
        }
    }

    public class AppInstance : VirtualMachine
    {
        public string ProgrammingLanguage { get; set; }
        public string LanguageVersion { get; set; }
        public string DatabaseUrl { get; set; }

        public AppInstance(string name, string version, string os, string language, string languageVersion, string databaseUrl) : base(name, version, os)
        {
            ProgrammingLanguage = language;
            LanguageVersion = languageVersion;
            DatabaseUrl = databaseUrl;
        }

        public override async Task StartAsync()
        {
            Console.WriteLine($"[{Name}] Levantando instancia de aplicación...");
            await Task.Delay(300);

            bool langOk = !string.IsNullOrWhiteSpace(ProgrammingLanguage) && !string.IsNullOrWhiteSpace(LanguageVersion);
            bool dbOk = !string.IsNullOrWhiteSpace(DatabaseUrl);

            if (langOk && dbOk)
            {
                State = VMState.Up;
                Console.WriteLine($"[{Name}] UP (1). Lenguaje {ProgrammingLanguage} v{LanguageVersion} instalado. BD: {DatabaseUrl}.");

                await Task.Run(async () =>
                {
                    Console.WriteLine($"[{Name}] Inicializando entorno...");
                    await Task.Delay(600);
                    Console.WriteLine($"[{Name}] Entorno listo.");
                });
            }
            else
            {
                Console.WriteLine($"[{Name}] ERROR: Lenguaje o BD no configurados correctamente.");
            }
        }
    }
}
