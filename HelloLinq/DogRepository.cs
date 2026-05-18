using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HelloLinq;

public class DogRepository
{
    private static readonly string DogRepositoryFilePath = "dogs.csv";

    private static Lazy<Dictionary<int, Dog>> _instanceHolder 
        = new(() => File.ReadAllLines(DogRepositoryFilePath).Select(Import).ToDictionary(d => d.Id));

    public static Dictionary<int, Dog> Dogs => _instanceHolder.Value;

    public static Dog Import(string text)
    {
        var tokens = text.Split(';');
        return new Dog
        {
            Name = tokens[0],
            Id = int.Parse(tokens[1]),
            DateOfBirth = DateTime.Parse(tokens[2]),
            SiblingIds = new(tokens[3].Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse))
        };
    }

    public static string Export(Dog dog)
        => string.Join(";",
            new[]
            {
                dog.Name,
                dog.Id.ToString(),
                dog.DateOfBirth?.ToString(),
                string.Join(",", dog.Siblings?.Select(s => s.Id.ToString()) ?? Enumerable.Empty<string>())
            }
            .Select(s => s.Replace(";", "|")));
}
