namespace PrimeVideoApp.Models;

public class UsuarioRolViewModel
{
    public string UserId { get; set; } = "";
    public string Email { get; set; } = "";
    public string UserName { get; set; } = "";
    public List<string> Roles { get; set; } = new();
}

public class AsignarRolViewModel
{
    public string UserId { get; set; } = "";
    public string Email { get; set; } = "";
    public List<string> RolesDisponibles { get; set; } = new();
    public List<string> RolesActuales { get; set; } = new();
}
