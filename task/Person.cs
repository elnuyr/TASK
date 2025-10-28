using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace PracticeClass
{
    internal class Person
    {
        public string FullName { get; set; }
        public byte Age { get; set; }

        public string Country { get; set; }

        public float Height { get; set; }

        public float Weight { get; set; }

        public string Email { get; set; }


        public void PrintInfo(Person person)
        {
            Console.WriteLine($"FullName:{person.FullName}\n Age:{person.Age}\n Country:{person.Country}\n " +
            $"Height:{person.Height}\n Weight:{person.Weight}\n Email:{person.Email}");
        }
        public void HeightInfo(Person person)
        {
            if (person.Height < 150)
            {
                Console.WriteLine("Short");
            }
            else if (person.Height >= 150 && person.Height <= 170)
            {
                Console.WriteLine("Average");
            }
            else
            {
                Console.WriteLine("Tall");
            }
        }
        public float AvarageWeight(Person[] persons)
        {
            float totalWeight = 0;
            foreach (var person in persons)
            {
                totalWeight += person.Weight;
            }
            return totalWeight / persons.Length;
        }


    }
}






//        public void Create(Person person)
//        {
//            Console.WriteLine("Please enter FullName: ");
//            string fullName = Console.ReadLine();
//            while (string.IsNullOrWhiteSpace(fullName) || !Regex.IsMatch(fullName, @"^[\p{L}\p{M}' \.\-]+$"))
//            {
//                Console.WriteLine("Wrong format");
//                fullName = Console.ReadLine();
//            }
//            while (true)
//            {
//                Console.WriteLine("Please enter person Age: ");
//                string ageInput = Console.ReadLine();
//                if (byte.TryParse(ageInput, out byte age) && age > 18 && age < 65)
//                {
//                    person.Age = age;
//                    break;
//                }

//                else
//                {
//                    Console.WriteLine("Age format wrong:");
//                }
//            }

//            Console.WriteLine("Please enter person Country: ");
//            string country = Console.ReadLine();
//            Console.WriteLine("Please enter person Height: ");
//            float height = float.Parse(Console.ReadLine());
//            Console.WriteLine("Please enter person Weight: ");
//            float weight = float.Parse(Console.ReadLine());
//            Console.WriteLine("Please enter person Email: ");
//            string email = Console.ReadLine();

//            person.FullName = fullName;
//            person.Country = country;
//            person.Height = height;
//            person.Weight = weight;
//            person.Email = email;
//            Console.WriteLine("Created successfully");
//        }






//}
