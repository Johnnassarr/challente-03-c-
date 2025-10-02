using Mottu.PatioAPI.Interfaces;
using Mottu.PatioAPI.Models;
using Mottu.PatioAPI.Repository;

namespace Mottu.PatioAPI.Services;

public class MovimentacaoService : IMovimentacaoService
{
    private readonly IRepository<Movimentacao> _repository;

    public MovimentacaoService(IRepository<Movimentacao> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Movimentacao>> GetAllAsync() => await _repository.GetAllAsync();

    public async Task<Movimentacao?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

    public async Task<Movimentacao> CreateAsync(Movimentacao movimentacao)
    {
        await _repository.AddAsync(movimentacao);
        await _repository.SaveChangesAsync();
        return movimentacao;
    }

    public async Task<Movimentacao> UpdateAsync(Movimentacao movimentacao)
    {
        await _repository.UpdateAsync(movimentacao);
        await _repository.SaveChangesAsync();
        return movimentacao;
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
        await _repository.SaveChangesAsync();
    }
}