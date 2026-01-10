using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NaughtsCrossesBackend.Entities;

namespace NaughtsCrossesBackend.Services
{
    public static class Evaluator
    {
        public static string evaluateGame(this string[] gameBoard)
        {
            if (gameBoard[0] == gameBoard[1] && gameBoard[0] == gameBoard[2]) // row 1
            {
                if (gameBoard[0] != "")
                    return gameBoard[0];
            }

            if (gameBoard[3] == gameBoard[4] && gameBoard[3] == gameBoard[5]) // row 2
            {
                if (gameBoard[3] != "")
                    return gameBoard[3];
            }

            if (gameBoard[6] == gameBoard[7] && gameBoard[6] == gameBoard[8]) // row 3
            {
                if (gameBoard[6] != "")
                    return gameBoard[6];
            }

            if (gameBoard[0] == gameBoard[3] && gameBoard[0] == gameBoard[6]) // col 1
            {
                if (gameBoard[0] != "")
                    return gameBoard[0];
            }

            if (gameBoard[1] == gameBoard[4] && gameBoard[1] == gameBoard[7]) // col 2
            {
                if (gameBoard[1] != "")
                    return gameBoard[1];
            }

            if (gameBoard[2] == gameBoard[5] && gameBoard[2] == gameBoard[8]) // col 3
            {
                if (gameBoard[2] != "")
                    return gameBoard[2];
            }

            if (gameBoard[0] == gameBoard[4] && gameBoard[0] == gameBoard[8]) // diag 1
            {
                if (gameBoard[0] != "")
                    return gameBoard[0];
            }

            if (gameBoard[2] == gameBoard[4] && gameBoard[2] == gameBoard[6]) // diag 2
            {
                if (gameBoard[2] != "")
                    return gameBoard[2];
            }

            int filled = 0;
            for (int i = 0; i < gameBoard.Length; i++)
            {
                if (gameBoard[i] != "")
                    filled += 1;
            }

            // if every square is filled and none of the win conditions are met return D for Draw
            if (filled >= 9)
                return "D";

            return "";
        }

        public static void runAgent(this string[] gameBoard)
        {
            // TODO: Add code to make it work with Os and Xs as the Agent 
            int filled = 0;
            for (int i = 0; i < gameBoard.Length; i++)
            {
                if (gameBoard[i] != "")
                    filled += 1;
            }
            
            if (filled == 9)
            {
                return;
            }

            Node head = new Node('M', filled, -1, gameBoard, -10000, 10000);
            int move = head.search()[0];
            gameBoard[move] = "O";
        }

        public static int calcUtility(this string[] currentGameBoard)
        {
            int utility = 0;

            if (currentGameBoard[0] == currentGameBoard[1] && currentGameBoard[0] == currentGameBoard[2])
            {
                if (currentGameBoard[0] == "O")
                    utility += 12;
                else
                    utility += -15;
            }
            if (currentGameBoard[3] == currentGameBoard[4] && currentGameBoard[3] == currentGameBoard[5])
            {
                if (currentGameBoard[3] == "O")
                    utility += 10;
                else
                    utility += -12;
            }
            if (currentGameBoard[6] == currentGameBoard[7] && currentGameBoard[6] == currentGameBoard[8])
            {
                if (currentGameBoard[6] == "O")
                    utility += 12;
                else
                    utility += -15;
            }
            if (currentGameBoard[0] == currentGameBoard[3] && currentGameBoard[0] == currentGameBoard[6])
            {
                if (currentGameBoard[0] == "O")
                    utility += 12;
                else
                    utility += -15;
            }
            if (currentGameBoard[1] == currentGameBoard[4] && currentGameBoard[1] == currentGameBoard[7])
            {
                if (currentGameBoard[1] == "O")
                    utility += 10;
                else
                    utility += -12;
            }
            if (currentGameBoard[2] == currentGameBoard[5] && currentGameBoard[2] == currentGameBoard[8])
            {
                if (currentGameBoard[2] == "O")
                    utility += 12;
                else
                    utility += -15;
            }
            if (currentGameBoard[0] == currentGameBoard[4] && currentGameBoard[0] == currentGameBoard[8])
            {
                if (currentGameBoard[0] == "O")
                    utility += 10;
                else
                    utility += -10;
            }
            if (currentGameBoard[2] == currentGameBoard[4] && currentGameBoard[2] == currentGameBoard[6]){
                if (currentGameBoard[2] == "O")
                    utility += 10;
                else
                    utility += -10;
            }

            return utility;
        }
    }
    
    public class Node
    {
        char nodeType;
        int filled;
        int move;
        string[] gameBoard;
        int alpha;
        int beta;

        public Node(char nodeType, int filled, int move, string[] gameBoard, int alpha, int beta)
        {
            this.nodeType = nodeType;
            this.filled = filled;
            this.move = move;
            this.gameBoard = gameBoard;
            this.alpha = alpha;
            this.beta = beta;

        }

        public int[] search()
        {
            if (filled >= 9)
            {
                int[] result = { move, gameBoard.calcUtility() };
                return result;
            }

            if (nodeType == 'M')
                return Max();
            else
                return Min();
        }

        public int[] Max()
        {
            int i = 0;
            int[]? searchResult = null;
            int totalUtility = 0;

            for (int j = 0; j < 9 - filled; j++)
            {
                while (this.gameBoard[i] != "")
                    i++;

                string[] newBoard = (string[])gameBoard.Clone();
                newBoard[i] = "O";
                Node child = new Node('n', filled + 1, i, newBoard, this.alpha, this.beta);
                int[] result = child.search();
                totalUtility += result[1];

                if (searchResult == null)
                    searchResult = result;
                else if (result[1] > searchResult[1])
                {
                    searchResult = result;
                    if (this.alpha < searchResult[1])
                        this.alpha = searchResult[1];
                    //TODO:  if alpha is greater than beta return the immediately 
                }

                i++;
            }

            if (this.move != -1)
                searchResult![0] = this.move;

            searchResult![1] = totalUtility;

            return searchResult!;
        }
        
        public int[] Min()
        {
            int i = 0;
            int[]? searchResult = null;

            for (int j = 0; j < 9 - filled; j++)
            {
                while (this.gameBoard[i] != "")
                    i++;

                string[] newBoard = (string[])gameBoard.Clone();
                newBoard[i] = "X";
                Node child = new Node('M', filled + 1, i, newBoard, this.alpha, this.beta);
                int[] result = child.search();

                if (searchResult == null)
                    searchResult = result;
                else if (result[1] < searchResult[1])
                {
                    searchResult = result;
                    if (this.beta > searchResult[1])
                        this.beta = searchResult[1];
                    //TODO:  if alpha is greater than beta return the immediately 
                }

                i++;
            }

            if (this.move != -1)
                searchResult![0] = this.move;

            return searchResult!;
        }
    }
}