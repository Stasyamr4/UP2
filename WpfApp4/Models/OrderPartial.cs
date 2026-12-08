using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4
{
    public partial class Order
    {
        public string OrderStatusName
        {
            get
            {
                return Status.Name;
            }
        }
        public string OrderPickUpPointAddress
        {
            get
            {
                return Address.Name;
            }
        }
        public string OrderArticle
        {
            get
            {
                if (!Core.Context.ProductOrder.Any() || ProductOrder == null)
                {
                    return string.Empty;
                }
                return string.Join(", ", ProductOrder.Select(op => $"{op.Product?.Article}, {op.CountProduct}"));
            }
        }
    }
}