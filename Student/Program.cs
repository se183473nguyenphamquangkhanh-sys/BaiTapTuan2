using HocSinh;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;


List<Student> students = new List<Student>();

students.Add(new Student { Id = 1, Name = "An", Age = 18 });
students.Add(new Student { Id = 2, Name = "Bình", Age = 19 });
students.Add(new Student { Id = 3, Name = "Chi", Age = 18 });
students.Add(new Student { Id = 4, Name = "Dũng", Age = 20 });
students.Add(new Student { Id = 5, Name = "Hà", Age = 19 });

//Câu a:
var CauA = students.Select(student =>
    $"Mã số: {student.Id}, Tên: {student.Name}, Tuổi: {student.Age}");

foreach (string line in CauA)
{
    Console.WriteLine(line);
}
Console.WriteLine();

//Câu b
var CauB = students.Where(student => student.Age >= 15 && student.Age <= 18);

foreach (Student student in CauB)
{
    Console.WriteLine($"Mã số: {student.Id}, Tên: {student.Name}, Tuổi: {student.Age}");
}
Console.WriteLine();

//Câu c
var CauC = students.Where(student => student.Name.StartsWith("A"));

foreach (Student student in CauC)
{
    Console.WriteLine($"Mã số: {student.Id}, Tên: {student.Name}, Tuổi: {student.Age}");
}
Console.WriteLine();

//Câu d
int CauD = students.Sum(student => student.Age);

Console.WriteLine($"Tổng tuổi: {CauD}");
Console.WriteLine();

//Câu e
Student CauE = students.OrderByDescending(student => student.Age).First();

Console.WriteLine($"Mã số: {CauE.Id}, Tên: {CauE.Name}, Tuổi: {CauE.Age}");
Console.WriteLine();

//Câu f
var CauF = students.OrderBy(student => student.Age);

foreach (Student student in CauF)
{
    Console.WriteLine($"Mã số: {student.Id}, Tên: {student.Name}, Tuổi: {student.Age}");
}


