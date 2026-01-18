// <copyright file="OperatorNode.cs" company="Sebastian Smith-11623369">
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
    /// The class of binary operator nodes.
    /// </summary>
    public abstract class OperatorNode : ExpressionTreeNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OperatorNode"/> class.
        /// </summary>
        public OperatorNode()
        {
            this.Left = null;
            this.Right = null;
        }

        /// <summary>
        /// The associative enum.
        /// </summary>
        public enum Associative
        {
            /// <summary>
            /// The right node.
            /// </summary>
            Right,

            /// <summary>
            /// The left node.
            /// </summary>
            Left,
        }

        /// <summary>
        /// Gets or sets the left child of the binary operator node.
        /// </summary>
        public ExpressionTreeNode Left
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the right child of the binary operator node.
        /// </summary>
        public ExpressionTreeNode Right
        {
            get; set;
        }
    }
}