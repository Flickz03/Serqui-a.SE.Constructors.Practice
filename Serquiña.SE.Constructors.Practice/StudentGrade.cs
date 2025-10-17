using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Serquiña.SE.Constructors.Practice
{
    internal class StudentGrade
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string School { get; private set; }
        public int Year { get; set; }
    
        private double finalGrade; //encapsulation
        private List<double> scores;
        public StudentGrade(int studentId, string name, string school, int year)
        {
            this.StudentId = studentId;
            this.Name = name;
            this.School = school;
            this.Year = year;
            scores = new List<double>();
            finalGrade = 60;

        }
        public void AddScore(double score)
        {
            if (score > 100)
            {
                Console.WriteLine("Taas ah, Nahack mo system no?");
            }
            else
            {
                scores.Add(score);
            }
            }

        public List<double> GetScores()
        {
            return scores;
        }

    }
}