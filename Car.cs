using System;

public class Car
{
    public string Make ; 
    public string Model ;
    public int Year ;
    public double Mileage ;
    public double Fuel ;

    public Car(string make, string model, int year)
    {
        Make = make;
        Model = model;
        Year = year;
        Mileage = 0;
        Fuel = 0;
    }


    public void Drive(double miles)
    {
        
        double Needed = miles / 20;

        if (Fuel < Needed)
        {
            Console.WriteLine("Недостаточно топлива. Пожалуйста, заправьтесь.");
        }
        else
        {
            Fuel -= Needed;
            Mileage += miles;
            Console.WriteLine($"Автомобиль проехал {miles} миль.");
        }
    }

        public void AddFuel(double gallons)
    {
        Fuel += gallons;
        Console.WriteLine($"Добавлено топлива: {gallons} галлонов.");
    }
}