using aprl2Htask.models;

class Program
{
    static void Main()
    {
        Fruit[] Basket = new Fruit[3];

        Basket[0] = new Apple()
        {
            Price = 2,
            Sort = "Golden",
            VitaminA = 10,
            VitaminB = 5
        };

        Basket[1] = new Pineapple()
        {
            Price = 5,
            Sort = "Tropical",
            VitaminE = 8,
            VitaminD = 3
        };

        Basket[2] = new Orange()
        {
            Price = 3,
            Sort = "Navel",
            VitaminC = 12
        };

        foreach (Fruit item in Basket)
        {
          Console.WriteLine("Price: " + item.Price);
             Console.WriteLine("Sort: " + item.Sort);

            item.Taste();

            if (item is Apple apple)
            {
                Console.WriteLine("VitaminA: " + apple.VitaminA);
                Console.WriteLine("VitaminB: " + apple.VitaminB);
            }
            else if (item is Pineapple pineapple)
            {
                Console.WriteLine("VitaminE: " + pineapple.VitaminE);
                Console.WriteLine("VitaminD: " + pineapple.VitaminD);
            }
            else if (item is Orange orange)
            {
                Console.WriteLine("VitaminC: " + orange.VitaminC);
            }
        }
    }
}