using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AshraitEMV_test
{
    class OutputDataNotes
    {
        private const string authCodeManpik = "authCodeManpik";
        private const string authCodeSolek  = "authCodeSolek";
        private const string brand          = "brand";
        private const string creditTerms    = "creditTerms";
        private const string currency       = "currency";
        private const string manpik         = "manpik";
        private const string solek          = "solek";
        private const string panEntryMode   = "panEntryMode";
        private const string responseId     = "responseId";
        private const string responseCvv    = "responseCvv2";
        private const string mustTz         = "mustTz";
        private const string mustCvv        = "mustCvv";
        private const string telauthability = "telAuthAbility";
        private const string mti            = "mti";
        private const string tranType       = "tranType";
        private const string spType         = "spType";

        private readonly Dictionary<string, string> AuthCodeManpik = new Dictionary<string, string> {
            { "0", "עסקה ללא מספר אישור מנפיק" },
            { "1", "אושר ע''י המנפיק" },
            { "2", "דחייה ע''י המנפיק" },
            { "3", "אושר ע''י שב''א בשירות STIP" },
            { "4", "דחייה ע''י שב''א בשירות STIP" },
            { "5", "אושר ע''י המענה הקולי" },
            { "6", "דחייה ע''י מענה הקולי" },
            { "7", "אושר ע''י החברה המנפיקה באמצעות בקשה לאישור ללא עסקה" },
            { "8", "אושר ע''י כרטיס חכם - לאניתן לבצע התקשרות" }
        };

        private readonly Dictionary<string, string> AuthCodeSolek = new Dictionary<string, string> {
            { "0", "עסקה ללא מספר אישור סולק" },
            { "1", "אישור ע''י הסולק" },
            { "2", "דחייה ע''י הסולק" },
            { "3", "אישור ע''י שבא בשירות STIP לסולק" },
            { "4", "דחייה ע''י שבא בשירות STIP לסולק" },
            { "5", "אושר ע''י המענה הקולי" },
            { "6", "דחייה ע''י מענה קולי" },
            { "7", "אושר ע''י החברת הסולקת באמצעות בקשה לאישור ללא עסקה" }
        };

        private readonly Dictionary<string, string> Brand = new Dictionary<string, string> {
            { "0", "(PL) כרטיס פרטי של חברה מנפיקה" },
            { "1", "מסטרכרד" },
            { "2", "ויזה" },
            { "3", "דיינרס" },
            { "4", "אמקס" },
            { "5", "מותג ישראכרט" },
            { "6", "JCB" },
            { "7", "discover" },
            { "8", "מאסטרו" }
        };

        private readonly Dictionary<string, string> CreditTerms = new Dictionary<string, string> {
            { "1", "אשראי רגיל" },
            { "2", "ישראקרדיט/אמקסקרדיט/עדיף/+ 30" },
            { "3", "חיוב מיידי" },
            { "4", "אשראי מועדון" },         // obsolete
            { "5", "סופר קרדיט" },           // obsolete
            { "6", "קרדיט" },
            { "8", "תשלומים" },
            { "9", "עסקת מועדון בתשלומים" } // obsolete
        };

        private readonly Dictionary<string, string> Currency = new Dictionary<string, string> {
            { "376", "שקל" },
            { "840", "דולר" },
            { "978", "יורו" }
        };

        private readonly Dictionary<string, string> Manpik = new Dictionary<string, string> {
            { "00", "תייר" },
            { "01", "ישראכרט" },
            { "02", "כ.א.ל" },
            { "03", "דיינרס" },         // obsolete
            { "04", "אמריקן אקספרס" }, // obsolete
            { "05", "JCB" },            // obsolete
            { "06", "MAX" },            // "לאומיקארד" previously
            { "09", "מנפיק אינו מוגדר" }    // תוספת זמנית שלי למקרה חרום    
        };

        private readonly Dictionary<string, string> Solek = new Dictionary<string, string> {
            { "1", "ישראכרט" },
            { "2", "כ.א.ל" },
            { "3", "דיינרס" },          // obsolete
            { "4", "אמריקן אקספרס" },  // obsolete
            { "6", "MAX" }              // "לאומיקארד" previously
        };

        private readonly Dictionary<string, string> PanEntryMode = new Dictionary<string, string> {
            { "00", "מגנטי" },
            { "01", "שרות עצמי" },               // obsolete
            { "02", "שרות עצמי בתחנת דלק" },    // obsolete
            { "04", "Contactless מגנטי" },
            { "05", "Contactless EMV" },
            { "06", "MOBILE-CTL מגנטי" },
            { "07", "EMV-MOBILE-CTL" },
            { "10", "מספר טלפון נייד" },
            { "40", "EMV contact" },
            { "50", "טלפונית" },
            { "51", "חתימה בלבד" },
            { "52", "אינטרנט" },
            { "80", "fallback" },
            { "81", "empty-candidate-list" },
            { "98", "גיהוץ ידני" }              // לא קשור לאשראית
        };

        private readonly Dictionary<string, string> ResponseIdCvv = new Dictionary<string, string> {
            { "0", "לא הוכנס" },
            { "1", "הוכנס ותקין" },
            { "2", "לא תקין" },
            { "3", "לא נבדק" }
        };

        private readonly Dictionary<string, string> MustTzCvv = new Dictionary<string, string> {
            { "0", "אין דרישת הזנת נתונים" },
            { "1", "ישנה דרישת הזנת נתונים" }
        };

        private readonly Dictionary<string, string> Telauthability = new Dictionary<string, string> {
            { "0", "לא ניתן להקליד מספר אישור מראש" },
            { "1", "ניתן להקליד מספר אישור מראש" }
        };

        private readonly Dictionary<string, string> Mti = new Dictionary<string, string>
        {
            { "100", "עסקה רגילה" },
            { "400", "עסקת ביטול" },
            { "420", "reversal" },
            { "500", "עסקה נרשמה"}    // added on 12/12/2018
        };

        private readonly Dictionary<string, string> TranType = new Dictionary<string, string>
        {
            { "00", "כרטיס חסום" }, // obsolete
            { "01", "עסקת חיוב" },
            { "02", "עסקת פריקה" },
            { "03", "עסקת חיוב מאולצת" },
            { "06", "עסקת cashback" },
            { "07", "עסקת מזומן" },
            { "11", "עסקה עם הוראת קבע" },
            { "30", "בירור יתרה" },
            { "51", "עסקת זכות" },  // obsolete
            { "52", "עסקת ביטול" }, // obsolete
            { "53", "עסקת זיכוי" },
            { "55", "עסקת טעינה" }
        };

        private readonly Dictionary<string, string> SpecType = new Dictionary<string, string> {
            { "00", "ברירת מחדל" },
            { "01", "כרטיס חיוב מיידי" },
            { "03", "כרטיס דלק" },
            { "04", "כרטיס דואלי" },
            { "06", "נטען" },
            { "08", "דלקן" },
            { "70", "מועדון" },
            { "73", "דלק מועדון" },
            { "74", "דואלי מועדון" },
            { "76", "כרטיס מועדון נטען" },
            { "99", "כרטיס תייר" }
        };

        // static constructor
        internal protected static OutputDataNotes GetOutputDataNotesInstance()
        {
            return new OutputDataNotes
            {
            };
        }

        internal protected string GetValueDescription(string paramName, string paramValue)
        {
            if (string.IsNullOrEmpty(paramValue))
                return string.Empty;

            Dictionary<string, string> dict = new Dictionary<string, string>();

            switch (paramName)
            {
                case authCodeManpik:
                    dict = AuthCodeManpik;
                    break;
                case authCodeSolek:
                    dict = AuthCodeSolek;
                    break;
                case brand:
                    dict = Brand;
                    break;
                case creditTerms:
                    dict = CreditTerms;
                    break;
                case currency:
                    dict = Currency;
                    break;
                case manpik:
                    dict = Manpik;
                    break;
                case solek:
                    dict = Solek;
                    break;
                case tranType:
                    dict = TranType;
                    break;
                case panEntryMode:
                    dict = PanEntryMode;
                    break;
                case responseId:
                case responseCvv:
                    dict = ResponseIdCvv;
                    break;
                case mustTz:
                case mustCvv:
                    dict = MustTzCvv;
                    break;
                case mti:
                    dict = Mti;
                    break;
                case telauthability:
                    dict = Telauthability;
                    break;
                case spType:
                    dict = SpecType;
                    break;
                    
            }
            
            return RetrieveValueDescription(dict, paramValue);
        }

        private string RetrieveValueDescription(Dictionary<string, string> dict, string key)
        {
            return (dict.Count == 0) ? string.Empty : '(' + dict.FirstOrDefault(a => a.Key == key).Value + ')';
        }

    }
}
