using Mottu.PatioAPI.Interfaces;
using Mottu.PatioAPI.Models;
using Mottu.PatioAPI.Repository;

namespace Mottu.PatioAPI.Services;

public class PessoaService : IPessoaService
{
    private readonly IRepository<Pessoa> _repository;

    public PessoaService(IRepository<Pessoa> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Pessoa>> GetAllAsync() => await _repository.GetAllAsync();

    public async Task<Pessoa?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

    public async Task<Pessoa> CreateAsync(Pessoa pessoa)
    {
        await _repository.AddAsync(pessoa);
        await _repository.SaveChangesAsync();
        return pessoa;
    }

    public async Task<Pessoa> UpdateAsync(Pessoa pessoa)
    {
        await _repository.UpdateAsync(pessoa);
        await _repository.SaveChangesAsync();
        return pessoa;
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
        await _repository.SaveChangesAsync();
    }
}