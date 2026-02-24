

using System.Runtime.CompilerServices;

namespace OOPs
{
    class Program
    {
        public static void Main(string[] args)
        {
            Student lobjStudent = new Student();
            //lobjStudent.PrintValues();
            //Console.WriteLine();

            //Student lobjStudent2 = new Student("Shriram",1,"Shriram.kulkarni@gamail.com","7620230899");
            //lobjStudent2.PrintValues();

          //  TestGC();
            Console.WriteLine(Test.sintObjectCount);
        


        //GC class
            //for (int i = 0; i < 50000; i++)
            //{

            //    Student lobjStudent = new Student();
            //    lobjStudent.PrintValues();
            //    Console.WriteLine();

            //    Student lobjStudent2 = new Student("1", 1, "Shriram.kulkarni@gamail.com", "1");
            //    lobjStudent2.PrintValues();
            //    if (i % 1000 == 0)
            //    {
            //        GC.Collect();
            //    }
            //}



            // Operation1(lobjStudent);





        }
        //static class
        private static void TestGC()
        {
            for (int i = 0; i < 2000000; i++)
            {
                Test lobj = new Test();

                if (i % 1000 == 0)
                {
                    GC.Collect();
                }

            }

        }

        public static void Operation1( Student aobjStudent)
        {
            aobjStudent.istrName = "A New value";
            aobjStudent.istrEmail = "shriram.kulkarni@gmail.com";
        }
    }
}




