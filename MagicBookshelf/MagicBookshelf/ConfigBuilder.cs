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
            Configurator? aConfigurator;

            if (!File.Exists(path))
            {
                //make a configurator if the one at the specified path doesn't exist
                aConfigurator = new Configurator();
                aConfigurator.ConfigurationPath = path;
            }
            else
            {

                try
                {
                    //open the file stream
                    FileStream fs = File.OpenRead(path);

                    aConfigurator = JsonSerializer.Deserialize<Configurator>(fs, configSerializerOptions);

                    aConfigurator.ConfigurationPath = path;

                    fs.Close();

                }
                catch
                {
                    throw;
                }
            }


            return aConfigurator;
        }

        public void SaveConfig(string path, Configurator aConfigurator)
        {
            

            try
            {
                //open the file stream
                FileStream fs = File.Create(path);
                
                JsonSerializer.Serialize<Configurator>(fs, aConfigurator, configSerializerOptions);

                aConfigurator.ConfigurationPath = path;

                fs.Close();

            }
            catch
            {
                throw;
            }


            return;
        }

    }
}
