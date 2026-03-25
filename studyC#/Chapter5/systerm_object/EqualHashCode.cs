using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studyC_.Chapter5.systerm_object
{
    internal class EqualHashCode
    {
        public string Name;

        public override bool Equals(object? obj)
        {
            EqualHashCode p = obj as EqualHashCode;

            if (p == null) return false;

            return this.Name == p.Name;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }
    }
}
