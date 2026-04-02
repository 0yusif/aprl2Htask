using System;
using System.Collections.Generic;
using System.Text;

namespace aprl2Htask.models
{
    class Apple : Fruit
    {
        public int VitaminA;
        public int VitaminB;

        public override void Taste()
        {
            Console.WriteLine("Alma şirindir");
        }
    }
}
