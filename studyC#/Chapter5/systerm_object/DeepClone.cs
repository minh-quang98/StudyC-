using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studyC_.Chapter5.systerm_object
{
    public class Address
    {
        public string City;
        public Address(string city) => City = city;
    }
    public class DeepClone
    {
        public int Age;
        public Address HomeAddress;

        public DeepClone DeepCopy()
        {
            DeepClone other = (DeepClone)this.MemberwiseClone();

            other.HomeAddress = new Address(this.HomeAddress.City);
            return other;
        }
    }
}
