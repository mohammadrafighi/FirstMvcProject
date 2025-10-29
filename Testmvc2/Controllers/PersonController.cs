using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Testmvc2.Models;

namespace Testmvc2.Controllers
{
    public class PersonController : Controller
    {
        private static List<Person> Persons = new List<Person>();
        //private static int nextid = 1;
        public IActionResult Index()
        {
            return View(Persons);
        }
       public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Person person)
        {
            
            Persons.Add(person);
            for(int i = 0; i < Persons.Count; i++)
            {
                Persons[i].Id = i + 1;
            }
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var person = Persons.FirstOrDefault(p => p.Id == id);
            return View(person);
        }
        [HttpPost]
        public IActionResult Edit(Person person)
        {
            var Past = Persons.FirstOrDefault(p => p.Id == person.Id);
            if (Past != null)
            {
                Past.FirstName = person.FirstName;
                Past.LastName = person.LastName;
            }
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var person = Persons.FirstOrDefault(p => p.Id == id);
            return View(person);
        }
        [HttpPost]
        public IActionResult DeleteDo(int id)
        {
            var person = Persons.FirstOrDefault(p => p.Id == id);
            if (person != null)
            {
                Persons.Remove(person);
            }
            for(int i = 0; i < Persons.Count; i++)
            {
                Persons[i].Id = i + 1;
            }
            return RedirectToAction("Index");
        }
    }
}