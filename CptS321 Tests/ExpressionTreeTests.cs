// <copyright file="ExpressionTreeTests.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using System.Globalization;
using CptS321;
using NUnit.Framework;

namespace CptS321_Tests
{
    /// <summary>
    /// ExpressionTree tests class.
    /// </summary>
    public class ExpressionTreeTests
    {
        /// <summary>
        /// Test for evaluating a tree with a single number.
        /// </summary>
        [Test]
        public void EvaluateSingleNumber()
        {
            ExpressionTree expressionTree = new ExpressionTree("3");
            Assert.AreEqual(expressionTree.Evaluate(), 3); // Passes if the right value was returned.
        }

        /// <summary>
        /// Test for subtracting numbers.
        /// </summary>
        [Test]
        public void EvaluateSubtractionNumbers()
        {
            ExpressionTree expressionTree = new ExpressionTree("2-1-7");
            Assert.AreEqual(expressionTree.Evaluate(), -6); // Passes if the expression was properly evaluated.
        }

        /// <summary>
        /// Test for multiplying numbers.
        /// </summary>
        [Test]
        public void EvaluateMultiplicationNumbers()
        {
            ExpressionTree expressionTree = new ExpressionTree("2*1*7");
            Assert.AreEqual(expressionTree.Evaluate(), 14); // Passes if the product was properly evaluated.
        }

        /// <summary>
        /// Test for dividing one number by two numbers.
        /// </summary>
        [Test]
        public void EvaluateDivisionNumbers()
        {
            ExpressionTree expressionTree = new ExpressionTree("(2/1)/8");
            Assert.AreEqual(expressionTree.Evaluate(), 0.25); // Passes if the value was properly evaluated.
        }

        /// <summary>
        /// Test for adding numbers together.
        /// </summary>
        [Test]
        public void EvaluateAdditionNumbers()
        {
            ExpressionTree expressionTree = new ExpressionTree("2+1+7");
            Assert.AreEqual(expressionTree.Evaluate(), 10); // Passes if the sum was properly evaluated.
        }

        /// <summary>
        /// Test for evaluating word variable names and adding them together.
        /// </summary>
        [Test]
        public void EvaluateWordVariableNames()
        {
            ExpressionTree expressionTree = new ExpressionTree("B+Fish+D");
            expressionTree.SetVariable("B", 7);
            expressionTree.SetVariable("Fish", 1);
            expressionTree.SetVariable("D", 2);
            Assert.AreEqual(expressionTree.Evaluate(), 10); // Passes if the sum was properly evaluated.
        }

        /// <summary>
        /// Test for evaluating cell coordinates-like variable names.
        /// </summary>
        [Test]
        public void EvaluateCellVariableNames()
        {
            ExpressionTree expressionTree = new ExpressionTree("B3+F1+D2");
            expressionTree.SetVariable("B3", 4);
            expressionTree.SetVariable("F1", 2);
            expressionTree.SetVariable("D2", 4);
            Assert.AreEqual(expressionTree.Evaluate(), 10); // Passes if the sum was properly evaluated.
        }

        /// <summary>
        /// Test for evaluating both cell coordinates-like variable names and normal word variable names.
        /// </summary>
        [Test]
        public void EvaluateMixedVariableNames()
        {
            ExpressionTree expressionTree = new ExpressionTree("B2+Fish+D");
            expressionTree.SetVariable("B2", 2);
            expressionTree.SetVariable("Fish", 7);
            expressionTree.SetVariable("D", 1);
            Assert.AreEqual(expressionTree.Evaluate(), 10); // Passes if the sum was properly evaluated.
        }

        /// <summary>
        /// Test for evaluating an expression of 1 value (should give an error).
        /// </summary>
        [Test]
        public void EvaluateSingleOperator()
        {
            bool exceptionThrown = false;
            try
            {
                ExpressionTree expressionTree = new ExpressionTree("/");
                double evaluatedValue = expressionTree.Evaluate();
            }
            catch (Exception)
            {
                exceptionThrown = true;
            }

            Assert.AreEqual(exceptionThrown, true); // Passes if an exception was thrown.
        }

