using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using System.Drawing;

namespace MapMaker
{
    [Serializable]
    public struct saveMap
    {
        public string[][] saveCode;
        public int[][] saveImage;
        
    }

    public class FileIO
    {
        private String fs;

        public String FS
        {
            get { return fs; }
            set { fs = value; }
        }

        public FileIO()
        {
            //empty constructer
        }

        public saveMap Read()
        {
            FileStream stream = new FileStream(fs, FileMode.Open);
            XmlSerializer Serial = new XmlSerializer(typeof(saveMap));
            XmlReader readCheck = new XmlTextReader(stream);
            stream.Position = 0;

            saveMap loadFile;

            try
            {
                if (Serial.CanDeserialize(readCheck))
                {
                    loadFile = (saveMap)Serial.Deserialize(stream);
                    readCheck.Close();
                    stream.Close();
                    return loadFile;
                }
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("Loading Error!");
            }
            readCheck.Close();
            stream.Close();
            return new saveMap();
        }

        [XmlInclude(typeof(System.Drawing.Bitmap))]
        public void Write(saveMap c)
        {
            char[] xmlCheck = fs.ToCharArray();
            char[] checker = { '.', 'x', 'm', 'l' };
            
            if (xmlCheck[xmlCheck.Length - 4] != checker[0]||
                xmlCheck[xmlCheck.Length - 3] != checker[1]||
                xmlCheck[xmlCheck.Length - 2] != checker[2]||
                xmlCheck[xmlCheck.Length - 1] != checker[3])
            {
                fs += ".xml";
            }
            XmlSerializer xmlSerial = new XmlSerializer(typeof (saveMap));
            TextWriter writer = new StreamWriter(fs);

            try
            {
                xmlSerial.Serialize(writer, c);
            }
            catch(Exception)
            {
                System.Windows.Forms.MessageBox.Show("Error Saving!");
            }

            writer.Close();
        }
    }
}
