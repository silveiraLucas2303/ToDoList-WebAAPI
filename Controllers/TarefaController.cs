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

    [HttpGet]
    public ActionResult<List<Tarefa>> GetAll() =>
    TarefaService.lerTarefas();

}