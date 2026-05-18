using System;
using System.Collections.Generic;
using System.Linq;

namespace HelloLinq;

public class Dog
{
    public string Name { get; set; }

    public int Id { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public int? Age => (int?)(-DateOfBirth?.Subtract(DateTime.Now))?.TotalDays / 365;

    public override string ToString() => $"{Name,-20} ({Age,2}) [ID: {Id,3}] <{SiblingIds.Count(),2} Siblings>";

    public IEnumerable<Dog> Siblings => SiblingIds?.Select(i => DogRepository.Dogs[i]) ?? [];

    public HashSet<int> SiblingIds { private get; init; } = [];

    public void AddSibling(Dog dog)
    {
        if (dog.Id == Id)
            return;
        SiblingIds.Add(dog.Id);
        dog.SiblingIds.Add(Id);
    }

    public void RemoveSibling(Dog dog)
    {
        SiblingIds.Remove(dog.Id);
        dog.SiblingIds.Remove(Id);
    }
}
