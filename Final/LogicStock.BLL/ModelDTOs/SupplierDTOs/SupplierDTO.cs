using System;
using System.Collections.Generic;
using System.Text;

public class SupplierDTO
{
    public int SupplierId { get; set; }
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public bool IsActive { get; set; }
}
