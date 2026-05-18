using HelloLinq;

static List<Dog> ListDogsByPredicate(IEnumerable<Dog> dogs, Predicate<Dog> predicate)
{
    var result = new List<Dog>();
    foreach (var dog in dogs)
    {
        if (predicate(dog))
        {
            result.Add(dog);
        }
    }
    return result;
}

static string GetInput()
{
    Console.Write("Írd be a kutya nevének elejét: ");
    var result = Console.ReadLine();
    Console.Clear();
    return result;
}

string searchText;
IEnumerable<Dog> Dogs = DogRepository.Dogs.Values;

Console.WriteLine($"Átlagos életkor: {Dogs.Average(d => d.Age ?? 0)}");
Console.WriteLine(
    $"Minimum-maximum életkor: " +
    $"{Dogs.Min(d => d.Age ?? 0)} | {Dogs.Max(d => d.Age ?? 0)}");

foreach (var text in Dogs
    .Where(d => d.DateOfBirth?.Year < 2010)
    .Select(d => $"{d.Name} ({d.Age})"))
{
    Console.WriteLine(text);
}

var query = from d in Dogs
            where d.DateOfBirth?.Year < 2010
            select new
            {
                Dog = d,
                AverageSiblingAge = d.Siblings.Average(s => s.Age ?? 0)
            };
foreach (var meta in query)
{
    Console.WriteLine(
        $"{meta.Dog.Name} - {meta.AverageSiblingAge}");
}

while ((searchText = GetInput()).Length > 0)
{
    foreach (var dog in ListDogsByPredicate(Dogs, d => d.Name.StartsWith(searchText, StringComparison.OrdinalIgnoreCase)))
    {
        Console.WriteLine(dog);
    }
}
