var lines = File.ReadAllLines("input.txt")
    .Where(e => !string.IsNullOrWhiteSpace(e))
    .Select(int.Parse)
    .CountBy(id => id)
    .OrderByDescending(e => e.Value)
    .Take(3);

var res = 1;
foreach (var i in lines)
{
    res *= i.Key; 
}

Console.WriteLine(res);