using System.ComponentModel.DataAnnotations;

public class LoginBibliotekarDTO
{
    [Required]
    public int JBR { get; set; }
    [Required]
    public string? Lozinka { get; set; }
}
