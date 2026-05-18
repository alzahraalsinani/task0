namespace project01
{
    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> stds = new List<Student>()
            {
                new Student { Name = "alzahra", Age = 32 },
                new Student { Name = "mosa", Age = 27 },
                new Student { Name = "reem", Age = 50 },
                new Student { Name = "fisal", Age = 90 },
                new Student { Name = "kalied", Age = 100 }
            };

            var result0 = stds.Where(hamada => hamada.Age > 75);

            var result1 = stds.Select(x => x.Name).Count();

            var result2 = stds.Where(x => x.Age > 50).Select(sameh => sameh.Age).OrderBy(h => h);

            var result3 = stds.OrderBy(s => s.Age);

            var result4 = stds.OrderByDescending(s => s.Age);

            Console.WriteLine(result1);

            foreach (var item in result3)
            {
                Console.WriteLine(item);
            }
        }
    }
}