// <copyright file="Program.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CptS321;

namespace ExpressionTreeConsoleApplication
{
    /// <summary>
    /// Console app program class.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Console app main function.
        /// </summary>
        /// <param name="args">Main function argument strings.</param>
        public static void Main(string[] args)
        {
            string expression = "A1+B1+C1";
            ExpressionTree expressionTree = new ExpressionTree(expression);
            bool quit = false;
            while (quit == false)
            {
                Console.WriteLine("Menu (current expression=\"{0}\")", expression); // Prints the options for the user.
                Console.WriteLine("  1 = Enter a new expression");
                Console.WriteLine("  2 = Set a variable value");
                Console.WriteLine("  3 = Evaluate tree");
                Console.WriteLine("  4 = Quit");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        Console.WriteLine("Please enter a new expression."); // Takes in a new expression from the user and creates an ExpressionTree based on it.
                        expression = Console.ReadLine();
                        try
                        {
                            expressionTree = new ExpressionTree(expression);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message); // Writes an error message if one was returned.
                        }

                        break;
                    case "2":
                        Console.WriteLine("Please enter the variable name."); // Reads in a variable name and sets the ExpressionTree's library's corresponding variable to a read-in value.
                        string variableName = Console.ReadLine();
                        Console.WriteLine("Please enter the value.");
                        string variableValueString = Console.ReadLine();
                        double variableValue = 0;
                        double.TryParse(variableValueString, out variableValue);
                        expressionTree.SetVariable(variableName, variableValue);
                        break;
                    case "3":
                        try
                        {
                            string evaluatedString = expressionTree.Evaluate().ToString(); // Tries calling the ExpressionTree's Evaluate function and writing its returned value.
                            Console.WriteLine(evaluatedString);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message); // Writes an error message if one was returned.
                        }

                        break;
                    case "4":
                        quit = true; // Sets the "quit" bool to true.
                        break;
                }
            }
        }
    }
}
