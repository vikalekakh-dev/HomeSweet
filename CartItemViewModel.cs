using System;

public class CartItemViewModel
{
	public CartItemViewModel()
	{
		public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double UnitPrice { get; set; }

        [Range(1, 200, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        public double TotalItemPrice { get; set; }
	}
}
