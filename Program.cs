Console.Write("Enter your age :");
int age = Convert.ToInt32(Console.ReadLine());

if (age <= 12)
{
    Console.WriteLine("You are a child");
}

else if(age<=18)
{
    Console.WriteLine("You are a teenager");
}

else if (age<=60)
{
    Console.WriteLine("You are an adult");
}

else
{
    Console.WriteLine("You are a senior citizen");
}
