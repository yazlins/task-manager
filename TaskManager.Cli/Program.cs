namespace TaskManager.Cli;

public class Program
{
    public static void Main(string[] args)
    {
        switch (args[0])
        {
            case "list": 
                Index();
                break;
            case "get": 
                Show(args[1]);
                break;
            case "add":
                Create(args[1]);
                break;
            case "update":
                Update(args[1], args[2]);
                break;
            case "delete":
                Delete(args[1]);
                break;
            default:
                Console.WriteLine(@"
                help:

                list    aaaaaaaaaaa
                get
                add
                update
                delete");
                break;
        }
    }

    public static void Index()
    {
        
    }

    public static void Show(string id)
    {
        
    }

    public static void Create(string title)
    {
        
    }

    public static void Update(string id, string title)
    {
        
    }

    public static void Delete(string id)
    {
        
    } 
}

