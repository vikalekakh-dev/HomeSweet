using System;

public class OrderViewModel
{
	public OrderViewModel()
	{
		public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string StatusName { get; set; } 
        public double TotalPrice { get; set; }
        public List<CartItemViewModel> Items { get; set; }
	}
}
