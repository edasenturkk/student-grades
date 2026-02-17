using System.ComponentModel.Design;

namespace student_grades
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] grades = { 70, 80, 75, 85, 90, 60, 100, 92, 55, 78 };

            double average = CalculateAverage(grades);

        }

        private static double CalculateAverage(int[] grades)
        {
            if (grades==null || grades.Length == 0) {  return 0; }

            int sum = 0;
            for (int i = 0; i < grades.Length; i++ )
            {
                sum += grades[i];
            }
            return (double)sum / grades.Length;

        }
    }
}
