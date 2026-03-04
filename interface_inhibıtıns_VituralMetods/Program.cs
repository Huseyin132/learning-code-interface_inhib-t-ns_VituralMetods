using System;

namespace Interface_inhibıtıns_vituralMetods
{
    class Program
    {
        static void Main(string[] args)
        {
            #region  *****interface******
            /*
            customer customer = new customer
            {
                Id = 1,
                FirstName = "hüseyin",
                LastName = "kıybar",
                adres = "aşağı mah."
            };
            Student student = new Student
            {
                Id = 1,
                FirstName = "cemal",
                LastName = "kıybar",
                departman = "aşağı mah."
            };
            Console.WriteLine(student.departman);

            PersonManager manager = new PersonManager();
            manager.Add(student);
            manager.Add(customer);
        
            */
            #endregion


            #region ****inherıtıns ******
            /*
            Person person = new Person {firstName="hüseyin",lastName="cemal" };

            Person[] person2 = new Person[3] { new Studet {firstName="bayram" } ,new Customer { firstName="şule"},new Person { firstName="rukiye"} };
            foreach (var person1 in person2)
            {
                Console.WriteLine(person1.firstName);
            }*/
            #endregion
            #region vitural metods


            Sqlserver sqlserver = new Sqlserver();
            sqlserver.Add();

            #endregion

        }
    }
    class Database
    {
        public virtual void Add() // tanımlanan bütün classs lardan bazılarında eğer herhangi bi metot farklı şekilde kullanılmak isteniyorsa vitural olarak tanımlanır
        {
            Console.WriteLine("added by defoullt");
        }
        public void Delete()
        {

            Console.WriteLine("deleted by defoullt");
        }

    }
    class Sqlserver : Database
    {
        public override void Add()// override vitural olan metodun farklı şekilde kullanılacağını ve burada kullanılacağını belirtir (içine birşey konmak zorunda değiliz)
        {
            Console.WriteLine("deleted by sqelserver ");
            base.Add();// bu metodun databasedekini çalıştırır 
        }
    }
    class MySql : Database
    {

    }

    /*-----------------inherıtıns--------------
    class Person  // interface gibi kullanılan classa inhibitıns denir ama interfacelerden farklı olarak inhibitınslar kullanılabilir
    {
        public int İd { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }

    }
    class Studet : Person  // , customer gibi ikinci bir inhibitıns tanımlanamaz ama interfaceler tanımlanabilir
    {

    }
    class Customer:Person    // 
    {

    }
*/
    /* -----------------interfaceler------------------------
    interface Iperson
    {
        int Id { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }

    }
    interface Iperson2
    {
        
    }
    class customer : Iperson,Iperson2 // bir class a birden fazla interface implemente edilebilir
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string adres { get; set; }
    }
    class Student : Iperson   
    {
        public int Id { get; set; }
            public string FirstName { get; set; }
        public string LastName { get; set; }
        public string departman { get; set; }
    }
    class PersonManager
    {
        public void Add(Iperson person)
        {
            Console.WriteLine(person.FirstName);
        }
    }*/

}
