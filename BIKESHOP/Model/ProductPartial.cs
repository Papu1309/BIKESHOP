using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIKESHOP.Model
{
    public partial class Products
    {
        public bool HasDiscount => ActiveDiscount > 0;
    }
}
