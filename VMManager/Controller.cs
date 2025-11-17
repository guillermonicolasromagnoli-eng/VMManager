using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VMManager.Models;

namespace VMManager.Controllers
{
    public class VMController
    {
        private readonly List<VirtualMachine> _store = new List<VirtualMachine>();

        public IEnumerable<VirtualMachine> GetAll() => _store;

        public VirtualMachine GetById(Guid id) => _store.FirstOrDefault(v => v.Id == id);

        public void Create(VirtualMachine vm)
        {
            _store.Add(vm);
            Console.WriteLine($"[Controller] VM '{vm.Name}' creada.");
        }

        public bool Update(Guid id, Action<VirtualMachine> updater)
        {
            var vm = GetById(id);
            if (vm == null) return false;
            updater(vm);
            Console.WriteLine($"[Controller] VM '{vm.Name}' actualizada.");
            return true;
        }

        public bool Delete(Guid id)
        {
            var vm = GetById(id);
            if (vm == null) return false;
            _store.Remove(vm);
            Console.WriteLine($"[Controller] VM '{vm.Name}' eliminada.");
            return true;
        }

        public async Task StartAsync(Guid id)
        {
            var vm = GetById(id);
            if (vm == null)
            {
                Console.WriteLine("[Controller] No encontrada.");
                return;
            }
            await vm.StartAsync();
        }

        public async Task StopAsync(Guid id)
        {
            var vm = GetById(id);
            if (vm == null)
            {
                Console.WriteLine("[Controller] No encontrada.");
                return;
            }
            await vm.StopAsync();
        }

        public async Task StartAllAsync()
        {
            Console.WriteLine("[Controller] StartAllAsync ejecutándose...");
            await Task.WhenAll(_store.Select(vm => vm.StartAsync()));
        }

        public async Task StopAllAsync()
        {
            Console.WriteLine("[Controller] StopAllAsync ejecutándose...");
            await Task.WhenAll(_store.Select(vm => vm.StopAsync()));
        }
    }
}