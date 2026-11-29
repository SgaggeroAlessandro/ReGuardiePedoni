using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ReGuardiePedoni
{
    public class CGestione
    {
        public const int LimiteComandi = 100;
        public string[] ElencoComandi { get; private set; } = new string[0];
        public string NomeRe { get; private set; } = "";
        public string[] NomiGuardie { get; private set; } = new string[0];
        public string[] NomiPedoni { get; private set; } = new string[0];

        private string[] contenutoFile = new string[0];
        private int indiceComando;
        private int contatoreComandi;
        private bool simulazioneFinita;

        public event EventHandler AttaccoAlRe;
        public event EventHandler<string> Cattura;

        public bool CiSonoComandi
        {
            get
            {
                if (simulazioneFinita == true)
                {
                    return false;
                }
                if (contatoreComandi == LimiteComandi)
                {
                    return false;
                }
                return indiceComando < contenutoFile.Length;
            }
        }

        public string ProssimoComando
        {
            get
            {
                return contenutoFile[indiceComando].Trim();
            }
        }

        public void CaricaFile(string percorsoFile)
        {
            contenutoFile = File.ReadAllLines(percorsoFile);
            if (contenutoFile.Length < 3)
            {
                throw new InvalidDataException("Il file deve contenere almeno le tre righe con i nomi.");
            }

            NomeRe = contenutoFile[0].Trim();
            NomiGuardie = DividiNomi(contenutoFile[1]);
            NomiPedoni = DividiNomi(contenutoFile[2]);

            indiceComando = 3;
            List<string> elenco = new List<string>();
            for (int i = 3; i < contenutoFile.Length && elenco.Count < LimiteComandi; i++)
            {
                string linea = contenutoFile[i].Trim();
                if (linea != "")
                {
                    elenco.Add(linea);
                    if (linea == "End")
                    {
                        break;
                    }
                }
            }
            ElencoComandi = elenco.ToArray();
            contatoreComandi = 0;
            simulazioneFinita = false;
            SaltaRigheVuote();
        }

        public bool EseguiProssimo()
        {
            if (CiSonoComandi == false)
            {
                throw new InvalidOperationException("Non ci sono altri comandi da eseguire.");
            }

            string testoComando = ProssimoComando;
            indiceComando++;
            contatoreComandi++;
            SaltaRigheVuote();

            if (testoComando == "Attacca Re")
            {
                if (AttaccoAlRe != null)
                {
                    AttaccoAlRe.Invoke(this, EventArgs.Empty);
                }
                return true;
            }

            if (testoComando.StartsWith("Cattura "))
            {
                string nomeBersaglio = testoComando.Substring(8).Trim();
                if (Cattura != null)
                {
                    Cattura.Invoke(this, nomeBersaglio);
                }
                return true;
            }

            if (testoComando == "End")
            {
                simulazioneFinita = true;
                return true;
            }

            return false;
        }

        private string[] DividiNomi(string linea)
        {
            List<string> elenco = new List<string>();
            string[] pezzi = linea.Split(' ');
            foreach (string pezzo in pezzi)
            {
                if (pezzo != "")
                {
                    elenco.Add(pezzo);
                }
            }
            return elenco.ToArray();
        }

        private void SaltaRigheVuote()
        {
            while (indiceComando < contenutoFile.Length && contenutoFile[indiceComando].Trim() == "")
            {
                indiceComando++;
            }
        }
    }
}
