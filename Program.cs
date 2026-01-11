//Set up arrays of countries, abilities, and actions
using System.Dynamic;

string[] countries = {"USA", "Canada", "Mexico", "United Kingdom", "Russia", "Japan", "China"};
string[] actions = {"work on yourself.","do Nothing.","go to WAR!"};


//-------------------------------------------------------------------------------------------------------------------------------------------------------------
//Interact with user

//Show the user a list of countries to choose to lead.
Console.WriteLine("Choose your country from the following list:");

//Loop through the array of countries.  Start c at 0, loop through the array, increment c by 1.  Loop until c is no longer less than the lenght of the array.
for (int c = 0; c < countries.Length; c++)
{
    Console.WriteLine($"{countries[c]}");
}

//Create a spacer line
Console.WriteLine();

//Prompt user to choose a country to play as, then check to see that the country is valid.
string selected = PromptAndCompareUserInputCountry();

//Create a spacer line
Console.WriteLine();

//Inform the user that their choice was received.
Console.WriteLine($"Now that you are the leader of {selected}, what will you do with your turn?");

//Loop through the array of actions.  Start c at 0, loop through the array, increment c by 1.  Loop until c is no longer less than the lenght of the array.
for (int a = 0; a < actions.Length; a++)
{
    Console.WriteLine($"{actions[a]}");
}

//Create a spacer line
Console.WriteLine();

//Prompt the user to select an action, then check to see if the action is valid.
string actionSelection = PromptAndCompareUserInputAction();

//Create a spacer line
Console.WriteLine();

//Inform the user that their choice was received.
Console.WriteLine($"You chose to {actionSelection}");

//Ready to start next turn?
Console.WriteLine("Are you ready to end your turn? Y/N");

//Set up user input to receive string
String nextTurn = Console.ReadLine();

if(string.Equals(nextTurn, "Y", StringComparison.OrdinalIgnoreCase) || string.Equals(nextTurn, "Yes", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("You chose yes.  Proceeding to next turn");
    //Set the turn number
    int turn = 2;
}






//-------------------------------------------------------------------------------------------------------------------------------------------------------------
//Input for Action validation method

//The method should accept string input
string PromptAndCompareUserInputAction()
{
    
    //Start a while loop
    while (true)
    {
       //Get the user input
       string action = Console.ReadLine();

        //Create a boolean variable for found and make it default to false
        bool found = false;

        //Loop through the actions array to determine if the user input is a valid action option within the array
        foreach (string a in actions)
        {
            //Trim the action input and change it to upper case and trim the array value and change it to upper case.  Then evaluate if they are equal
            if (action.ToUpper().Trim() == a.ToUpper().Trim())
            {
                //If it is equal change the found boolean to true and break out of the IF
                found = true;
                break;
            } 
        }

        //Evaluate the found result. If it is true, confirm the users choice and return the action to the script, then break out of the if.
        if (found)
        {
            //Inform the user that their input was received
            Console.WriteLine($"You chose {action}");
            
            //Return the value the user chose to the script and break out of the IF
            return action;
            break;
        }
        else
        {
            //If it is not true, then the users input was invalid and they will need to choose again.
            Console.WriteLine($"Please choose a valid action.");
        }
    } 
}



//The method should accept string input
string PromptAndCompareUserInputCountry()
{
    //Start a while loop
    while (true)
    {
        //Get the user input
        string userCountry = Console.ReadLine();

        //Create a boolean variable for found and make it default to false
        bool found = false;

        //Loop through the actions array to determine if the user input is a valid action option within the array
        foreach (string c in countries)
        {
            //Trim the action input and change it to upper case and trim the array value and change it to upper case.  Then evaluate if they are equal
            if (userCountry.ToUpper().Trim() == c.ToUpper().Trim())
            {
                //If it is equal change the found boolean to true and break out of the IF
                found = true;
                break;
            } 
        }

        //Evaluate the found result. If it is true, confirm the users choice and return the action to the script, then break out of the if.
        if (found)
        {
            //Inform the user that their input was received
            Console.WriteLine($"You chose {userCountry}");

            //Return the value the user chose to the script and break out of the IF
            return userCountry;
            break;
        }
        else
        {
            //If it is not true, then the users input was invalid and they will need to choose again.
            Console.WriteLine($"Please choose a valid country.");
        }
    } 
}
