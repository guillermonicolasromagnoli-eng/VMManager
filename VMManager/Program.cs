using System;
using System.Threading.Tasks;
using VMManager.Models;
using VMManager.Controllers;
using VMManager.Views;

namespace VMManager
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var controller = new VMController();

            // Crear 4 VMs estáticas
            var dp1 = new DataProcessInstance(
                "dp-01", "1.0", "Ubuntu 22.04",
                "s3://company/raw", "s3://company/processed"
            );

            var dp2 = new DataProcessInstance(
                "dp-02", "1.1", "Debian 11",
                "/mnt/source.csv", "/mnt/output.db"
            );

            var app1 = new AppInstance(
                "app-01", "2.0", "Ubuntu 20.04",
                "dotnet", "7.0", "postgres://db:5432/app1"
            );

            var app2 = new AppInstance(
                "app-02", "2.1", "Ubuntu 20.04",
                "node", "18.15", "mysql://db:3306/appdb"
            );

            controller.Create(dp1);
            controller.Create(dp2);
            controller.Create(app1);
            controller.Create(app2);

            VmViews.ShowAll(controller.GetAll());

            Console.WriteLine("Levantando todas las instancias...");
            await controller.StartAllAsync();

            VmViews.ShowAll(controller.GetAll());

            Console.WriteLine("Presiona ENTER para detener todas...");
            Console.ReadLine();

            await controller.StopAllAsync();

            VmViews.ShowAll(controller.GetAll());

            Console.WriteLine("Fin. ENTER para salir.");
            Console.ReadLine();
        }
    }
}
