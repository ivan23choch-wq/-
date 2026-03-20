using System;
using System.ComponentModel.Design;
using System.Net;
using System.Web.WebPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Web;
using Microsoft.AspNetCore;

namespace Zoo
{
    class Animal
    {
        
        //планы на все приложение: сделать зпоминающую выбор консоль,сделать запоминание выбора
        //сделать так по всему приложению
        //уменьшить количество if-ов и сделать рефаткоринг кода в конце разработки,а пока сделать основу в виде консол.ридлайн и тому подобное

        public string Name { get; set; }
        public int Id { get; set; }
        
    }

    class MenuHelper
    {
        public string A { get; set; } 
    }
    class Program
    {
        //work with this down writed methodes
        static int AddAnimal()
        {
            var listAnimal  = new List<Animal>();
            Console.WriteLine("Какое животное вы хотите добавить?");
            Console.WriteLine(" 1.Лев");
            Console.WriteLine(" 2.Слон");
            Console.WriteLine(" 3.Жираф");
            Console.WriteLine(" 4.Акулка");
            Console.WriteLine(" 5.Назад");
            string choice = Console.ReadLine();
            Console.WriteLine();
            while (choice == "1" || choice == "2" || choice == "3" || choice == "4" || choice =="5")
            {
                Console.WriteLine("Какое животное вы хотите добавить?");
                Console.WriteLine(" 1.Лев");
                Console.WriteLine(" 2.Слон");
                Console.WriteLine(" 3.Жираф");
                Console.WriteLine(" 4.Акулка");
                Console.WriteLine(" 5.Назад");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Теперь лев в вашем зоопраке");
                        listAnimal.Append(Lion);
                        break;
                    case "2":
                        Console.WriteLine("НАШ СЛОНЯРА теперь в зоопарке");
                        break;
                    case "3":
                        Console.WriteLine("Жирафик добавлен");
                        break;
                    case "4":
                        Console.WriteLine("Акулка");
                        break;
                    case "5":
                        MainMenuChoice();
                        break;
                }
            }

            //var listAnimal = new List<Animal>();
            return int.Parse(choice);
        }

        static void DeleteAnimal()
        {
            
            Console.WriteLine("Какое животное вы хотите удалить?");
            Console.WriteLine(" 1.Лев");
            Console.WriteLine(" 2.Слон");
            Console.WriteLine(" 3.Жираф");
            Console.WriteLine(" 4.Акулка");
            Console.WriteLine(" 5.Назад");
            var choiceToDeleteAnimal = int.Parse(Console.ReadLine());
            var deletAnimal = Console.ReadLine();
            deletAnimal.Remove(choiceToDeleteAnimal);
            var list = new List<Animal>();
            list.Remove(list.Last());
            Console.WriteLine(" Животное удалено ");
            if (choiceToDeleteAnimal > 5) throw new Exception();
            else if (choiceToDeleteAnimal == 5)
            {
                MainMenuChoice();
            }

        }

        static void FeedAnimal()
        {
            //do the feed class and work with this
            
        }

        static void PatAnimal()
        {
            //do this method
            Console.WriteLine("Какое животное вы хотите погладить?");
            Console.WriteLine(" 1.Лев");
            Console.WriteLine(" 2.Слон");
            Console.WriteLine(" 3.Жираф");
            Console.WriteLine(" 4.Акулка");
            Console.WriteLine(" 5.Назад");
            var choiceToPatAnimal = int.Parse(Console.ReadLine());
            if(choiceToPatAnimal > 5) throw new Exception();
            else if (choiceToPatAnimal == 5)
            {
                MainMenuChoice();
            }
        }
        static int MainMenuChoice()
        {
            Console.Clear();
            Console.WriteLine("------Добро пожаловать в зоопарк------");
            Console.WriteLine(" 1. Добавить животное");
            Console.WriteLine(" 2. Покормить животное");
            Console.WriteLine(" 3. Погладить животное");
            Console.WriteLine(" 4. Удалить животное");
            string choice = Console.ReadLine();
            Console.WriteLine();
            while (choice == "1" || choice == "2" || choice == "3" || choice == "4")
            {
                Console.WriteLine("------Добро пожаловать в зоопарк------");
                Console.WriteLine(" 1. Добавить животное");
                Console.WriteLine(" 2. Покормить животное");
                Console.WriteLine(" 3. Погладить животное");
                Console.WriteLine(" 4. Удалить животное");
                choice = Console.ReadLine();
            }
                
            return int.Parse(choice);
        }
        static void Main()
        {
            MainMenuChoice();
            string mainMenuchoice = Console.ReadLine();
            switch (mainMenuchoice)
            {
                case "1":
                    AddAnimal();
                    break;
                case "2":
                    FeedAnimal();
                    break;
                case "3":
                    PatAnimal();
                    break;
                case "4":
                    DeleteAnimal(); 
                    break;
            }
            //Console.WriteLine("------Добро пожаловать в зоопарк------");
            //Console.WriteLine(" 1. Добавить животное");
            //Console.WriteLine(" 2. Покормить животное");
            //Console.WriteLine(" 3. Погладить животное");
            //Console.WriteLine(" 4. Удалить животное");


        }
    }

    [ApiController]
    [Route("api/[controller]")]
    class ApiController : ControllerBase
    {
         public static List<Animal> Animals = new()
        {
            new Animal(),
            new Animal(),
            new Animal(),
            new Animal()
        };

        [HttpGet]
        public ActionResult<IEnumerable<Animal>> GetAnimals()
        {
            return Ok(Animals);
        }

        [HttpGet("{id}")]
        public ActionResult<Animal> GetAnimalById(int id)
        {

            var animal = Animals.FirstOrDefault(t => t.Id == id);
            if (animal == null)
            {
                return NotFound();
            }

            return Ok(animal);
        }

        [HttpPost]
        public ActionResult<Animal> CreateAnimal(Animal animal)
        {
            animal.Id = Animals.Count + 1;
            Animals.Add(animal);
            return CreatedAtAction(nameof(GetAnimals), new { id = animal.Id });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Animal updateAnimal)
        {
            var animal = Animals.FirstOrDefault(t => t.Id == id);
            if(animal == null)
                return NotFound();
            animal.Name = updateAnimal.Name;
            animal.Name = updateAnimal.Name;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var animal = Animals.FirstOrDefault(t => t.Id == t.Id);
            if(animal==null)
                return NotFound();

            Animals.Remove(animal);
            return NoContent();
        }

    }
}