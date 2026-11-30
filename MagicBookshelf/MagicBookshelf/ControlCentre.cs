using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.IO;

namespace MagicBookshelf
{
    //this class is intended to act as a contol centre, like a switchboard for controlling access and updates

    class ControlCentre
    {
        //enums for save status. Although the model will be updated and saved automatically, the save status will determine if saving a new copy of the data
        //or app configurations is required
        internal enum SaveStatus
        {
            Unsaved,
            Saved,
            Edited
        }

        //establish properties that are used for establishing how the model or view need to be updated
        private SaveStatus _saveState;
        private string? _saveTarget = null;
        private FileIO _fileIOHandler;
        private Configurator _configurationHandler;
        private string? _configFilePath;

        internal FileIO FileIOHandler
        {
            get {  return _fileIOHandler; }
            set { _fileIOHandler = value; }
        }

        internal Configurator ConfigurationHandler
        {
            get {  return _configurationHandler; }
            set { _configurationHandler = value; }
        }

        internal string? ConfigFilePath
        {
            get { return _configFilePath; }
            set { _configFilePath = value; }
        }

        internal SaveStatus SaveState
        {
            get { return _saveState; }
            set { _saveState = value; }
        }

        internal string? SaveTarget
        {
            get { return _saveTarget; }
            set { _saveTarget = value; }
        }

        //constructor
        public ControlCentre() 
        {
            //instantiate other classes and store their references as propertties
            FileIO InOutHandler = new FileIO();
            this.FileIOHandler = InOutHandler;

            Configurator configVault = new Configurator();
            this.ConfigurationHandler = configVault;


            //get the .exe directory (https://stackoverflow.com/questions/1356427/file-exists-in-wpf)
            // code changed to now retrieve a less volatile directory
            string directoryPath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string configPath = System.IO.Path.Combine(directoryPath, "magicbookshelf.mbc");

            if (configPath == null || !(System.IO.File.Exists(configPath)))
            {
                //create a config file if one doesn't exist in the exe directory
                configPath = InOutHandler.CreateConfig();
                //update the configurator's path property
                configVault.ConfigurationPath = configPath;

            }
            else if (configPath != null && System.IO.File.Exists(configPath))
            {
                //update the configurator's path property
                configVault.ConfigurationPath = configPath;

                //initialize the application with the config file's data

            }
        }




        //methods

        ////manually open a Shelf file (could be from a different user or a backup)
        //void OpenExistingShelf()
        //{
        //    Microsoft.Win32.OpenFileDialog openFileDialogWindow = new Microsoft.Win32.OpenFileDialog();

        //    //add filters so the dialogue box only shows [] files and default's the extension to []
        //    //openFileDialogWindow.Filter = "Text Files (*.txt)|*.txt";


        //    if (openFileDialogWindow.ShowDialog() == true)
        //    {
        //        string shelfToLoad = openFileDialogWindow.FileName;

        //        //determine that the file is of a valid type
        //        //  if valid file is shelf

        //        if (shelfToLoad.EndsWith(".mbs"))
        //        {
        //            //get the .exe directory (https://stackoverflow.com/questions/1356427/file-exists-in-wpf)
        //            string directoryPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
        //            string configPath = Path.Combine(directoryPath, "magicbookshelf.mbc");

        //            if (configPath == null || System.IO.File.Exists(configPath))
        //            {
        //                //create a config file if one doesn't exist in the exe directory
        //                this.FileIOHandler.CreateConfig();
        //            }

        //            if (configPath != null && System.IO.File.Exists(configPath))
        //            {
        //                //load the contents of the shelf into an instance of shelf
        //                this.FileIOHandler.LoadShelf(shelfToLoad);
        //                //update the configurator to store the shelf
        //                this.FileIOHandler.UpdateConfig();
        //            }

        //        }
        //        //else invalid shelf file
        //        else
        //        {
        //            //display error message box
        //        }

        //    }
        //    //else
        //    //{
        //    //    //do nothing since operation was cancelled
        //    //}
        //    return;
        //}


    }
}
