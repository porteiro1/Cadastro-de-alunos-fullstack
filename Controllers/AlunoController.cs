using apiAluno.Context;
using apiAluno.Models;
using apiAluno.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace apiAluno.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class AlunoController : ControllerBase
{
    private IAlunoService alunoService;

    public AlunoController(IAlunoService alunoService)
    {
        this.alunoService = alunoService;
    }

    [HttpGet]
    public async Task<ActionResult<IAsyncEnumerable<Aluno>>> FindAll()
    {
        try
        {
            return Ok(await alunoService.FindAllAsync());
        }
        catch
        {
            return BadRequest("erro ao obter os alunos");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Aluno>> FindById(int id)
    {
        var aluno = await alunoService.FindByIdAsync(id);
        if(aluno is not null)
        {
            return Ok(aluno);
        }
        return NotFound("Aluno nao encontrado");
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Aluno>> Create(Aluno aluno)
    {
        if (aluno is null) return BadRequest("falha ao cadastrar o aluno");
        await alunoService.Create(aluno);
        return Ok(aluno);   
    }
    [HttpDelete("deleta/{id}")]
    public async Task<ActionResult<Aluno>> Delete(int id)
    {
        var aluno = await alunoService.Delete(id);
        if (aluno is null) return NotFound("nao foi possivel encontrar o aluno");
        return Ok(aluno);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult<Aluno>> Update(int id, Aluno aluno)
    {
        var alunoUp = await alunoService.Update(id, aluno);
        if (alunoUp is null) return BadRequest("nao foi possivel atualizar o aluno");
        return Ok(aluno);
    }
}
