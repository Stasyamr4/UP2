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
                return Address.Address1;
            }
        }
        public string OrderArticle
        {
            get
            {
                if (!Core.Context.Product_Order.Any() || Product_Order == null)
                {
                    return string.Empty;
                }
                return string.Join(", ", Product_Order.Select(op => $"{op.Product?.Article}, {op.Count}"));
            }
        }
    }
}