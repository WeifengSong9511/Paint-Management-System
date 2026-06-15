using MyConsoleApp.Enum;
using MyConsoleApp.Models;
namespace MyConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            PaintSpecification specification1 = new PaintSpecification("red",5);
            PaintSpecification specification2 = new PaintSpecification("blue",10);
            PaintSpecification specification3 = new PaintSpecification("green",1);
            PaintProduct paintProduct1 = new PaintProduct("red basecoat", PaintType.BaseCoat, specification1, 45.0m);
            PaintProduct paintProduct2 = new PaintProduct("blue glossy", PaintType.Glossy, specification2, 50.0m);
            PaintProduct paintProduct3 = new PaintProduct("green matte", PaintType.Matte, specification3, 60.0m);
            paintProduct1.DisplayInfo();
            paintProduct2.DisplayInfo();
            paintProduct3.DisplayInfo();
            Order order = new Order(paintProduct1,2);
            order.DisplayOrder();
            order.GetTotalPrice();
        }
    }
}
