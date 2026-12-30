string studentName = "Kavitha";
int mark1 = 80;
int mark2 = 75;
int mark3 = 90;

int total = mark1 + mark2 + mark3;

double average = (double)total / 3;

Console.WriteLine("Student Name: " + studentName);
Console.WriteLine("Total Marks: " + total);
Console.WriteLine("Average Marks: " + average);

if (average >= 50)
{
    Console.WriteLine("Result: Pass");
}
else
{
    Console.WriteLine("Result: Fail");
}
