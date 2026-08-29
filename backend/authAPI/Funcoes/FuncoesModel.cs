using authAPI.Funcoes.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace authAPI.Funcoes
{
    [Index(nameof(Nome), IsUnique = true)]
    public class FuncoesModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Nome { get; set; }

        public string? Descricao { get; set; }

        public NivelFuncao Nivel { get; set; } = NivelFuncao.Normal;

        public ModuloFuncao Modulo { get; set; } = ModuloFuncao.Normal;

        public bool Ativo { get; set; } = true;
    }
}