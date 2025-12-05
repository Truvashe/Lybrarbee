using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using document;

namespace menu
{
    public class Menu
    {
        //this one to validate the option choosed
        public bool validatingOption(string option, string[] validoptions)
        {
            if (validoptions.Contains(option))
                {
                    return true;
                }
                else if (option == "")
                {
                    Console.WriteLine("\n\n\n");
                    Console.WriteLine("Your option is empty, please check you had written a valable option.");
                    Console.WriteLine("\n\n\n");
                    return false;
                }
                else
                {
                    Console.WriteLine("\n\n\n");
                    Console.WriteLine("Your option is '"+ option + "', it is not a valable option. Please Try Again.");
                    Console.WriteLine("\n\n\n");
                    return false;
                }
        }

        //this menu returns the option's number as string (from 1 to 7)
        public string MenuStart()
        {
            string option = "";
            string[] validoptions = ["1","2","3","4","5","6","7"];
            int x=1;
            while (x==1)
            {
                Console.WriteLine("Welcome to the Lybrarbee\n-Enter an option's number-");
                Console.WriteLine("1.Add document");
                Console.WriteLine("2.Display documents");
                Console.WriteLine("3.Find by keyword");
                Console.WriteLine("4.Delete by ID");
                Console.WriteLine("5.Save in file");
                Console.WriteLine("6.Load from file");
                Console.WriteLine("7.Exit");

                option = Console.ReadLine();

                if (validatingOption(option, validoptions))
                {
                    x= 0;
                }
            }
            return option;
        }

        //this menu returns a ready to add document.
        public document_abs Menuadd()
        {
            document_abs doc = null;

            string option = "";
            int x = 1;

            string title = "Default_Title";
            string autor = "Default_Autor";
            string year = "0";

            while (x == 1)
            {   
                option = "";

                Console.WriteLine("\nYou have choosed to add in a Document\nPlease enter the document's Title :");
                title = Console.ReadLine();
                Console.WriteLine("Enter document's Author: ");
                autor = Console.ReadLine();
                Console.WriteLine("Enter Document's year of creation");
                year = Console.ReadLine();

                Console.WriteLine("You have entered the following data:\n\tTitle:" + title + "\n\tAuthor:" + autor + "\n\tYear: " + year);

                
                while (option.ToLower() != "n" && option.ToLower() != "y")
                {
                    Console.WriteLine("Do you want to rewrtie these fields for correction [y/n] ?");
                    option = Console.ReadLine();

                    if (option.ToLower() == "n")
                    {
                        x = 0;
                        if (!int.TryParse(year, out int n))
                        {
                            Console.WriteLine($"Unvalid number for the year : {year}, please try again\n");
                            x = 1;
                        }
                    }
                }
            }

            x = 1;

            while(x == 1)
            {
                option = "";

                Console.WriteLine("Please select the type of your document\n-Enter an option's number-");
                Console.WriteLine("\t1.Book");
                Console.WriteLine("\t2.Magazine");
                Console.WriteLine("\t3.PDF");

                option = Console.ReadLine();

                if (validatingOption(option, ["1","2","3"]))
                {
                    x= 0;
                }
            }

            string additional = "";

            if (option == "1")
            {
                while (additional=="")
                {
                    Console.WriteLine("\nEnter the book's page's number");
                    additional = Console.ReadLine();

                    if (!int.TryParse(additional, out int n))
                    {
                        Console.WriteLine($"Unvalid number: {additional}, please try again\n");
                        additional = "";
                    }

                }
                
                doc = new Livre(title, autor, int.Parse(year), int.Parse(additional));
            }
            else if (option == "2")
            {
                while (additional=="")
                {
                    Console.WriteLine("\nEnter the Magazine number");
                    additional = Console.ReadLine();

                    if (!int.TryParse(additional, out int n))
                    {
                        Console.WriteLine($"Unvalid number: {additional}, please try again\n");
                        additional = "";
                    }

                }
                
                doc = new Magazine(title, autor, int.Parse(year), int.Parse(additional));
            }
            else if (option == "3")
            {
                while (additional=="")
                {
                    Console.WriteLine("\nEnter the PDF's size in Mo");
                    additional = Console.ReadLine();

                    if (!int.TryParse(additional, out int n))
                    {
                        Console.WriteLine($"Unvalid number: {additional}, please try again\n");
                        additional = "";
                    }

                }
                
                doc = new DocumentPDF(title, autor, int.Parse(year), int.Parse(additional));
            }
            return doc;
        }
    
        //this menu returns a keyword as string
        public string Menufindbykeyword()
        {
            string keyword = "";

            Console.WriteLine("You have choosed to find document by keyword\nPlease enter the keyword :");
            keyword = Console.ReadLine();

            return keyword;
        }

        //this menu returns an ID as Guid
        public Guid MenudeletebyID()
        {
            string id = "";
            int x = 1;

            while (x == 1)
            {
                Console.WriteLine("You have choosed to delete document by ID\nPlease enter the document's ID :");
                id = Console.ReadLine();

                if (Guid.TryParse(id, out Guid n))
                {
                    x = 0;
                    return n;
                }
                else
                {
                    Console.WriteLine($"Unvalid ID: {id}, please try again\n");
                }
            }

            return Guid.Empty;
        }

        //this menu returns the filename to save in
        public string Menusavefile(string default_file)
        {
            string filename = "";
            int x = 1;

            while (x == 1)
            {
                Console.WriteLine($"You have choosed to save documents in a file\nPlease enter the file name or press Enter to use the default (default: {default_file}):");
                filename = Console.ReadLine();

                if (filename == "")
                {
                    filename = default_file;
                }

                x = 0;
            }

            return filename;
        }

        //this menu returns the filename to load from
        public string Menuloadfile(string default_file)
        {
            string filename = "";
            int x = 1;

            while (x == 1)
            {
                Console.WriteLine($"You have choosed to load documents from a file\nPlease enter the file name or press Enter to use the default (default: {default_file}):");
                filename = Console.ReadLine();

                if (filename == "")
                {
                    filename = default_file;
                }

                x = 0;
            }

            return filename;
        }

        //this menu displays exit message
        public void Menuexit()
        {
            int x = 1;

            Console.WriteLine("You have choosed to exit the application\nGoodbye!");
            Console.WriteLine("\n\nAre You sure you want to exit? (y/n)");

            while (x == 1)
            {
                string option = Console.ReadLine();

                if (option.ToLower() == "y")
                {
                    x = 0;
                }
                else if (option.ToLower() == "n")
                {
                    throw new Exception("Exit operation cancelled by user");
                }
                else
                {
                    Console.WriteLine("Please enter a valid option (y/n)");
                }
            }
        }
    }
}
