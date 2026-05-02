using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Educational_course
{
    public enum CourseLevel { Beginner, Intermediate, Advanced }

    public abstract class Person 
    {
        public string name { get; set; }
        public int id { get; set; }

        public Person(string name, int id)
        {
            this.name = name;
            this.id = id;
        }


        public abstract string GetDetails();

    }


    public class Student : Person /*Inheritance*/
    {
        public double Grade { get; set; }
        public CourseLevel Level { get; set; }

        public Student(string name, int id, double grade, CourseLevel level)
            : base(name, id)
        {
            Grade = grade;
            Level = level;
        }

        /*Polymorphism*/
        public override string GetDetails() 
        { 
            return $"ID: {id} | Name: {name} | Grade: {Grade} | Level: {Level}";
        }

        public string tofileformat()
        {
            return $"{id},{name},{Grade},{Level}";
        }
    }

    class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}