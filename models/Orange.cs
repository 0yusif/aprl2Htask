using System;
using System.Collections.Generic;
using System.Text;

namespace aprl2Htask.models
{
    class Orange : Fruit
    {
        public int VitaminC;

        public override void Taste()
        {
            Console.WriteLine("Portağal turşdur");
        }
    }
}
