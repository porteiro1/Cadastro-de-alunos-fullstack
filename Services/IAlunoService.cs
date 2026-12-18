using apiAluno.Models;

namespace apiAluno.Services
{
    public interface IAlunoService
    {
        Task<IEnumerable<Aluno>> FindAllAsync();
        Task<Aluno> FindByNameAsync(string name);
        Task<Aluno> FindByIdAsync(int id);
        Task<Aluno> Create(Aluno aluno);
        Task<Aluno> Update(int id, Aluno aluno);
        Task<Aluno> Delete(int id);
    }
}
