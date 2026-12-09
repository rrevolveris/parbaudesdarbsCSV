using System.IO;

string path = Path.Combine(AppContext.BaseDirectory, "employees.csv");

string[] lines = File.ReadAllLines(path);

List<string> names = new List<string>();
List<string> departments = new List<string>();
List<int> salaries = new List<int>();


for (int i = 1; i < lines.Length; i++)
{
    string[] parts = lines[i].Split(',');
    names.Add(parts[0]);
    departments.Add(parts[1]);
    salaries.Add(int.Parse(parts[2]));
}

int total = 0;
int highestSalary = 0;
string highestName = "";
Dictionary<string, int> departmentTotals =
    new Dictionary<string, int>();


for (int i = 0; i < names.Count; i++)
{
    Console.WriteLine(names[i] + " works in " + departments[i] +
        " and earns " + salaries[i] + ".");

    total += salaries[i];

    if (salaries[i] > highestSalary)
    {
        highestSalary = salaries[i];
        highestName = names[i];
    }

    if (departmentTotals.ContainsKey(departments[i]))
        departmentTotals[departments[i]] += salaries[i];
    else
        departmentTotals.Add(departments[i], salaries[i]);
}

double average = (double)total / salaries.Count;
Console.WriteLine("\nAverage salary: " + average.ToString("F2"));
Console.WriteLine("Highest paid employee: " + highestName);

Console.WriteLine("\nDepartment totals:");
foreach (var department in departmentTotals)
{
    Console.WriteLine(department.Key + ": " + department.Value);
}


List<string> result = new List<string>();
result.Add("Name,Department,Salary");

for (int i = 0; i < names.Count; i++)
{
    if (salaries[i] > average)
    {
        result.Add(names[i] + "," + departments[i] + "," + salaries[i]);
    }
}

File.WriteAllLines("above_average.csv", result);


