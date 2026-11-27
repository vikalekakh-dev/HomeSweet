using System;

public class OrderItem
{
	public OrderItem()
	{
        [Required]
        [Range(1, 100000, ErrorMessage = "Invalid Order ID.")]
        public int OrderId { get; set; }

        [Required]
        [Range(1, 100000, ErrorMessage = "Invalid Product ID.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, 200, ErrorMessage = "Quantity must be between 1 and 200.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Unit price is required.")]
        [Range(1, 5000, ErrorMessage = "Unit price must be greater than 0.")]
        public double UnitPrice { get; set; }
    }
}
	}
}
