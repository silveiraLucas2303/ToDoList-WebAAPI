using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Globalization;
using System.IO.Pipelines;

namespace ToDoList_WebAPI.services;

public static class TarefaService
{


    static string pastaDados = @"C:\code\ToDoList-WebAAPI\dados";
    static List<Tarefa> tarefas { get; }

    static TarefaService()
    {
        //List<Tarefa> Tarefas = new List<Tarefa> { };

        string caminhoJson = Path.Combine(pastaDados, "tarefas.json");

        var opcoes = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json1 = File.ReadAllText(caminhoJson);

        tarefas =
        JsonSerializer.Deserialize<List<Tarefa>>(json1)
        ?? new List<Tarefa>();

    }

    public static List<Tarefa> GetAll() => tarefas;

    public static void Add(Tarefa tarefa)
    {
        tarefa.Id = tarefas.Count + 1;
        tarefa.Descricao = "newDescription";
        tarefa.DataRegistro = DateTime.Now;
        tarefa.Prazo = DateTime.Now;
        tarefas.Add(tarefa);

        string caminhoJson = Path.Combine(pastaDados, "tarefas.json");

        var opcoes = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(tarefas, opcoes);
        File.WriteAllText(caminhoJson, json);
    }



    public static List<Tarefa> lerTarefas()
    {
        List<Tarefa> tarefas = new List<Tarefa> { };
        
        string caminhoJson = Path.Combine(pastaDados, "tarefas.json");

        var opcoes = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string json = JsonSerializer.Serialize(tarefas, opcoes);
        File.WriteAllText(caminhoJson, json);

        string json1 = File.ReadAllText(caminhoJson);

        tarefas =
        JsonSerializer.Deserialize<List<Tarefa>>(json1)
        ?? new List<Tarefa>();

        return tarefas;
    }

    public static void gravarTarefas(List<Tarefa> tarefas)
    {

        string caminhoJson = Path.Combine(pastaDados, "tarefas.json");

        var opcoes = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(tarefas, opcoes);
        File.WriteAllText(caminhoJson, json);
    }


    public static void criarLista()
    {
        List<Tarefa> tarefas = new List<Tarefa> { };

        string caminhoJson = Path.Combine(pastaDados, "tarefas.json");

        var opcoes = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string json = JsonSerializer.Serialize(tarefas, opcoes);
        File.WriteAllText(caminhoJson, json);
    }


    public static bool procuraLista()
    {
        bool hasJson = true;
        List<Tarefa> tarefas = new List<Tarefa> { };

        string caminhoJson = Path.Combine(pastaDados, "tarefas.json");
        Directory.CreateDirectory(pastaDados);

        hasJson = File.Exists(caminhoJson);

        return hasJson;
    }

}