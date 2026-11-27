using System;

public class Order
{
	public Order()
	{
        [Key]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Customer is required.")]
        [Range(1, 100000, ErrorMessage = "Please select a valid customer.")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Order date is required.")]
        public DateTime OrderDate { get; set; }

        [Required(ErrorMessage = "Delivery date is required.")]
        public DateTime DeliveryDate { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [Range(1, 100, ErrorMessage = "Please select a valid status.")]
        public int StatusId { get; set; }

        [Range(0, 100000, ErrorMessage = "Total price cannot be negative.")]
        public double TotalPrice { get; set; }
    }
}
	}
}
