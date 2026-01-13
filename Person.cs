
public class Person
{public string Firstname{get; set;}
public string Lastname{get;set;}
public int Age{get;set;}
public string Address{get;set;}
public string GetFullName()
    {
        return Firstname ;
        return Lastname;
    } 
public int GetBirthYear()
    {int year=2026;
        return year-Age;
        
    }
}
