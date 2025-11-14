using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebMVC.Models;

[Table("EMPLEADO")]
public partial class Empleado
{
    [Key]
    public int EmpleadoId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    public string Documento { get; set; } = null!;

    [StringLength(150)]
    public string? Direccion { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(50)]
    public string? Cargo { get; set; }
}
