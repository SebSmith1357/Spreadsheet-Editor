// <copyright file="PowerOperatorNode.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CptS321
{
    /// <summary>
    /// The class for power nodes.
    /// </summary>
    public class PowerOperatorNode : OperatorNode
    {
        /// <summary>
        /// Gets the node's operator char.
        /// </summary>
        public static char Operator => '^';

        /// <summary>
        /// Gets the node's precedence.
        /// </summary>
        public static ushort Precedence => 2;

        /// <summary>
        /// Gets the node's associativity.
        /// </summary>
        public static Associative Associativity => Associative.Right;

        /// <summary>
        /// Evaluates the power of the children classes' evaluations.
        /// </summary>
        /// <returns>The evaluated value.</returns>
        public override double Evaluate()
        {
            return Math.Pow(this.Left.Evaluate(), this.Right.Evaluate());
        }
    }
}
