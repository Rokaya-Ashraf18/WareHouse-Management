using System.ComponentModel.DataAnnotations;

    public class CreateSupplierDTO
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Phone { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Address { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }