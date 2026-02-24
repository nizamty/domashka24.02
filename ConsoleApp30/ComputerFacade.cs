using System;

namespace ComputerSystem
{
    public class ComputerFacade
    {
        private BIOS _bios;
        private HardwareChecks _hardware;
        private OperatingSystem _os;

        public ComputerFacade()
        {
            _bios = new BIOS();
            _hardware = new HardwareChecks();
            _os = new OperatingSystem();
        }

        public void Start()
        {
            Console.WriteLine("--- Запуск компьютера через Фасад ---");
            _bios.Execute();
            _hardware.CheckMemory();
            _hardware.CheckDrives();
            _os.Load();
            Console.WriteLine("--- Компьютер успешно запущен ---");
        }
    }
}