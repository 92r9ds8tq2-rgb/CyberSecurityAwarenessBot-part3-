using System;
using System.Windows.Forms;
using System.Reflection;

namespace FinalCyberSecurityBot
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Add '?' to allow this variable to hold a null initially
            ConstructorInfo? parameterlessCtor = null; 

            foreach (var ctor in typeof(Form1).GetConstructors())
            {
                if (ctor.GetParameters().Length == 0)
                {
                    parameterlessCtor = ctor; // Warning CS8600 vanishes!
                    break;
                }
            }

            if (parameterlessCtor is null)
            {
                throw new InvalidOperationException("No public parameterless constructor found for Form1.");
            }

            // 2. Invoke safely and check that the instantiated form isn't null before running
            var formInstance = parameterlessCtor.Invoke(null) as Form;
            
            if (formInstance is null)
            {
                throw new InvalidOperationException("Failed to create an instance of Form1.");
            }

            Application.Run(formInstance);
        }
    }
}


