using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LINQ_Connection;

// EF core Attributes are called Data Annotations

// Task: task category, task title, task due date, task duration, if task forwarded, task delayed duration, recurring task (true / false)
// Task status: not-started, on-progess ,completed 
// Date of creation , DueDate, Task duration: how much time does it need to be completed, if it needs 3 days to complete, its a 
    // big task, so which sub-tasks should be completed today and which tomorrow
    // recurring task : true / false, is it a task to be performed everyday
// eg: fitness, cycling, 30min ,today, if not forwarded then its completed recurring Task yes


public class Task
{

    [Key]
    public int Id {get; set;}

    public string Category {get; set;}
    public string Title {get; set;}

    public bool Recurring {get; set;}

    public DateTime DateCreated {get; set;}

    // public string Status {get; set;}

    // public string Delay {get; set;}

    
    // public TimeOnly timeOnly{get; set;}
}
public class User
{
    // The name of the properties should be the same as database field names, otherwise use attributes to specify field /column names to EF:
    [Key]
    public int Id {get; set;}
    public string Name {get; set;}
    public int Roll_No {get; set;}
}

public class MyDbContext : DbContext
{
    // By default, EF core looks for the name of DbSet property Defined in the DbContext class to
    // Know the name of the table in the database configured in OnConfiguring()
    public DbSet<Task> Tasks {get; set;} 
    

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = "server=localhost;database=c_sharptest;uid=root;pwd=;";

        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    }



}
public class Class1
{
    public static void Main(string[] args)
    {
        
        using (var db = new MyDbContext())
        {
            
            var tasks = db.Tasks.ToList(); 

            Console.WriteLine("--- All Tasks---");
            foreach(var task in tasks)
            {
                Console.WriteLine($"Id = {task.Id} | Name: {task.Title} | Roll No. : {task.Category} DateTime: {task.DateCreated}");
            }

            // Creating and adding records:

            var newTask = new Task {Category = "Fitness", Recurring = true, Title = "Cycling", DateCreated = DateTime.Now};

            var alreadyExist = db.Tasks.Any(t => t.Title == newTask.Title); 

            
            if(alreadyExist)
            {
                Console.WriteLine("Task already Exist, so not adding");
            } else
            {
                db.Tasks.Add(newTask);

                try
                {
                    db.SaveChanges();
                }catch(Exception ex)
                {
                    Console.WriteLine("Couldn't add the record to db: " + ex.Message);
                }

                Console.WriteLine("added to new task successfully!");    
            }

            var updateTask = db.Tasks.FirstOrDefault(t => t.Title == "Cycling");

            if(updateTask != null)
            {
                updateTask.Recurring = false;

                try
                {
                    db.SaveChanges();
                } catch(Exception ex)
                {
                    Console.WriteLine("Couldn't update: " + ex.Message);
                }

                Console.WriteLine("task update success!");
            } else
            {
                Console.WriteLine("No record found for update");
            }

            var deleteTask = db.Tasks.FirstOrDefault(t => t.Title == "Cycling");

            if (deleteTask != null)
            {
                db.Remove(deleteTask);

                try
                {
                    db.SaveChanges();
                }catch(Exception ex)
                {
                    Console.WriteLine("Couldn't delete: " + ex.Message);
                }
                Console.WriteLine("Task delete success!");
            } else
            {
                Console.WriteLine("no record found for deletion");
            }
            

        }


    }
}


