using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Adiciona CORS para permitir requisições do frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

// ─── Armazenamento em memória ────────────────────────────────────────────────
var solicitacoes = new List<Solicitacao>();
var nextId = 1;

// ─── Endpoints ───────────────────────────────────────────────────────────────

// GET /solicitacoes — lista todas
app.MapGet("/solicitacoes", () => Results.Ok(solicitacoes));

// POST /solicitacoes — cria nova solicitação
app.MapPost("/solicitacoes", (Solicitacao nova) =>
{
    if (string.IsNullOrWhiteSpace(nova.Titulo))
        return Results.BadRequest(new { erro = "O campo 'titulo' é obrigatório." });

    if (string.IsNullOrWhiteSpace(nova.Status))
        return Results.BadRequest(new { erro = "O campo 'status' é obrigatório." });

    nova.Id = nextId++;
    solicitacoes.Add(nova);
    return Results.Created($"/solicitacoes/{nova.Id}", nova);
});

// PUT /solicitacoes/{id} — atualiza status
app.MapPut("/solicitacoes/{id}", (int id, AtualizaStatusRequest req) =>
{
    var solicitacao = solicitacoes.FirstOrDefault(s => s.Id == id);

    if (solicitacao is null)
        return Results.NotFound(new { erro = $"Solicitação com id {id} não encontrada." });

    if (string.IsNullOrWhiteSpace(req.Status))
        return Results.BadRequest(new { erro = "O campo 'status' é obrigatório." });

    solicitacao.Status = req.Status;
    return Results.Ok(solicitacao);
});

app.Run();

// ─── Modelos ─────────────────────────────────────────────────────────────────
public class Solicitacao
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Solicitante { get; set; } = string.Empty;
    public string Status { get; set; } = "Pendente";
}

public class AtualizaStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
