using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPs
{
    internal class Student
    {
        //-Static cunstructor < summary >
        //Static cunstrutor will be called only ones in life time 
        //when creatting the 1st instance of class ie. object 
        // we can not call static cunstrutor explecitly 
        // used TO initialise static members of class 
        // static cunst madhun static members only access > static method can only access static mrthod
        // non static methods can access static as well as non static members 
        //  < /summary >

        // Static class
        //

        public string istrName;
        public int iintID;
        public string istrEmail;
        public string istrMoblieNumber;

        public Student()
        {
            Console.WriteLine("Default");
            istrEmail = "1";
        }

        static Student()
        {
            Console.WriteLine("This is static cunstructor ............");
        }

        public Student(string astrName, int aintID, string astrEmail, string astrMoblieNumber)
        {
            istrName = astrName;
            iintID = aintID;
            istrEmail = astrEmail;
            istrMoblieNumber = astrMoblieNumber;

            Console.WriteLine("Parameterized");
        }

        ~Student()
        {
            Console.WriteLine("Destructor Called");
        }

        //public void SetValues(string astrName,int aintID,string astrEmail,string astrMoblieNumber)
        //{
        //    istrName = astrName;
        //    iintID = aintID;
        //    istrEmail = astrEmail;
        //    istrMoblieNumber = astrMoblieNumber;
        //}



        public void PrintValues()
        {
            Console.WriteLine("ID: " + iintID);
            Console.WriteLine("Name: " + istrName);
            Console.WriteLine("Email: " + istrEmail);
            Console.WriteLine("Mobile: " + istrMoblieNumber);
        }


        // non static methods can access static as well as non static members 
    }


    class Test
    {
        public static int sintObjectCount;

        public Test()
        {
            sintObjectCount++;
        }

        ~Test()
        {
            sintObjectCount--;
        }
    }
}
