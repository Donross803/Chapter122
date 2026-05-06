using System;

namespace WinFormsApp2
{
    public class GradeCalculator
    {
        public string StudentName { get; set; }
        public int[] Grades { get; set; }

        private void EnsureHasGrades()
        {
            if (Grades == null || Grades.Length == 0)
                throw new InvalidOperationException("No grades provided.");
        }

        public double CalculateAverage()
        {
            EnsureHasGrades();

            int total = 0;

            foreach (int grade in Grades)
            {
                total += grade;
            }

            return (double)total / Grades.Length;
        }

        public string GetLetterGrade()
        {
            double average = CalculateAverage();

            if (average >= 90)
                return "A";
            else if (average >= 80)
                return "B";
            else if (average >= 70)
                return "C";
            else if (average >= 60)
                return "D";
            else
                return "F";
        }

        public int GetHighestGrade()
        {
            EnsureHasGrades();

            int highest = Grades[0];

            foreach (int grade in Grades)
            {
                if (grade > highest)
                    highest = grade;
            }

            return highest;
        }

        public int GetLowestGrade()
        {
            EnsureHasGrades();

            int lowest = Grades[0];

            foreach (int grade in Grades)
            {
                if (grade < lowest)
                    lowest = grade;
            }

            return lowest;
        }

        public bool IsPassingGrade()
        {
            return CalculateAverage() >= 70;
        }

        public int CountGradesBetween(int min, int max)
        {
            EnsureHasGrades();

            int count = 0;

            foreach (int grade in Grades)
            {
                if (grade >= min && grade <= max)
                    count++;
            }

            return count;
        }

        public void DisplayGradeReport()
        {
            EnsureHasGrades();

            Console.WriteLine("===== GRADE REPORT =====");
            Console.WriteLine();

            Console.WriteLine($"Student: {StudentName}");
            Console.WriteLine();

            Console.Write("All Grades: ");
            foreach (int grade in Grades)
            {
                Console.Write(grade + " ");
            }

            Console.WriteLine();
            Console.WriteLine();

            double average = CalculateAverage();
            int highest = GetHighestGrade();
            int lowest = GetLowestGrade();

            Console.WriteLine($"Average Grade: {average:F2}");
            Console.WriteLine($"Letter Grade: {GetLetterGrade()}");
            Console.WriteLine($"Highest Grade: {highest}");
            Console.WriteLine($"Lowest Grade: {lowest}");

            Console.WriteLine();

            int aboveAverage = 0;
            int belowAverage = 0;

            foreach (int grade in Grades)
            {
                if (grade > average)
                    aboveAverage++;
                else if (grade < average)
                    belowAverage++;
            }

            int range = highest - lowest;

            Console.WriteLine("Statistics:");
            Console.WriteLine($"Grades Above Average: {aboveAverage}");
            Console.WriteLine($"Grades Below Average: {belowAverage}");
            Console.WriteLine($"Grade Range: {range} points");
            Console.WriteLine($"Passing Grade: {IsPassingGrade()}");
            Console.WriteLine($"Grades Between 80 and 100: {CountGradesBetween(80, 100)}");

            Console.WriteLine();
            Console.WriteLine();
        }
    }
}
