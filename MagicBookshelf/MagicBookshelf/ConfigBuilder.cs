using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace MagicBookshelf
{
    //a file for controlling the creation of configured shelves
    //  AND for building config files
    //  this is a fileIO class but is only in charge of the config file's IO
    class ConfigBuilder
    {

        private readonly JsonSerializerOptions configSerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public Configurator LoadConfig(string path)
        {
            

            //check if config file exists
            if (!File.Exists(path))
            {
                //if one doesn't exist, make one at the default path
                //and return it
                return new Configurator
                {
                    ConfigurationPath = path
                };
            }

            //open the file stream
            FileStream fs = File.OpenRead(path);


            //attempt to parse a config file, create a new one if it doesn't work
            Configurator aConfigurator = JsonSerializer.Deserialize<Configurator>(
                fs, configSerializerOptions)
                ?? new Configurator();

            //make sure the path is set correctly in case a new one was crreated
            aConfigurator.ConfigurationPath = path;

            fs.Close();
            
            return aConfigurator;
        }

        public void SaveConfig(string path, Configurator aConfigurator)
        {

            //get the directory
            string? directory = Path.GetDirectoryName(path);

            //if there is a directory at the specified path
            if(directory is not null)
            {
                //make the directory
                Directory.CreateDirectory(directory);
            }


            //open the file stream
            FileStream fs = File.Create(path);
                
            JsonSerializer.Serialize<Configurator>(fs, aConfigurator, configSerializerOptions);

            fs.Close();



            return;
        }

    }
}
