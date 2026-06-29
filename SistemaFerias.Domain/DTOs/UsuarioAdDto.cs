using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFerias.Domain.DTOs;

public class UsuarioAdDto
{
    public string Nome { get; set; } = string.Empty;

    public string Login { get; set; } = string.Empty;

    public string? Email { get; set; }
}
