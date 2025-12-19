using System;
using System.Data.Common;

class ToDo
{
    public int Id;
    public string Title;
    public string Description;
    public bool IsCompleted;
    public DateTime CreatedAt;

    public ToDo(int id, string title, string description, bool isCompleted)
    {
       
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new Exception("Can not be empaty: ");
        }
        Title = title;
        Id = id;
        IsCompleted = false;
        CreatedAt = DateTime.Now;
        
        if (string.IsNullOrWhiteSpace(Description))
        {
            Description = "No description";
        }
        else
        {
            Description = description;
        }
    }

    public void Complete()
    {
        IsCompleted = true;

    }

    public void Print()
    {
        Console.WriteLine($"ID {Id} - Title {Title} - Description {Description} - datetime {CreatedAt} ");
    }
}


class ToDoService
{
    private List<ToDo> toDos = new List<ToDo>();
    public void AddTo(ToDo toDo)
    {
        if (toDos.Any(t => t.Title == toDo.Title))
        {
            Console.WriteLine("Not to be repeated: ");
            return;
        }
        toDos.Add(toDo);
        Console.WriteLine("Added: ");
    }
    public void RemoveTo(int id)
    {
        var Todoo = toDos.FirstOrDefault(t => t.Id == id);
        if(Todoo == null)
        {
            Console.WriteLine("Not found: ");
            return;
        }
        toDos.Remove(Todoo);
        Console.WriteLine("Removed: ");
    }
    public void Complete(int id)
    {
        var comp = toDos.FirstOrDefault(t => t.Id == id);

        if(comp != null)
        {
            comp.Complete();
            Console.WriteLine($"Task {id} marked as completed: ");
            return;
        }
        else
        {
            Console.WriteLine("Not found: ");
        }
    }
    public ToDo? GetById(int id)
    {
        return toDos.FirstOrDefault(t => t.Id == id);
    }
    public void GetCompleted()
    {
        foreach( var i in toDos.Where(t => t.IsCompleted))
        {
            i.Print();
        }
    }
    public void GetPending()
    {
        foreach( var i in toDos.Where(t => !t.IsCompleted))
        {
            i.Print();
        }
    }

    public void PrintAll()
    {
        if (toDos.Count == 0)
        {
            Console.WriteLine("ToDo is empaty");
        }
        else
        {
            foreach( var i in toDos)
            {
                
                i.Print();
            }
        }
    }
}

class Program
{
    static void Main()
    {
        ToDoService toDoService = new ToDoService();

        toDoService.AddTo(new ToDo(1, "xorvaci", "2kg", false));
        toDoService.AddTo(new ToDo(2, "Study C#", "Read 20chapeters", true));

        toDoService.Complete(1);
        toDoService.GetCompleted();
        toDoService.GetPending();

    }
}