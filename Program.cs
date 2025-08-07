using System;
using ClassLibrary_Sec_D_6_8_25;
namespace AM_SEC_D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Class1 c1 = new Class1();
            c1.Pub_Id = 10;
            Console.WriteLine("Hello World!"+c1.Pub_Id);
            Console.ReadLine();
        }
    }

    class Student : Class1
    {
        public void GetData()
        {
            Class2 c2 = new Class2();
            c2.Pub_Id = 10;
            
            Class1 class1 = new Class1();
            class1.Pub_Id = 10;
            Student student = new Student();
            student.Pub_Id = 10;
            student.ProInte_Id = 10;
            student.Pro_Id = 10;
        }

    }
}
