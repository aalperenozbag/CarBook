using System;
using System.Collections.Generic;
using System.Text;

namespace CarBook.Domain.Entities
{
    internal class CarFeature
    {

        public int CarFeatureID { get; set; }
        public int CarID { get; set; }
        public Car Car { get; set; }
        public int FeatureID { get; set; }
        public Feature CarID { get; set; }
        public bool Available { get; set; }

    }
}
