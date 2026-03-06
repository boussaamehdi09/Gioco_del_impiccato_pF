namespace gioco_del_impiccato_pF
{
    internal class Program
    {
        static void FineRound(bool vinto, string parola) //  mostra il risultato della singola partita
        {
            if (vinto == true)
            {
                Console.WriteLine("\nCOMPLIMENTI, Hai indovinato: " + parola);
            }
            else
            {
                Console.WriteLine("\nHAI PERSO, La parola era: " + parola);
            }
        }

        static void MostraRisultatiFinali(string indovinate, string sbagliate, int punteggio) //stampa il riepilogo finale del gioco
        {
            Console.WriteLine("\n=====================================");
            Console.WriteLine("RESOCONTO FINALE DEL GIOCO");
            Console.WriteLine("Punteggio Totale: " + punteggio);
            Console.WriteLine("Parole Indovinate: " + indovinate);
            Console.WriteLine("Parole NON Indovinate: " + sbagliate);
            Console.WriteLine("=====================================");
        }

        static void Main(string[] args)
        {
            Random generatoreCasuale = new Random();
            // Stringhe che conterranno le parole indovinate e sbagliate
            string elencoIndovinate = "";
            string elencoSbagliate = "";
            // Variabile per il punteggio totale
            int punteggioTotale = 0;
            // Variabile per controllare se il gioco continua
            bool continuaAGiocare = true;

            Console.WriteLine("=== BENVENUTO NEL GIOCO DELL'IMPICCATO ===");
            // Ciclo principale del gioco
            while (continuaAGiocare == true)
            {
                string parolaSegreta = "";
                // Scelta del tema
                Console.WriteLine("\nScegli un tema: 1. Calcio | 2. Colori | 3. Paesi");
                string sceltaTema = Console.ReadLine();
                // Scelta 1 ( calcio )
                if (sceltaTema == "1")
                {
                    string[] lista = { "PORTIERE", "ARBITRO", "STADIO", "RIGORE" };
                    parolaSegreta = lista[generatoreCasuale.Next(0, 4)];
                }
                // Scelta 2 ( colori )
                else if (sceltaTema == "2")
                {
                    string[] lista = { "ARANCIONE", "PORPORA", "INDACO", "GIALLO" };
                    parolaSegreta = lista[generatoreCasuale.Next(0, 4)];
                }
                // Scelta 3 ( paesi )
                else
                {
                    string[] lista = { "GIAPPONE", "SVEZIA", "BRASILE", "EGITTO" };
                    parolaSegreta = lista[generatoreCasuale.Next(0, 4)];
                }

                parolaSegreta = parolaSegreta.ToUpper(); // Converte la parola in maiuscolo

                int vite = 0;
                Console.WriteLine("Difficoltà: 1. Facile (10) | 2. Medio (7) | 3. Difficile (4)");
                string livello = Console.ReadLine();
                // le vite in base alla difficoltà
                if (livello == "1")
                {
                    vite = 10;
                }
                else if (livello == "2")
                {
                    vite = 7;
                }
                else
                {
                    vite = 4;
                }
                // i trattini della parola da indovinare
                char[] trattini = new char[parolaSegreta.Length];
                for (int i = 0; i < trattini.Length; i++) // riempe l'array dei trattini 
                {
                    trattini[i] = '_';
                }

                string provate = "";
                bool vittoria = false;
                int contatoreGiuste = 0;
                // Ciclo principale della partita
                while (vite > 0 && vittoria == false)
                {
                    Console.WriteLine("\n---------------------------");
                    Console.Write("Parola: ");
                    for (int i = 0; i < trattini.Length; i++)
                    {
                        Console.Write(trattini[i] + " ");
                    }
                    Console.WriteLine("");
                    Console.WriteLine("Vite: " + vite + " Lettere provate: " + provate);

                    bool haTiratoLaParola = false;
                    // Dopo almeno 3 lettere giuste può provare a indovinare la parola
                    if (contatoreGiuste >= 3)
                    {
                        Console.Write("Vuoi provare la parola intera? (s/n): ");
                        string rispostaSalto = Console.ReadLine().ToLower();
                        // Se la parola è corretta
                        if (rispostaSalto == "s")
                        {
                            haTiratoLaParola = true;
                            Console.Write("Scrivi la parola: ");
                            string tentativo = Console.ReadLine().ToUpper();
                            // Se la parola è corretta
                            if (tentativo == parolaSegreta)
                            {
                                vittoria = true;
                                punteggioTotale = punteggioTotale + 50;
                            }
                            // Se è sbagliata perde 2 vite
                            else
                            {
                                Console.WriteLine("Sbagliato, Perdi 2 vite.");
                                vite = vite - 2;
                            }
                        }
                    }
                    // Se non ha provato la parola intera
                    if (haTiratoLaParola == false && vittoria == false)
                    {
                        Console.Write("Inserisci una lettera: ");
                        string letteraScelta = Console.ReadLine().ToUpper();

                        if (letteraScelta.Length == 1)
                        {
                            // Controlla che non sia già stata usata
                            if (provate.Contains(letteraScelta) == false)
                            {
                                provate = provate + letteraScelta + " ";
                                bool trovata = false;
                                // Controlla se la lettera è nella parola
                                for (int i = 0; i < parolaSegreta.Length; i++)
                                {
                                    if (parolaSegreta[i] == letteraScelta[0])
                                    {
                                        trattini[i] = letteraScelta[0];
                                        contatoreGiuste = contatoreGiuste + 1;
                                        trovata = true;
                                    }
                                }
                                // Se la lettera non è nella parola perde una vita
                                if (trovata == false)
                                {
                                    vite = vite - 1;
                                }
                            }
                        }
                    }

                    string parolaCorrente = new string(trattini);
                    if (parolaCorrente.Contains("_") == false)
                    {
                        vittoria = true;
                    }
                    // le vite nn possono essere negative
                    if (vite < 0)
                    {
                        vite = 0;
                    }
                }
                // Mostra il risultato della partita
                FineRound(vittoria, parolaSegreta);
                // Aggiorna statistiche e punteggio
                if (vittoria == true)
                {
                    elencoIndovinate = elencoIndovinate + parolaSegreta + " ";
                    punteggioTotale = punteggioTotale + (vite * 10);
                }
                else
                {
                    elencoSbagliate = elencoSbagliate + parolaSegreta + " ";
                }
                // Chiede se vuole giocare ancora
                Console.Write("\nVuoi fare un'altra partita? (s/n): ");
                string continua = Console.ReadLine().ToLower();

                if (continua == "s")
                {
                    continuaAGiocare = true;
                }
                else
                {
                    continuaAGiocare = false;
                }
            }
            // Mostra il riepilogo finale del gioco
            MostraRisultatiFinali(elencoIndovinate, elencoSbagliate, punteggioTotale);
        }
    }
}

