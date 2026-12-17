using Microsoft.AspNetCore.Mvc;
using ToDoList_WebAPI.services;

namespace ToDoList_WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class TarefaController : ControllerBase
{
    public TarefaController()
    {
    }

    //Get
    [HttpGet]
    public ActionResult<List<Tarefa>> GetAll() =>
    TarefaService.GetAll();

    //Post
    [HttpPost]
    public IActionResult Create(Tarefa tarefa)
    {
        TarefaService.Add(tarefa); 
        
        return CreatedAtAction(nameof(GetAll), tarefa);     
    }

}