        /// <summary>
        /// Test for evaluating an expression with an invalid formula.
        /// </summary>
        [Test]
        public void EvaluateMismatchedOperators()
        {
            bool exceptionThrown = false;
            try
            {
                ExpressionTree expressionTree = new ExpressionTree("2+3++");
                double evaluatedValue = expressionTree.Evaluate();
            }
            catch (Exception)
            {
                exceptionThrown = true;
            }

            Assert.AreEqual(exceptionThrown, true); // Passes if an exception was thrown.
        }

        /// <summary>
        /// Test for evaluating an expression with an invalid expression.
        /// </summary>
        [Test]
        public void EvaluateInvalidExpression()
        {
            bool exceptionThrown = false;
            try
            {
                ExpressionTree expressionTree = new ExpressionTree("2+3+");
                double evaluatedValue = expressionTree.Evaluate();
            }
            catch (Exception e)
            {
                if (e.Message == "ERROR: Invalid expression")
                {
                    exceptionThrown = true;
                }
            }

            Assert.AreEqual(exceptionThrown, true); // Passes if an exception was thrown.
        }

        /// <summary>
        /// Test for evaluating an expression with an empty expression.
        /// </summary>
        [Test]
        public void EvaluateEmptyExpression()
        {
            ExpressionTree expressionTree = new ExpressionTree(string.Empty);
            Assert.AreEqual(expressionTree.Evaluate(), 0); // Passes if the value was properly evaluated.
        }

        /// <summary>
        /// Test for evaluating expressions with mixed operators.
        /// </summary>
        [Test]
        public void EvaluateMixedOperators()
        {
            ExpressionTree expressionTree = new ExpressionTree("3+7/14-1*2");
            Assert.AreEqual(expressionTree.Evaluate(), 1.5); // Passes if the value was properly evaluated.
        }

        /// <summary>
        /// Test for evaluating expressions with parentheses.
        /// </summary>
        [Test]
        public void EvaluateMixedOperatorsParentheses()
        {
            ExpressionTree expressionTree = new ExpressionTree("3.85+(3*(2+4/2-1)+4)*2");
            Assert.AreEqual(expressionTree.Evaluate(), 29.85); // Passes if the sum was properly evaluated.
        }

        /// <summary>
        /// Test for evaluating expressions with mismatchedparentheses.
        /// </summary>
        [Test]
        public void EvaluateMixedOperatorsMismatchedParentheses()
        {
            bool exceptionThrown = false;
            try
            {
                ExpressionTree expressionTree = new ExpressionTree("3.85+(3*(2+4/2-1+4)*2");
                expressionTree.Evaluate();
            }
            catch (Exception e)
            {
                if (e.Message == "ERROR: Invalid expression")
                {
                    exceptionThrown = true;
                }
            }

            Assert.AreEqual(exceptionThrown, true);
        }

        /// <summary>
        /// Test for evaluating expressions with mixed operators and variables.
        /// </summary>
        [Test]
        public void EvaluateMixedOperatorsVariables()
        {
            ExpressionTree expressionTree = new ExpressionTree("a/C3-Bravo*2");
            expressionTree.SetVariable("a", 9);
            expressionTree.SetVariable("Bravo", -2);
            expressionTree.SetVariable("C3", 3);
            Assert.AreEqual(expressionTree.Evaluate(), 7); // Passes if the sum was properly evaluated.
        }

        /// <summary>
        /// Test for evaluating expressions with parentheses and variables.
        /// </summary>
        [Test]
        public void EvaluateMixedOperatorsParenthesesVariables()
        {
            ExpressionTree expressionTree = new ExpressionTree("A1*(1+Hello*2)-2");
            expressionTree.SetVariable("A1", -1);
            expressionTree.SetVariable("Hello", 3);
            Assert.AreEqual(expressionTree.Evaluate(), -9); // Passes if the sum was properly evaluated.
        }
    }
}