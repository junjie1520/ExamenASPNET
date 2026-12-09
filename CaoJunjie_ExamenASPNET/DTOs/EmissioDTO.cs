using System.ComponentModel.DataAnnotations;
using Streaming.Models;

namespace CaoJunjie_ExamenASPNET.DTOs;

public class EmissioDTO
{
    [Required, MaxLength(100)]
    public string Titol { get; set; }

    public string Categoria { get; set; }

    [Range(10, 720)]
    public int DuradaMinuts { get; set; }
    
    [Required]
    public int CanalID { get; set; }
}