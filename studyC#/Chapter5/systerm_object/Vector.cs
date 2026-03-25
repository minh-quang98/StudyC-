using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studyC_.Chapter5.systerm_object
{
    public struct Vector : IFormattable
    {
        public double x, y, z;

        public Vector(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public double Norm()
        {
            return x * x + y * y + z * z;
        }

        public override string ToString()
        {
            return $"({x}, {y}, {z})";
        }

        public string ToString(string format, IFormatProvider provider)
        {
            if (format == null)
                return ToString();

            switch (format.ToUpper())
            {
                case "N":
                    return "|| " + Norm() + " ||";

                case "VE":
                    return string.Format("( {0:E}, {1:E}, {2:E} )", x, y, z);

                case "IJK":
                    StringBuilder sb = new StringBuilder();
                    sb.Append(x).Append(" i + ");
                    sb.Append(y).Append(" j + ");
                    sb.Append(z).Append(" k");
                    return sb.ToString();

                default:
                    return ToString();
            }
        }
    }
}
