using System.Text.RegularExpressions;
using DemoProject;
Student student1= new Student("Ali","Isayev", 17, 89.3);
Student student2= new Student("Nicat", "Aliyev", 18, 45.4);
Student student3 = new Student("ABU", "Al", 12, 34.5);
Student student4 = new Student("Maga", "Isa", 14, 65.3);
Group group = new DemoProject.Group();
group.Add(student1);
group.Add(student2);    
group.Add(student3);
group.Add(student4);
Console.WriteLine($"Group N: {group.N}");
foreach (var student in group.GetAllStudents())
Console.WriteLine(student1.ShowInfo);
Console.WriteLine(student2.ShowInfo);
Console.WriteLine(student1>student2 ? "Ali > Nicat" : "Nicat > Ali ");
