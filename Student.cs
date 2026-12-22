using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace oop_session01
{
    internal class Student : Person
    {
        private string _name;
        public Student(int age, string name)
        {
            this._name = name;
            this.age = age;
        }
        public int age
        {
            get { return age; }
            init { age = value; }
        }

    }
}
