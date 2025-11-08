using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;//to use TypeDescriptor.GetConverter()

namespace ATMApp.UI
{
    public static class Validator
    {
        public static T Convert<T>(string prompt)
        {
            bool valid = false;
            string userInput;
            while(!valid)
            {
                userInput = Utility.GetUserInput(prompt);
                try
                {
                    TypeConverter converter = TypeDescriptor.GetConverter(typeof(T));
                    if(converter != null)
                    {
                        return (T)converter.ConvertFromString(userInput);//لو التحويل فشل هيرمى اكسبشن
                    }
                    else //there is no converter for this specified type
                    {
                        return default;//the default of the T type
                    }
                }
                catch
                {
                    Utility.PrintMessage("Invalid input, Try again.", false);//if i want int and you put 12aa
                }
            }
            return default;//مستحيل اوصلها بس عشان الكومبايلر يضمن ان هريتيرن
        }
    }
}
