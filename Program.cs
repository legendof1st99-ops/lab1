using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
 
            Console.WriteLine("How old are you?");
            string ageInput = Console.ReadLine();
            //TODO : calculate birth year
            // and display it to the user
            //-----------------------------------------------
            //แปลง string เป็น int
            //covert string to int
            try
            {
                int age = Int32.Parse(ageInput);
                int birthYear = 2025 - age;
                Console.WriteLine(" Oh! " + ageInput +
                    " So years birth yars is " + birthYear);
                //if else condition
                //Greatest Generation: 1901–1927
                //Silent Generation: 1928–1945
                //Baby Boomers: 1946–1964
                //Generation X: 1965–1980
                //Millennials(Gen Y): 1981–1996
                //Generation Z: 1997–2012
                //Generation Alpha: 2013–2024
                //Generation Beta: 2025–2039

                Console.WriteLine("Your Generation is ");
                if (birthYear <= 1927)
                {
                    Console.WriteLine("Greatest Generation");
                }
                else if (birthYear <= 1945)
                {
                    Console.WriteLine("Silent Generation");
                }
                else if (birthYear <= 1964)
                {
                    Console.WriteLine("Baby Boomers");
                }
                else if (birthYear <= 1980)
                {
                    Console.WriteLine("Generation X");
                }
                else if (birthYear <= 1996)
                {
                    Console.WriteLine("Millennials(Gen Y)");
                }
                else if (birthYear <= 2012)
                {
                    Console.WriteLine("Generation Z");
                }
                else if (birthYear <= 2024)
                {
                    Console.WriteLine("Generation Alpha");
                }
                else
                {
                    Console.WriteLine("Generation Beta");
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("You input wrong number.");
                return;
            }


        




        }
    }
}
