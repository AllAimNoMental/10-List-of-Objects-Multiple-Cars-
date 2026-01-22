using Cars;
public class Program
{
    static void Main()
    {
        Car car1 = CreateCar();
        Car car2 = CreateCar();
        Car car3 = CreateCar();

        List<Car> garage = new List<Car>();
        garage.Add(car1);
        garage.Add(car2);
        garage.Add(car3);

        Console.WriteLine("Cars in garage:");
        foreach (Car car in garage)
        {
            Console.WriteLine(car.model);
        }



    }
    public static Car CreateCar()
    {
        Console.WriteLine("What is the model of your car");
        string input = Console.ReadLine();

        Car car = new Car(input);
        return car;


    }
}