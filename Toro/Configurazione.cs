using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Toro.Modelli;

namespace Toro
{
    /// <summary>
    /// Classe per la gestione della confiugurazione dell'applicazione.
    /// </summary>
    public static class Configurazione
    {
        //Percorso della cartella di configurazione
        private static readonly string PercorsoCartella = Path.Combine(
           Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Toro");
        //Nome del file di configurazione
        private static readonly string PercorsoCartellaFileConfigurazione = Path.Combine(PercorsoCartella, "Torosettings.json");
        
        public static void SalvaImpostazioni(Impostazioni settings)
        {
            // Crea la cartella se non esiste
            Directory.CreateDirectory(PercorsoCartella);

            // Serializza l'oggetto in formato JSON leggibile
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(settings, options);

            File.WriteAllText(PercorsoCartellaFileConfigurazione, json);
        }

        public static Impostazioni CaricaImpostazioni()
        {
            if (!File.Exists(PercorsoCartellaFileConfigurazione)) return new Impostazioni(); 

            string json = File.ReadAllText(PercorsoCartellaFileConfigurazione);
            return JsonSerializer.Deserialize<Impostazioni>(json) ?? new Impostazioni();
        }







    }

 





}
