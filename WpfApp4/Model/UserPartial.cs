using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4
{
    public partial class User
    {
         public string RoleName
        {
            get
            {
                return Role?.Name;
            }
        }
    }
}
