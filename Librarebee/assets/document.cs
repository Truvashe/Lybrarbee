namespace document
{
    public abstract class document_abs
    {
        protected Guid id { get; private set; } = Guid.NewGuid();
        protected string title { get; set; }
        protected string auteur { get; set; }
        protected int annee { get; set; }


        public document_abs(string title,string auteur, int annee)
        {
            this.title=title;
            this.auteur=auteur;
            this.annee=annee;
        }

        public Guid GetId()
        {
            return this.id;
        }

        public String GetTitle()
        {
            return this.title;
        }

        public String GetAuteur()
        {
            return this.auteur;
        }

        public int GetAnnee()
        {
            return this.annee;
        }
    }

    public class Livre : document_abs
    {
        protected int NbrPage {get; set;} 
        public Livre(string title, string auteur, int annee, int nbrpage)
            : base(title, auteur, annee)
        {
            this.NbrPage=nbrpage;
        }
    }

    public class Magazine : document_abs
    {
        protected int Numero {get; set;} 
        public Magazine(string title, string auteur, int annee, int Numero)
            : base(title, auteur, annee)
        {
            this.Numero=Numero;
        }
    }

    public class DocumentPDF : document_abs
    {
        protected int TailleEnMo {get; set;} 
        public DocumentPDF(string title, string auteur, int annee, int Numero)
            : base(title, auteur, annee)
        {
            this.TailleEnMo=Numero;
        }
    }
}