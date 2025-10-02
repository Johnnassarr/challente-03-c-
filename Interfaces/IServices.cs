using Mottu.PatioAPI.Models;

namespace Mottu.PatioAPI.Interfaces;

public interface IMotoService
{
    Task<IEnumerable<Moto>> GetAllAsync();
    Task<Moto?> GetByIdAsync(int id);
    Task<Moto> CreateAsync(Moto moto);
    Task<Moto> UpdateAsync(Moto moto);
    Task DeleteAsync(int id);
}

public interface IPessoaService
{
    Task<IEnumerable<Pessoa>> GetAllAsync();
    Task<Pessoa?> GetByIdAsync(int id);
    Task<Pessoa> CreateAsync(Pessoa pessoa);
    Task<Pessoa> UpdateAsync(Pessoa pessoa);
    Task DeleteAsync(int id);
}

public interface IMovimentacaoService
{
    Task<IEnumerable<Movimentacao>> GetAllAsync();
    Task<Movimentacao?> GetByIdAsync(int id);
    Task<Movimentacao> CreateAsync(Movimentacao movimentacao);
    Task<Movimentacao> UpdateAsync(Movimentacao movimentacao);
    Task DeleteAsync(int id);
}