using document;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace biblio
{
    public class Bibliotheque
    {
        protected List<document_abs> lstdoc { get; set; }

        public Bibliotheque(List<document_abs> doc)
        {
            this.lstdoc=doc;
        }

        public List<document_abs> getlstdoc()
        {
            return this.lstdoc;
        }   

        public void AjouterDoc(document_abs d)
        {
            this.lstdoc.Add(d);
        }

        public void SuprimerDoc(Guid d)
        {
            foreach (var e in this.lstdoc)
            {
                if(e.GetId() == d)
                {
                    lstdoc.Remove(e);
                    return;
                }
            }
            throw new DocumentNonTrouveException("File ID not found");
        }

        public List<document_abs> Chercher(String motcle)
        {
            List<document_abs> found = new List<document_abs>();

            motcle = motcle.ToLower();

            foreach (var e in this.lstdoc)
            {
                string ains = e.GetAnnee().ToString();
                string complete = e.GetTitle() + e.GetAuteur() + ains;

                complete = complete.ToLower();

                if (complete.Contains(motcle))
                {
                    found.Add(e);
                }
            }

            if (found.Count == 0)
            {
                throw new DocumentNonTrouveException("No Document Found With Such KeyWord");
            }

            return found;
        }

        public void affichage(List<document_abs> docs)
        {
            Console.WriteLine("Affichage:\n\n");
            foreach (var e in docs)
            {
                string txttoread = "[" + e.GetId() + "]\t" + e.GetTitle().ToUpper() + "\tAuteur: " + e.GetAuteur() + "\tDate: " + e.GetAnnee();
                Console.WriteLine(txttoread);
            }
            Console.WriteLine("\n\n[---------------------------------------------------------------]");
        }

        public void save(String path)
        {
            if (!File.Exists(path))
            {
                create_save(path);
            }

            string json = JsonSerializer.Serialize(this.lstdoc, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Converters = { new DocumentConverter() },
                    IncludeFields = true 
                });
                //using the converter each document gets its type. thanks gpt.

            using FileStream fs = new FileStream(path, FileMode.Truncate, FileAccess.Write);
            using (StreamWriter writer = new StreamWriter(fs))
            {
                writer.WriteLine(json);
            }   
        }

        public void create_save(string path)
        {
            using FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        }

        public List<document_abs> load(string path)
        {
            List<document_abs> doc = new List<document_abs>();

            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Fichier De Sauvegarde non trouvé");
            }

            string jsonFromFile = File.ReadAllText(path);
            doc = JsonSerializer.Deserialize<List<document_abs>>(jsonFromFile,  new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Converters = { new DocumentConverter() },
                    IncludeFields = true 
                }) ?? new List<document_abs>();

            return doc;
        }
    }
}