// See https://aka.ms/new-console-template for more information

using DesignPattern.Structural.Decorator;
using DesignPattern.Structural.Decorator.DecoratedRepository;
using DesignPattern.Structural.Decorator.Objects;
using DesignPattern.Structural.Decorator.Repository;

var personRepository = new PersonRepository();
personRepository.Add(new Person("Rodrigo", "Silva"));
personRepository.Add(new Person("Emily", "May"));

var persons = personRepository.Get();
foreach (var person in persons)
    Console.WriteLine(person.ToString());

Console.WriteLine("-------------------------");

var personCacheableRepository = new PersonCacheableRepository();
personCacheableRepository.Add(new Person("Rodrigo", "Silva"));
personCacheableRepository.Add(new Person("Emily", "May"));

var personsCached = personRepository.Get();
foreach (var person in personsCached)
    Console.WriteLine(person.ToString());