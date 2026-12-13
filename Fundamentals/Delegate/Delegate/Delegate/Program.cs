public class Program
{


   public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
    }


     public delegate decimal   x(int d);


    public void Report( int d, x  xx)
    {
      Console.WriteLine( xx(d));
    }


    public static void Main(string[] args)
    {
   

        var emps= new List<Employee>
        {
                new Employee { Id = 1, Name = "John Doe", Salary = 50000 },
                new Employee { Id = 2, Name = "Jane Smith", Salary = 60000 },
                new Employee { Id = 3, Name = "Bob Johnson", Salary = 55000 },
                new Employee { Id = 1, Name = "John Doe", Salary = 50000 },
                new Employee { Id = 2, Name = "Jane Smith", Salary = 60000 },
                new Employee { Id = 3, Name = "Bob Johnson", Salary = 55000 },
                new Employee { Id = 1, Name = "John Doe", Salary = 50000 },
                new Employee { Id = 2, Name = "Jane Smith", Salary = 60000 },
                new Employee { Id = 3, Name = "Bob Johnson", Salary = 55000 }
        };  

        
        Program program = new Program();

        decimal ss(int d)
        {
            return 20-d;
        }
        decimal ss2(int d)
        {
            return 30-d;
        }
        ;

        program.Report( 20,ss);
        program.Report(30, ss2);
        program.Report(30,  ( d)=> { return 20 - d; });

    }
}