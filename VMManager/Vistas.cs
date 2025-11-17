using System;
using System.Collections.Generic;
using VMManager.Models;

namespace VMManager.Views
{
    public static class VmViews
    {
        public static void ShowAll(IEnumerable<VirtualMachine> vms)
        {
            Console.WriteLine("\n--- LISTADO DE MÁQUINAS VIRTUALES ---");
            foreach (var vm in vms)
            {
                Console.WriteLine(vm.ToString());
            }
            Console.WriteLine("-------------------------------------\n");
        }
    }
}
