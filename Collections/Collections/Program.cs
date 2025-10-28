using Collections.Models;
using System.Collections;

namespace Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region List
            //List<int> nums = new();
            //nums.Add(1);
            //nums.Add(2);
            //nums.Add(3);

            //for (int i = 0; i < nums.Count; i++)
            //{
            //    Console.WriteLine(nums[i]);
            //}

            //List<string> names = new();
            //names.Add("Askin");
            //names.Add("MirRauf");
            //names.Add("Mail");

            //foreach (var item in names)
            //{
            //    Console.WriteLine("Name {0}", item);
            //}

            //List<Person> people = new();

            //Person person1 = new Person();
            //person1.Id = 1;
            //person1.Name = "Mikayil";
            //person1.Surname = "Melikov";
            //person1.Email = "melikovm@gmail.com";

            //Console.WriteLine(person1);

            //Person person2 = new()
            //{
            //    Id = 2,
            //    Name = "Cefer",
            //    Surname = "Ilqarov",
            //    Email = "Ilqarov@gmail.com"
            //};

            //Console.WriteLine(person2.Id);

            //people.Add(new Person { Id = 1, Name = "Elnar", Surname = "Mecidov", Email = "elnar23@gmail.com" });
            //people.Add(new Person { Id = 2, Name = "Mail", Surname = "Mansurov", Email = "mmansurov@gmail.ocm" });
            //people.Add(new Person { Id = 3, Name = "Arif", Surname = "Kazimov", Email = "arif19002002@gmail.ocm" });

            //GetAllPeople(people);

            //foreach (var item in people)
            //{
            //    Console.WriteLine("Name: {0}, Surname: {1}, Email: {2}", item.Name, item.Surname, item.Email);

            //}

            //Person person = GetPersonByName(people, "Mail");
            //Console.WriteLine(person.Name);
            #endregion

            #region Hashtable
            //Hashtable hashtable = new();

            //hashtable.Add(1, "Mahmud");
            //hashtable.Add(2, "Nail");
            //hashtable.Add(3, "Hikmet");

            //foreach (DictionaryEntry item in nums)
            //{
            //    Console.WriteLine($"Key: {item.Key}", $"Value{item.Value}");                
            //}
            #endregion

            #region SortedList
            //SortedList sortedList = new();
            //sortedList.Add("SuperAdmin", "Mahmud");
            //sortedList.Add("Admin", "Mail");
            //sortedList.Add("UlrtaSuperAdmin", "Huseyin");

            //foreach (DictionaryEntry item in sortedList)
            //{
            //    Console.WriteLine($"Key: {item.Key}", $"Value: {item.Value} ");
            //}

            //SortedList<int, string> sortedList = new();

            //sortedList.Add(1, "salam");
            //sortedList.Add(2, "sagol");

            //foreach (var item in sortedList)
            //{
            //    Console.WriteLine($"Key: {item.Key}", $"Value: {item.Value} ");
            //}
            #endregion

            #region HashSet
            //HashSet<string> hashSet = new();

            //hashSet.Add("APA101");
            //hashSet.Add("P130");

            //foreach (var item in hashSet)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine(hashSet.Count);

            #endregion



        }

        #region List
        public static void GetAllPeople(List<Person> students) 
        {
             foreach (var item in students)
             {
                 Console.WriteLine("Name: {0}, Surname: {1}, Email: {2}", item.Name, item.Surname, item.Email);
             }
        }

        public static Person GetPersonByName(List<Person> teachers, string name)
        {
            Person person = teachers.Find(m => m.Name == name);
            return person;
        }
        #endregion
    }

    
}
