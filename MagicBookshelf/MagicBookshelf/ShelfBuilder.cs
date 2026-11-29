using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using System.Text.Json;

namespace MagicBookshelf
{
    //a class for controlling the creation of shelves as Jsons
    //  AND for building shelves from EXISTING Json files
    //  this is a fileIO class but is only in charge of SHELF files as Input and Output

    //documentation:
    // https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/how-to
    public class ShelfBuilder
    {

        //set up the JSon serializer to be case insensitive (more flexible parsing) and indented where applicable
        //https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/customize-properties

        private readonly JsonSerializerOptions shelfSerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
        };

        public Shelf LoadShelf(string path)
        {
            Shelf? aShelf = null;
            if(!string.IsNullOrWhiteSpace(path))
            {

                try
                {
                    //open the file stream
                    FileStream fs = File.OpenRead(path);

                    aShelf =
                        JsonSerializer.Deserialize<Shelf>(fs, shelfSerializerOptions);

                    //set the shelf we are loading's FilePath property to the path we are loading it from

                    aShelf.FilePath = Path.GetFullPath(path);
                    
                    fs.Close();

                }
                catch
                {
                    throw;
                }
            }
            
            return aShelf;

        }

        public void SaveShelf(string path, Shelf aShelf)
        {
            //will need to have an outter catch to handle exceptions
            try
            {
                if(!string.IsNullOrWhiteSpace(path))
                {
                    //get the full path to be more explicit
                    string fullPath = Path.GetFullPath(path);
                    //get the directory of the full path (the location of where to save as opposed to the file where to save
                    string? directory = Path.GetDirectoryName(fullPath);

                    //make a directoru for the shelves in the bin
                    if(directory != null)
                    {
                        Directory.CreateDirectory(directory);
                    }

                    //open the file stream
                    FileStream fs = File.Create(fullPath);

                    JsonSerializer.Serialize<Shelf>(fs, aShelf, shelfSerializerOptions);

                    fs.Close();
                }

            }
            catch
            {
                throw;
            }


            return;
        }
    }
}
