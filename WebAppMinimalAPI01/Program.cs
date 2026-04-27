var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TodoRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/todos", (TodoRepository repo) => repo.GetAll());

app.MapGet("/todos/{id}", (int id, TodoRepository repo) =>
{
    var todo = repo.GetById(id);
    if (todo != null) return Results.Ok(todo);
    else return Results.NotFound();
});

app.MapPost("/todos", (Todo item, TodoRepository repo) =>
{
    var id = repo.Add(item);
    return Results.Created($"/todos/{id}", item);
});

app.MapPut("/todos/{id}", (int id, Todo input, TodoRepository repo) => repo.Update(id, input) ? Results.NoContent(): Results.NotFound());

app.MapDelete("/todos/{id}", (int id, TodoRepository repo) => repo.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();

public class Todo
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsComplited { get; set; } = false;
}

public class TodoRepository
{
    private readonly List<Todo> _todos = new();

    private int _id = 1;
    public List<Todo> GetAll() => _todos;

    public int Add(Todo item)
    {
        item.Id = _id;
        _todos.Add(item);
        _id++;
        return item.Id;
    }

    public Todo? GetById(int id)
    {
        return _todos.FirstOrDefault(t => t.Id == id);
    }

    public bool Update(int id, Todo updateTodo)
    {
        var crntTodo = this.GetById(id);
        if (crntTodo == null) return false;

        crntTodo.Title = updateTodo.Title;
        crntTodo.IsComplited = updateTodo.IsComplited;

        return true;
    }

    public bool Delete(int id)
    {
        var todo = GetById(id);
        if (todo == null) return false; 

        _todos.Remove(todo);
        return true;
    }
}
