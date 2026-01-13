// Task1
// Person person1 = new Person();
// person1.Firstname="Shahrom";
// person1.Lastname="Sharipov";
// person1.Age=26;
// System.Console.WriteLine($"My name is {person1.GetFullName()}");
// System.Console.WriteLine($"My birth year is {person1.GetBirthYear()}");
// task2

// Rectangle rectangle1=new Rectangle();
// rectangle1.Width=7;
// rectangle1.Height=4;
// System.Console.WriteLine($"Area={rectangle1.GetArea()}");
// Rectangle rectangle2=new Rectangle();
// rectangle2.Width=9;
// rectangle2.Height=8;
// System.Console.WriteLine($"Area={rectangle2.GetArea()}");
// task4
Car myCar =new Car ("Toyota","Camry",2026);
Console.WriteLine($"Make: {myCar.Make}");
Console.WriteLine($"Model: {myCar.Model}");
Console.WriteLine($"Year: {myCar.Year}");
Console.WriteLine($"Mileage: {myCar.Mileage} miles");
Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");
myCar.Drive(100);
myCar.AddFuel(10);
Console.WriteLine($"After the trip and refueling:");
Console.WriteLine($"Mileage: {myCar.Mileage} miles");
Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");
       