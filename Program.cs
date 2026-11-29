using System;
using System.Collections.Generic;

namespace GestioneAzienda
{
    public class Azienda
    {
        private string nome;
        private List<Dipendente> dipendenti = new List<Dipendente>();

        public Azienda(string nome)
        {
            this.nome = nome;
        }

        public string GetNome()
        {
            return nome;
        }

        public void SetNome(string nome)
        {
            this.nome = nome;
        }

        public List<Dipendente> GetDipendenti()
        {
            return dipendenti;
        }

      

        public void AddDipendente(Dipendente dipendente)
        {
            dipendenti.Add(dipendente);
        }

        public int CalcolaCostoTotaleGiornaliero()
        {
            //la classe azienda dovrebbe usare un metodo per calcolare la paga dei dipendenti invece di calcolarla per ogni classe che eredita da dipendente, quibndi e' la classe da cui ereditano le altre che dovrebbe gestirlo
            int totale = 0;
            for (int i = 0; i < dipendenti.Count; i++)
            {
                if (dipendenti[i] is Operaio operaio)
                {
                    totale = totale + operaio.GetOreGiornaliere() * operaio.GetPagaOraria();
                }
                if (dipendenti[i] is CapoTurno capoTurno)
                {
                    totale = totale + capoTurno.GetOreGiornaliere() * capoTurno.GetPagaOraria();
                }
                if (dipendenti[i] is CapoArea capoArea)
                {
                    totale = totale + capoArea.GetOreGiornaliere() * capoArea.GetPagaOraria();
                }
            }
            return totale;
        }

        public void StampaDettaglioDipendenti()
        {
            // Da spostare in un metodo della classe Dipendente per non ripetere
            for (int i = 0; i < dipendenti.Count; i++)
            {
                if (dipendenti[i] is Operaio operaio)
                {
                    int pagaGiorno = operaio.GetOreGiornaliere() * operaio.GetPagaOraria();
                    Console.WriteLine(operaio.GetNome() + " " + operaio.GetCognome() + " (Operaio) - Ore: " + operaio.GetOreGiornaliere() + " - Prende: " + pagaGiorno + " euro");
                }
                if (dipendenti[i] is CapoTurno capoTurno)
                {
                    int pagaGiorno = capoTurno.GetOreGiornaliere() * capoTurno.GetPagaOraria();
                    Console.WriteLine(capoTurno.GetNome() + " " + capoTurno.GetCognome() + " (CapoTurno) - Ore: " + capoTurno.GetOreGiornaliere() + " - Prende: " + pagaGiorno + " euro");
                }
                if (dipendenti[i] is CapoArea capoArea)
                {
                    int pagaGiorno = capoArea.GetOreGiornaliere() * capoArea.GetPagaOraria();
                    Console.WriteLine(capoArea.GetNome() + " " + capoArea.GetCognome() + " (CapoArea) - Ore: " + capoArea.GetOreGiornaliere() + " - Prende: " + pagaGiorno + " euro");
                }
            }
        }
    }

   //Dipendente dovrebbe essere una classe astratta perche' e' generico
    public class Dipendente
    {
        private int idDipendente;
        private string nome;
        private string cognome;

        public Dipendente(int idDipendente, string nome, string cognome)
        {
            this.idDipendente = idDipendente;
            this.nome = nome;
            this.cognome = cognome;
        }

        public int GetIdDipendente()
        {
            return idDipendente;
        }

        public void SetIdDipendente(int idDipendente)
        {
            this.idDipendente = idDipendente;
        }

        public string GetNome()
        {
            return nome;
        }

        public void SetNome(string nome)
        {
            this.nome = nome;
        }

        public string GetCognome()
        {
            return cognome;
        }

        public void SetCognome(string cognome)
        {
            this.cognome = cognome;
        }

