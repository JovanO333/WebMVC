using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebMVC.Models;

[Table("CLIENTE")]
public partial class Cliente
{
    [Key]
    public int ClienteId { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    public string Documento { get; set; } = null!;

    [StringLength(150)]
    public string? Direccion { get; set; }

    [StringLength(100)]
    public string? Correo { get; set; }
}
