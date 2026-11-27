using System;

public class Status
{
	public Status()
	{
        [Key]
        public int StatusId { get; set; }

        [Required(ErrorMessage = "Status name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Status must be between 2 and 50 characters.")]
        public string StatusName { get; set; }
    }
}
	}
}
