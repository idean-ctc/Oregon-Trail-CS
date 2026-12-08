int occupation = 0;
Console.WriteLine("Welcome to the Oregon Trail!");
Console.WriteLine("");
Console.WriteLine("You're about to begin a great adventure, traveling the Oregon Trail across the rugged landscape of North America.");
Console.WriteLine("Your covered wagon, pulled by a team of oxen, will travel from Independene, Missouri, to the fertile Willamette Valley of the Oregon Territory--a journey of approximately 2,000 miles.");
Console.WriteLine("");
Console.WriteLine("Before you set off on the trail, register your name, the names of the other members of your wagon party, and your occupation. After that, you'll need to buy supplies and make other important decisions.");
Console.WriteLine("");
Console.WriteLine("Good Luck!");
Console.WriteLine("");
Console.WriteLine("(Press any key to continue...)");

Console.ReadKey(true);
Console.Clear();
Console.WriteLine("Your Name, Please?");
string characterOneName = Console.ReadLine();
Console.WriteLine("Name someone else, too.");
string characterTwoName = Console.ReadLine();
Console.WriteLine("Name another person, too.");
string characterThreeName = Console.ReadLine();
Console.WriteLine("Name somebody else, too.");
string characterFourName = Console.ReadLine();
Console.WriteLine("Name one more person, too.");
string characterFiveName = Console.ReadLine();
Console.Clear();
Console.WriteLine("Your occupation, please?");
Console.WriteLine("1. Banker");
Console.WriteLine("2. Blacksmith");
Console.WriteLine("3. Carpenter");
Console.WriteLine("4. Doctor");
Console.WriteLine("5. Farmer");
Console.WriteLine("6. Merchant");
Console.WriteLine("7. Saddlemaker");
Console.WriteLine("8. Teacher");
Console.WriteLine("9. Help on the different occupations.");
int occupationChoice = int.Parse(Console.ReadLine());
if (occupationChoice == 1)
{
    occupation = 1;
}
if (occupationChoice == 2)
{
    occupation = 2;
}
if (occupationChoice == 3)
{
    occupation = 3;
}
if (occupationChoice == 4)
{
    occupation = 4;
}
if (occupationChoice == 5)
{
    occupation = 5;
}
if (occupationChoice == 6)
{
    occupation = 6;
}
if (occupationChoice == 7)
{
    occupation = 7;
}
if (occupationChoice == 8)
{
    occupation = 8;
}
if (occupationChoice == 9)
{
    Console.Clear();
    Console.WriteLine("Occupation Help");
    Console.WriteLine("");
    Console.WriteLine("People from all walks of life went west to Oregon. You can pick your occupation, but each choice has its advantages and disadvantages.");
    Console.WriteLine("");
    Console.WriteLine("Banker: Starting Cash: $1600 | Special Advantages: None | Final Bonus: None");
    Console.WriteLine("Blacksmith: Starting Cash: $800 | Special Advantages: More likely to repair broken wagon parts | Final Bonus: x2");
    Console.WriteLine("Carpenter: Starting Cash: $800 | Special Advantages: More likely to repair broken wagon parts | Final Bonus: x2");
    Console.WriteLine("Doctor: Starting Cash: $800 | Special Advantages: Sick or injured people are less likely to die | Final Bonus: None");
    Console.WriteLine("Farmer: Starting Cash: $400 | Special Advantages: Oxen are less likely to get sick  and die | Final Bonus: x3");
    Console.WriteLine("Merchant: Starting Cash: $1200 | Special Advantages: None | Final Bonus: x1.5");
    Console.WriteLine("Saddlemaker: Starting Cash: $800 | Special Advantages: None | Final Bonus: x2.5");
    Console.WriteLine("Teacher: Starting Cash: $400 | Special Advantages: None | Final Bonus: x3.5");
    Console.WriteLine("Please choose an occupation from the list above (1-8):");
    occupationChoice = int.Parse(Console.ReadLine());
    if (occupationChoice == 1)
    {
        occupation = 1;
    }
    if (occupationChoice == 2)
    {
        occupation = 2;
    }
    if (occupationChoice == 3)
    {
        occupation = 3;
    }
    if (occupationChoice == 4)
    {
        occupation = 4;
    }
    if (occupationChoice == 5)
    {
        occupation = 5;
    }
    if (occupationChoice == 6)
    {
        occupation = 6;
    }
    if (occupationChoice == 7)
    {
        occupation = 7;
    }
    if (occupationChoice == 8)
    {
        occupation = 8;
    }

}
Console.Clear();
Console.WriteLine(characterOneName);
Console.WriteLine(characterTwoName);
Console.WriteLine(characterThreeName);
Console.WriteLine(characterFourName);
Console.WriteLine(characterFiveName);
Console.WriteLine(occupation);