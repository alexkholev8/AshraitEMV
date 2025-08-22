using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.IO;

namespace AshraitEMV_test
{
    class SBATransmissionData
    {
        public const string TOTAL = "Total.xml";
        public const string FILE_OPEN_DATE  = "File-Open-Date";
        public const string SESSION_NUMBER  = "Session-Number";
        public const string OPERATION_DATE  = "Date";
        public const string TRANS_FILE_NAME = "Backup-File-Name";   // added on 13/03/2018

        public DateTime TransDate { get; set; }
        public string Asmachta { get; set; }
        public string IsActive { get; set; }
        public int Code { get; set; }
        public string TransFile { get; set; }   // added on 13/03/2018

        SBATransmissionData() 
        {

        }

        // static constructor
        internal protected static SBATransmissionData GetSBATransmissionDataInstance()
        {
            return new SBATransmissionData
            {
                IsActive = "y"
            };
        }

        internal protected string GetSBATransmissionData()
        {
            string Status       = string.Empty;
            string innerText    = string.Empty;
            string fileName     = Path.Combine(InputData.WorkingDirectory, TOTAL);
            bool isDateTime     = false;
            bool isAsmachta     = false;
            bool isBackFile     = false;

            XmlReaderSettings settings = new XmlReaderSettings();
            settings.DtdProcessing = DtdProcessing.Parse;
           
            if (File.Exists(fileName))
            {
                try
                {
                    using (XmlReader Reader = XmlReader.Create(fileName, settings))
                    {
                        Reader.MoveToContent();
                        while (Reader.Read())
                        {
                            if (Reader.NodeType == XmlNodeType.Element)
                            {
                                if (Reader.Name == /*FILE_OPEN_DATE*/OPERATION_DATE)
                                {
                                    innerText = Reader.ReadInnerXml().ToString();
                                    if (!string.IsNullOrEmpty(innerText))
                                    {
                                        TransDate = Convert.ToDateTime(innerText);
                                    }
                                    isDateTime = true;
                                }
                                else if (Reader.Name == SESSION_NUMBER)
                                {
                                    innerText = Reader.ReadInnerXml().ToString();
                                    if (!string.IsNullOrEmpty(innerText))
                                    {
                                        Asmachta = (innerText.Length <= 9) ? innerText : innerText.Substring(0, 9);
                                    }
                                    isAsmachta = true;
                                }
                                else if (Reader.Name == TRANS_FILE_NAME)    // condition added on 13/03/2018
                                {
                                    innerText = Reader.ReadInnerXml().ToString();
                                    if (!string.IsNullOrEmpty(innerText))
                                    {
                                        TransFile = innerText;
                                    }
                                    isBackFile = true;
                                }
                            }
                            if (isAsmachta && isDateTime && isBackFile)
                                break;
                        }
                        Reader.Close();
                    }
                }
                catch (XmlException ex)
                {
                    Status = ex.Message;
                }
                catch (IOException ex)
                {
                    Status = ex.Message;
                }
                catch (Exception ex)
                {
                    Status = ex.Message;
                }
                finally
                {

                }

            }
            else
            {
                Status = string.Format("File {0} is not found.", fileName);
            }

            return Status;
        }

    }
}
