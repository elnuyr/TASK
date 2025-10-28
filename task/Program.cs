using PracticeClass;
using System.Diagnostics.Metrics;

//Person person = new Person();
//person.Create(person);
////         }

Person person1 = new Person
{

    FullName = "John Doe",
    Age = 30,
    Country = "USA",
    Height = 175.5f,
    Weight = 70.0f,
    Email = "ssjnsj@gmail.com"
};
Person person2 = new Person
{
    FullName = "Elnur Nesirli",
    Age = 21,
   Country = "Makasaki",
    Height = 175.5f,
    Weight = 55.0f,
   Email = "ssjnsj@gmail.com"
};
Person person3 = new Person
{
    FullName = "Elnur Nesirli",
    Age = 21,
    Country = "Makasaki",
    Height = 175.5f,
    Weight = 55.0f,
    Email = "ssjnsj@gmail.com"
    };
Person person4 = new Person
{
    FullName = "Elnur Nesirli",
    Age = 21,
    Country = "Makasaki",
    Height = 175.5f,
    Weight = 55.0f,
    Email = "ssjnsj@gmail.com"
};
Person person5 = new Person
{
    FullName = "Elnur Nesirli",
    Age = 21,
   Country = "Makasaki",
    Height = 175.5f,
    Weight = 55.0f,
   Email = "ssjnsj@gmail.com"
}
;
Person[] persons =  { person1, person2, person3, person4, person5 };
//foreach (var person in persons)
//{
//    person.PrintInfo(person);
//};
//foreach (var person in persons)
//{
//    person.HeightInfo(person);
//};
Person person = new Person();
float averageWeight = person.AvarageWeight(persons);
Console.WriteLine($"Average Weight: {averageWeight}");