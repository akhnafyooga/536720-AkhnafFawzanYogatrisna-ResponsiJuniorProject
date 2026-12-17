using System;

namespace _536720_AkhnafFawzanYogatrisna_ResponsiJuniorProject
{
    public abstract class Developer                       // ABSTRACTION
    {
        private string _nama;                             // ENCAPSULATION
        private int _features;
        private int _bugs;
        public string IdProject;

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (value.Trim() == "") throw new Exception("Nama tidak boleh kosong!");
                _nama = value;
            }
        }

        public int Features
        {
            get { return _features; }
            set
            {
                if (value < 0) throw new Exception("Features tidak boleh negatif!");
                _features = value;
            }
        }

        public int Bugs
        {
            get { return _bugs; }
            set
            {
                if (value < 0) throw new Exception("Bugs tidak boleh negatif!");
                _bugs = value;
            }
        }

        public abstract string Status { get; }
    }

    public class FulltimeDeveloper : Developer                         // INHERITANCE
    {
        public override string Status { get { return "Fulltime"; } }   // POLYMORPHISM
    }

    public class FreelanceDeveloper : Developer
    {
        public override string Status { get { return "Freelance"; } }
    }
}