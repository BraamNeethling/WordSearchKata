using NUnit.Framework;
using System;
using WordSearchKata;

namespace WordSearchKata.Tests
{
    [TestFixture]
    public class WordSearchTests
    {
        [Test]
        public void BasicTests()
        {
            //Arrange
            char[][] board = new char[][]
            {
                new[] {'A','B','C','E'},
                new[] {'S','F','C','S'},
                new[] {'A','D','E','E'}
            };

            //Act & Assert
            Assert.That(WordSearch.Exists(board, "ABCCED"), Is.True);
            Assert.That(WordSearch.Exists(board, "SEE"), Is.True);
            Assert.That(WordSearch.Exists(board, "ABCB"), Is.False);
        }

        [Test]
        public void SingleCellGrid()
        {
            //Arrange
            char[][] board = new char[][]
            {
                new[] {'A'}
            };

            //Act & Assert
            Assert.That(WordSearch.Exists(board, "A"), Is.True);
            Assert.That(WordSearch.Exists(board, "B"), Is.False);
        }

        [Test]
        public void WordLongerThanGrid()
        {
            //Arrange
            char[][] board = new char[][]
            {
                new[] {'A','B'},
                new[] {'C','D'}
            };

            //Act & Assert
            Assert.That(WordSearch.Exists(board, "ABCDE"), Is.False);
        }

        [Test]
        public void MultipleStartingPoints()
        {
            //Arrange
            char[][] board = new char[][]
            {
                new[] {'A','A','A','A'},
                new[] {'A','A','A','A'},
                new[] {'A','A','A','A'}
            };

            //Act & Assert
            Assert.That(WordSearch.Exists(board, "AAAA"), Is.True);
        }

        [Test]
        public void PathCannotReuseCell()
        {
            //Arrange
            char[][] board = new char[][]
            {
                new[] {'A','B'},
                new[] {'C','D'}
            };

            //Act & Assert
            Assert.That(WordSearch.Exists(board, "ABA"), Is.False);
        }
    }
}
