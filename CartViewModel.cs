using System;

public class CartViewModel
{
	public CartViewModel()
	{
		public List<CartItemViewModel> Items { get; set; }

        [Required(ErrorMessage = "Delivery date is required.")]
        public DateTime DeliveryDate { get; set; }

        [Required(ErrorMessage = "Delivery address is required.")]
        public string DeliveryAddress { get; set; }

        public double FinalPrice { get; set; }
	}
}
