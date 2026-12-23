using System;

class ParkingSystem
{
    private int[] spaces;

    public ParkingSystem(int big, int medium, int small)
    {
        spaces = new int[] { big, medium, small };
    }

    public bool addCar(int carType)
    {
        if (carType < 1 || carType > 3)
        {
            return false;
        }

        int index = carType - 1;

        if (spaces[index] > 0)
        {
            spaces[index]--;
            return true;
        }

        return false;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter number of big spaces: ");
        int big = int.Parse(Console.ReadLine());

        Console.Write("Enter number of medium spaces: ");
        int medium = int.Parse(Console.ReadLine());

        Console.Write("Enter number of small spaces: ");
        int small = int.Parse(Console.ReadLine());

        ParkingSystem parkingSystem = new ParkingSystem(big, medium, small);

        while (true)
        {
            Console.WriteLine("\n1. Park big car");
            Console.WriteLine("2. Park medium car");
            Console.WriteLine("3. Park small car");
            Console.WriteLine("4. Exit");

            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 4)
            {
                break;
            }

            bool result = parkingSystem.addCar(choice);

            Console.WriteLine(result);
        }
    }
}
