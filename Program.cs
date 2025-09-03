using System.ComponentModel.Design;
using System.Diagnostics.Metrics;
using System.IO;
using System.Runtime.Serialization.Json;

//*1.Write a console application to create a text file and save your basic details like name, age, address ( use dummy data).
//Read the details from same file and print on console.


while (true)
{


    Console.WriteLine("Enter User iD");
    string userID = Console.ReadLine();
    Console.WriteLine("Enter your firstName:");
    string Fname = Console.ReadLine();
    Console.WriteLine("Enter Last Name");
    string Lname = Console.ReadLine();
    Console.WriteLine("Enter your age:");
    string age = Console.ReadLine();
    Console.WriteLine("Enter your address:");
    string address = Console.ReadLine();
    string filePath = @"C:\Users\brend\OneDrive\Documents\Dummy data.txt";



    //try and see if file exists, if not create it. if not possible , catch exception and print to console
    try
    { 
        if (!File.Exists(filePath))
        {
            using (FileStream fs = File.Create(filePath))
            {
                // File created
            }
        }
    }

    catch (Exception ex)
    {
        Console.WriteLine($"Error creating file: {ex.Message}");
        continue;
    }

    // Write details to file
    using (StreamWriter writer = new StreamWriter(filePath))
    {
        writer.WriteLine($"UserId: {userID}");
        writer.WriteLine($"First Name: {Fname}");
        writer.WriteLine($"Last Name: {Lname}");
        writer.WriteLine($"Age: {age}");
        writer.WriteLine($"Address: {address}");
    }


    Console.WriteLine("\nDetails saved to C:\\Users\\brend\\OneDrive\\Documents\\Dummy data.txt\n");
    // Read details from file and print to console


    Console.WriteLine("Would you like to append?");
    //prompt to append

    string response3 = Console.ReadLine();
    if ((response3?.ToLower() == "yes"))
    {
        using (StreamWriter sw = File.AppendText(filePath))
        {
            sw.WriteLine("This");
            sw.WriteLine("is Extra");
            sw.WriteLine("Text");
        }
    }
    //prompt to read details
    Console.WriteLine("\nDo you want to read the details? (yes/no)");
    string response = Console.ReadLine();

    
    // if response is yes continue to read file and print to console otherwise continue to next iteration of while loop.
    if (response?.ToLower() == "yes")
    {

        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;
            Console.WriteLine("Reading details from file:");
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }

         Console.WriteLine("\nDo you want to enter details again? (yes/no)");
        string response2 = Console.ReadLine();
        if (response2?.ToLower() != "yes")
        {
            break;
        }
        
    }
}