        /*
         * Gli attributi delle classi che ereditano da Dipendente dovrebbero essere spostati in questa classe per non ripeterli per ogni classe (oreGiornaliere e pagaOrasria)
         * i metodi getter e setter e il metodo (registraOre) dovrebbero anche essere spostati in questa classe sempre per non fare ripetizioni 
         * Bisognerebbe anche aggiungere un metodo per calcolare la paga giornaliera del dipendente invece che ripeterlo sulla classe Azienda (Perche' e' Dipendente che gestisce le tre classi che ereditano)
         */

    }

    public class Operaio : Dipendente
    {
        //Spostare gli attributi sulla classe da cui eredita
        private int oreGiornaliere;
        private int pagaOraria;

     
        public Operaio(int idDipendente, string nome, string cognome) : base(idDipendente, nome, cognome)
        {
            pagaOraria = 12;
            oreGiornaliere = 8;
        }
        //Spostare i metodi sulla classe da cui eredita
        public int GetOreGiornaliere()
        {
            return oreGiornaliere;
        }

        public void SetOreGiornaliere(int oreGiornaliere)
        {
            this.oreGiornaliere = oreGiornaliere;
        }

        public int GetPagaOraria()
        {
            return pagaOraria;
        }

        public void SetPagaOraria(int pagaOraria)
        {
            this.pagaOraria = pagaOraria;
        }

        public void RegistraOre(int ore)
        {
            oreGiornaliere = oreGiornaliere + ore;
        }
    }

    public class CapoTurno : Dipendente
    {
        //Spostare gli attributi sulla classe da cui eredita
        private int oreGiornaliere;
        private int pagaOraria;

       
        public CapoTurno(int idDipendente, string nome, string cognome) : base(idDipendente, nome, cognome)
        {
            pagaOraria = 16;
            oreGiornaliere = 8;
        }
        //Spostare i metodi sulla classe da cui eredita
        public int GetOreGiornaliere()
        {
            return oreGiornaliere;
        }

        public void SetOreGiornaliere(int oreGiornaliere)
        {
            this.oreGiornaliere = oreGiornaliere;
        }

        public int GetPagaOraria()
        {
            return pagaOraria;
        }

        public void SetPagaOraria(int pagaOraria)
        {
            this.pagaOraria = pagaOraria;
        }

        public void RegistraOre(int ore)
        {
            oreGiornaliere = oreGiornaliere + ore;
        }
    }

    public class CapoArea : Dipendente
    {
        //Spostare gli attributi sulla classe da cui eredita
        private int oreGiornaliere;
        private int pagaOraria;


        public CapoArea(int idDipendente, string nome, string cognome) : base(idDipendente, nome, cognome)
        {
            pagaOraria = 22;
            oreGiornaliere = 6;
        }
        
        //Spostare i metodi sulla classe da cui eredita
        public int GetOreGiornaliere()
        {
            return oreGiornaliere;
        }

        public void SetOreGiornaliere(int oreGiornaliere)
        {
            this.oreGiornaliere = oreGiornaliere;
        }

        public int GetPagaOraria()
        {
            return pagaOraria;
        }

        public void SetPagaOraria(int pagaOraria)
        {
            this.pagaOraria = pagaOraria;
        }

        public void RegistraOre(int ore)
        {
            oreGiornaliere = oreGiornaliere + ore;
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            Operaio operaio1 = new Operaio(1, "Alberto", "Belardinelli");
            CapoTurno capoTurno1 = new CapoTurno(2, "Francesco", "Adriani");
            CapoArea capoArea1 = new CapoArea(3, "Gianluigi", "buffon");

            Azienda azienda = new Azienda("Belardinelli SPA(Societa Per Armette)");
            azienda.AddDipendente(operaio1);
            azienda.AddDipendente(capoTurno1);
            azienda.AddDipendente(capoArea1);

            Console.WriteLine("Aziendaa: " + azienda.GetNome());
            azienda.StampaDettaglioDipendenti();

            int costoGiornaliero = azienda.CalcolaCostoTotaleGiornaliero();
            Console.WriteLine("Costo totale giornalierro dipendenti: " + costoGiornaliero + " euro");
            

        }
    }
}