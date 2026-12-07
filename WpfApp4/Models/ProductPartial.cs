using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4
{
    public partial class Product
    {

        public string CategoryName
        {
            get
            {
                return Category?.Name;
            }
        }
        public string DiscountNum
        {
            get
            {
                return "Скидка: " + Discount + "%";
            }
        }
        public string SupplierName
        {
            get
            {
                return Supplier?.Name;
            }
        }
        public string ProducerName
        {
            get
            {
                return Producer?.Name;
            }
        }
        public bool Discount15
        {
            get
            {
                return Discount > 17;
            }
        }
        public bool HasDiscount
        {
            get
            {
                return Discount > 0;
            }
        }
        public string FinalPrice
        {
            get
            {
                if (Discount > 0)
                {
                    decimal result = Price - ((Price / 100) * Discount);
                    return $"{result:0.##}";
                }
                return string.Empty;
            }

        }
        public decimal FinalPriceDecimal
        {
            get
            {
                if (Discount > 0)
                {
                    decimal result = Price - ((Price / 100) * Discount);
                    return result;
                }
                else return Price;
            }
        }
        public bool IsOutOfStock
        {
            get
            {
                return Count == 0;
            }
        }
    }
}