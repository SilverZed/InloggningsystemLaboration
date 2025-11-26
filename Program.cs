// Oliver Z. WEBD25JÖN_GRU2025
//Laborationsuppgift C# 



// Arrayer att lagra användarnamn och lösenord.

using System;

string[] userName = new string[0];
string[] password = new string[0];
bool running = true;
string val = "";


Console.WriteLine("Välkommen till inloggningssidan.");

while (running)
{

    Console.WriteLine("\n Välj ett alternativ: ");
    Console.WriteLine("1. Registration");
    Console.WriteLine("2. Logga in");
    Console.WriteLine("3. Avsluta");
    Console.Write("\nAnge ditt val: ");

    val = Console.ReadLine();

    //Registrering
    if (val == "1")
    {
        Console.Write("Ange ett användarnamn: ");
        string newUser = Console.ReadLine();

        //Kontroll om det redan finns.
        bool exists = false;
        for (int i = 0; i < userName.Length; i++)
        {
            if (userName[i] == newUser)
            {
                exists = true;
            }
        }


        if (exists)
        {
            Console.WriteLine("Användarnamnet är redan taget. Försök igen med ett annat.");
        }
        else
        {
            Console.Write("Ange ett lösenord: ");
            string newPass = Console.ReadLine();


            //Addering utan listor.. Hade kanske blivit smidigare med listor.
            string[] newUsernames = new string[userName.Length + 1];
            string[] newPasswords = new string[password.Length + 1];

            for (int i = 0; i < userName.Length; i++)
            {
                newUsernames[i] = userName[i];
                newPasswords[i] = password[i];
            }

            newUsernames[userName.Length] = newUser;
            newPasswords[password.Length] = newPass;

            userName = newUsernames;
            password = newPasswords;
            Console.WriteLine("\nRegistrering lyckades!");

        }

    }
    //Inloggning
    else if (val == "2")
    {
        Console.WriteLine("\nLogga in");

        Console.Write("\nAnvändarnamn: ");
        string user = Console.ReadLine();

        Console.Write("\nLösenord: ");
        string pass = Console.ReadLine();

        bool success = false;

        for (int i = 0; i < userName.Length; i++)
        {
            if (userName[i] == user && password[i] == pass)
            {
                success = true;
            }
        }


        if (success)
        {
            Console.WriteLine("\nInloggningen lyckades! Välkommen " + user + "!");
        }
        else
        {
            Console.WriteLine("\nInloggningen misslyckades! Felaktigt användarnamn eller lösenord.");
        }
    }
    //Avslutning
    else if (val == "3")
    {
        running = false;
    }
    //Ogiltigt val
    else
    {
        Console.WriteLine("Ogiltigt val. Försök igen.");
    }

}


Console.WriteLine("Programmet Avslutas!");