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
            Shelf? aShelf;

            try
            {
                //open the file stream
                FileStream fs = File.OpenRead(path);

                aShelf =
                    JsonSerializer.Deserialize<Shelf>(fs, shelfSerializerOptions);

                fs.Close();

            }
            catch
            {
                throw;
            }


            return aShelf;
        }

        public Shelf SaveShelf(string path, Shelf aShelf)
        {
            //will need to have an outter catch to handle exceptions
            try
            {
                //open the file stream
                FileStream fs = File.Create(path);

                JsonSerializer.Serialize<Shelf>(fs, aShelf, shelfSerializerOptions);

                fs.Close();

            }
            catch
            {
                throw;
            }


            return aShelf;
        }
    }
}
