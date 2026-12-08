//Mohammad Mosivand
//Dar in tamrin shomareh rooz va mah dariaft mishavad
//Va nam roz hafteh be karbar namaiesh dade mishavad
Console.Clear();
Console.Write("Day: ");
var day = Convert.ToInt32(Console.ReadLine());
Console.Write("Month: ");
var month = Convert.ToInt32(Console.ReadLine());
var tahlil = (day + 7) % 7;
if (day <= 0 || month <= 0)
    System.Console.WriteLine("Error");
if(month>12)
    System.Console.WriteLine("Error");    
if (month == 1 || month == 12)
{
    if (month == 12 && day > 29)
        System.Console.WriteLine("Error");
    else if (month == 1 && day > 31)
        System.Console.WriteLine("Error");
    else if (tahlil == 1)
        System.Console.WriteLine("Wednesday");
    else if (tahlil == 2)
        System.Console.WriteLine("Thursday");
    else if (tahlil == 3)
        System.Console.WriteLine("Friday");
    else if (tahlil == 4)
        System.Console.WriteLine("Saturday");
    else if (tahlil == 5)
        System.Console.WriteLine("Sunday");
    else if (tahlil == 6)
        System.Console.WriteLine("Monday");
    else if (tahlil == 0)
        System.Console.WriteLine("Tuesday");
}
if (month == 2 || month == 10)
{
    if (month == 10 && day > 30)
        System.Console.WriteLine("Error");
    else if (month == 2 && day > 31)
        System.Console.WriteLine("Error");    
    else if (tahlil == 1)
        System.Console.WriteLine("Saturday");
    else if (tahlil == 2)
        System.Console.WriteLine("Sunday");
    else if (tahlil == 3)
        System.Console.WriteLine("Monday");
    else if (tahlil == 4)
        System.Console.WriteLine("Tuesday");
    else if (tahlil == 5)
        System.Console.WriteLine("Wednesday");
    else if (tahlil == 6)
        System.Console.WriteLine("Thursday");
    else if (tahlil == 0)
        System.Console.WriteLine("Friday");
}
if (month == 3 || month == 6 || month == 8)
{
    if (month == 8 && day > 30)
        System.Console.WriteLine("Error");
    else if (month == 3 && day > 31)
        System.Console.WriteLine("Error");
    if (month == 6 && day > 31)
        System.Console.WriteLine("Error");       
    else if (tahlil == 1)
        System.Console.WriteLine("Tuesday");
    else if (tahlil == 2)
        System.Console.WriteLine("Wednesday");
    else if (tahlil == 3)
        System.Console.WriteLine("Thursday");
    else if (tahlil == 4)
        System.Console.WriteLine("Friday");
    else if (tahlil == 5)
        System.Console.WriteLine("Saturday");
    else if (tahlil == 6)
        System.Console.WriteLine("Sunday");
    else if (tahlil == 0)
        System.Console.WriteLine("Monday");
}
if (month == 4)
{
    if (month == 4 && day > 31)
        System.Console.WriteLine("Error");
    else if (tahlil == 1)
        System.Console.WriteLine("Friday");
    else if (tahlil == 2)
        System.Console.WriteLine("Saturday");
    else if (tahlil == 3)
        System.Console.WriteLine("Sunday");
    else if (tahlil == 4)
        System.Console.WriteLine("Monday");
    else if (tahlil == 5)
        System.Console.WriteLine("Tuesday");
    else if (tahlil == 6)
        System.Console.WriteLine("Wednesday");
    else if (tahlil == 0)
        System.Console.WriteLine("Thursday");
}
if (month == 5 || month == 11)
{
    if (month == 11 && day > 30)
        System.Console.WriteLine("Error");
    else if (month == 5 && day > 31)
        System.Console.WriteLine("Error");    
    else if (tahlil == 1)
        System.Console.WriteLine("Monday");
    else if (tahlil == 2)
        System.Console.WriteLine("Tuesday");
    else if (tahlil == 3)
        System.Console.WriteLine("Wednesday");
    else if (tahlil == 4)
        System.Console.WriteLine("Thursday");
    else if (tahlil == 5)
        System.Console.WriteLine("Friday");
    else if (tahlil == 6)
        System.Console.WriteLine("Satutday");
    else if (tahlil == 0)
        System.Console.WriteLine("Sunday");
}
if (month == 7)
{   
    if (month==7 && day > 30)
        System.Console.WriteLine("Error");
    else if (tahlil == 1)
        System.Console.WriteLine("Sunday");
    else if (tahlil == 2)
        System.Console.WriteLine("Monday");
    else if (tahlil == 3)
        System.Console.WriteLine("Tuesday");
    else if (tahlil == 4)
        System.Console.WriteLine("wednesday");
    else if (tahlil == 5)
        System.Console.WriteLine("Friday");
    else if (tahlil == 6)
        System.Console.WriteLine("Thursday");
    else if (tahlil == 0)
        System.Console.WriteLine("Saturday");
}
if (month == 9)
{   
    if (month==9 && day > 30)
        System.Console.WriteLine("Error");
    else if (tahlil == 1)
        System.Console.WriteLine("Thursday");
    else if (tahlil == 2)
        System.Console.WriteLine("Friday");
    else if (tahlil == 3)
        System.Console.WriteLine("Saturday");
    else if (tahlil == 4)
        System.Console.WriteLine("Sunday");
    else if (tahlil == 5)
        System.Console.WriteLine("Monday");
    else if (tahlil == 6)
        System.Console.WriteLine("Tuesday");
    else if (tahlil == 0)
        System.Console.WriteLine("Wednesday");
        
}
