using apiAluno.Context;
using apiAluno.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace apiAluno.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly AppDbContext context;
        public AlunoService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<Aluno> Create(Aluno aluno)
        {
            if (aluno is null) return null;
            context.Alunos.Add(aluno);
            await context.SaveChangesAsync();
            return aluno;
        }

        public async Task<Aluno> Delete(int id)
        {
            Aluno aluno = await FindByIdAsync(id);
            if (aluno is null) return null;
            context.Alunos.Remove(aluno);
            await context.SaveChangesAsync();

            return aluno;

        }

        public async Task<IEnumerable<Aluno>> FindAllAsync()
        {
            return await context.Alunos.AsNoTracking().ToListAsync();
        }

        public async Task<Aluno> FindByIdAsync(int id)
        {
            Aluno aluno = await context.Alunos.FindAsync(id);
            if (aluno is null) return null;
            return aluno;
        }

        public async Task<Aluno> FindByNameAsync(string name)
        {
            Aluno aluno = await context.Alunos.FirstOrDefaultAsync(a => a.Name.Contains(name));
            return aluno;
        }

        public async Task<Aluno> Update(int id, Aluno aluno)
        {
            Aluno alunoDb = await context.Alunos.FindAsync(id);
            if (alunoDb is null) return null;
            if (alunoDb.Id != aluno.Id) return null;

            alunoDb.Name = aluno.Name;
            alunoDb.Email = aluno.Email;
            alunoDb.Age = aluno.Age;

            context.Alunos.Update(alunoDb);
            await context.SaveChangesAsync();
            return alunoDb;
        }
    }
}
