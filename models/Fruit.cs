using System;
using System.Collections.Generic;
using System.Text;

namespace aprl2Htask.models
{
    abstract class Fruit
    {
        public double Price;
        public string Sort;
        public abstract void Taste();
    }
}
