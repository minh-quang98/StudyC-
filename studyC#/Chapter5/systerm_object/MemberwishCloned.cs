using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studyC_.Chapter5.systerm_object
{
    public class MemberwishCloned
    {
        public string Name;

        public MemberwishCloned Clone()
        {
            return (MemberwishCloned)this.MemberwiseClone();
        }
    }
}
