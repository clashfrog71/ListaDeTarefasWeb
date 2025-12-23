using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using WebApplication1.Data;
using WebApplication1.classes;
namespace WebApplication1;

public static class TarefaEndpoints
{
    public static void MapTarefaEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Tarefa").WithTags(nameof(Tarefa));

        group.MapGet("/", async (WebApplication1Context db) =>
        {
            return await db.Tarefa.ToListAsync();
        })
        .WithName("GetAllTarefas");

        group.MapGet("/{id}", async Task<Results<Ok<Tarefa>, NotFound>> (int id, WebApplication1Context db) =>
        {
            return await db.Tarefa.AsNoTracking()
                .FirstOrDefaultAsync(model => model.id == id)
                is Tarefa model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetTarefaById");

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Tarefa tarefa, WebApplication1Context db) =>
        {
            var affected = await db.Tarefa
                .Where(model => model.id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.id, tarefa.id)
                    .SetProperty(m => m.titulo, tarefa.titulo)
                    .SetProperty(m => m.concluida, tarefa.concluida)
                    .SetProperty(m => m.InicioTarefa, tarefa.InicioTarefa)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateTarefa");

        group.MapPost("/", async (Tarefa tarefa, WebApplication1Context db) =>
        {
            db.Tarefa.Add(tarefa);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Tarefa/{tarefa.id}",tarefa);
        })
        .WithName("CreateTarefa");

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, WebApplication1Context db) =>
        {
            var affected = await db.Tarefa
                .Where(model => model.id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteTarefa");
    }
}
