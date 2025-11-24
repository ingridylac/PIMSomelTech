using System.Collections.Generic;
using System.Threading.Tasks;
using SomelTechProject.Models;

public interface IIAService
{
    Task<string> ObterRespostaIAAsync(long? clienteId, string mensagem, List<IAMensagem> historico);

    Task<long> CriarNovoTicketAsync(long? clienteId, string assunto, string descricao);
}
