namespace authAPI.DispositivosDiversos.Dtos.request
{
    public class UpdateDispositivosDiversosRequestDto
    {
        public required string Patrimonio { get; set; }
        public required string Nome { get; set; }
        public required string Tipo { get; set; }
        public required string Descricao { get; set; }
        public bool Ativo { get; set; } = true;
    }
}
