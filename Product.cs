using System;

public class Product
{
	public Product()
	{
        [Key]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters.")]
        public string ProductName { get; set; }

        [StringLength(300, ErrorMessage = "Description cannot exceed 300 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(1, 5000, ErrorMessage = "Price must be between 1 and 5000.")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        [Range(1, 1000, ErrorMessage = "Please select a valid category.")]
        public int CategoryID { get; set; }

        public bool IsActive { get; set; }
}
}
	}
}
