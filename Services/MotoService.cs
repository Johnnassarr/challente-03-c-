using Mottu.PatioAPI.Interfaces;
using Mottu.PatioAPI.Models;
using Mottu.PatioAPI.Repository;

namespace Mottu.PatioAPI.Services;

public class MotoService : IMotoService
{
    private readonly IRepository<Moto> _repository;

    public MotoService(IRepository<Moto> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Moto>> GetAllAsync() => await _repository.GetAllAsync();

    public async Task<Moto?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

    public async Task<Moto> CreateAsync(Moto moto)
    {
        await _repository.AddAsync(moto);
        await _repository.SaveChangesAsync();
        return moto;
    }

    public async Task<Moto> UpdateAsync(Moto moto)
    {
        await _repository.UpdateAsync(moto);
        await _repository.SaveChangesAsync();
        return moto;
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
        await _repository.SaveChangesAsync();
    }
}