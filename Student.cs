

public class Student
{
    public string Name;
    public int GradeLevel;
    public int []  TestScores ;
    public string GetName()
    {
        return  Name;
    }
    public double Getaverage()
    {
        int sum =0;
        for (int i=0; i<= TestScores.Length; i++)
        {
            sum+=i;
        }
         return sum/TestScores.Length;
    }
    public int GetGrade()
    {
        return GradeLevel;
    }

}
