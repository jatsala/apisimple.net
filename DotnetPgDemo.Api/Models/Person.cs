using System.ComponentModel.DataAnnotations;

namespace DotnetPgDemo.Api.Models;

public class Person
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(30)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Lastname { get; set; } = string.Empty;

}
