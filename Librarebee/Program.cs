using biblio;
using document;
using menu;

namespace Librarebee
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bibliotheque bibliotheque = new Bibliotheque(new List<document_abs>());
            Menu menu = new Menu();

            //configuration
            string save_file="bibliotheque_save.json";

            //yes i know, this is bad coding but idc for now
            while (1 == 1)
            {
                switch (menu.MenuStart())
                {
                    case "1":
                        //add document
                        document_abs doc = menu.Menuadd();
                        bibliotheque.AjouterDoc(doc);
                        Console.WriteLine("Document Added Successfully");
                        break;
                    case "2":
                        //display documents
                        bibliotheque.affichage(bibliotheque.getlstdoc());
                        break;
                    case "3":
                        //find by keyword, i just love this one
                        bibliotheque.affichage(bibliotheque.Chercher(menu.Menufindbykeyword()));
                        break;
                    case "4":
                        //delete by ID
                        Guid id = menu.MenudeletebyID();
                        bibliotheque.SuprimerDoc(id);
                        Console.WriteLine("Document Deleted Successfully");
                        break;
                    case "5":
                        //save in file
                        string filename = menu.Menusavefile(save_file);
                        bibliotheque.save(filename);
                        Console.WriteLine("Documents Saved Successfully");
                        break;
                    case "6":
                        string l_filename = menu.Menuloadfile(save_file);
                        bibliotheque.load(l_filename);
                        Console.WriteLine("Documents Loaded Successfully");
                        break;
                    case "7":
                        menu.Menuexit();
                        //exit
                        break;
                }
            }
            
        }
    }
}