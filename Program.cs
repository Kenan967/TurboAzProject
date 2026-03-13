using TurboAzProject.Services;

namespace TurboAzProject
{
    class Program
    {
        static void Main()
        {
            CarService service = new CarService();
            service.FilterCars();
        }
    }

}
