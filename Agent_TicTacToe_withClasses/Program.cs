using System;

namespace Agent_TicTacToe_withClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //////////////////////////////////////////////////////////////////////////
            // Игра с Агент х Агент
            //////////////////////////////////////////////////////////////////////////

            double alpha = 0.2;
            Random rnd = new Random(5);
            Agent agent = new Agent(rnd, "x", alpha);
            AgentO agentO = new AgentO(rnd, "o", alpha);
            int cntWin = 0;

            for (int cntGames = 0; cntGames < 200000; cntGames++)
            {
                if (cntGames == 20000)
                {
                    agent.UpdateAlpha(0.1);
                    agentO.UpdateAlpha(0.1);
                }
                if (cntGames == 70000)
                {
                    agent.UpdateAlpha(0.05);
                    agentO.UpdateAlpha(0.05);
                }
                if (cntGames == 120000)
                {
                    agent.UpdateAlpha(0.02);
                    agentO.UpdateAlpha(0.02);
                }
                if (cntGames == 170000)
                {
                    agent.UpdateAlpha(0.001);
                    agentO.UpdateAlpha(0.001);
                }

                Game game = new Game(agent, agentO, rnd);
                game.AgentXAgentPlayGame(ref cntWin);
            }

            Console.WriteLine("Главный словарь за крестики");
            agent.PrintProbabilityStateBoard();

            Console.WriteLine("Главный словарь за нолики");
            agentO.PrintProbabilityStateBoard();

            cntWin = 0;
            Console.WriteLine("После обучения:");
            for (int cntGames = 0; cntGames < 30; cntGames++)
            {
                var gameAfterTraining = new Game(agent, agentO, rnd);
                gameAfterTraining.AgentXAgentPlayGameWithoutTraining(ref cntWin);
            }
            Console.WriteLine("Крестики выиграли {0} раз", cntWin);

            //////////////////////////////////////////////////////////////////////////
            // Игра с оппонентом "неумехой"
            //////////////////////////////////////////////////////////////////////////

            //double alpha = 0.5;
            //Random rnd = new Random();
            //Agent agent = new Agent(rnd, "x", alpha);
            //Opponent opponent = new Opponent(rnd, "o");
            //int cntWin = 0;

            //for (int cntGames = 0; cntGames < 200000; cntGames++)
            //{
            //    if (cntGames == 100000)
            //        agent.UpdateAlpha(0.05);

            //    Game game = new Game(agent, opponent, rnd);
            //    game.PlayGame(ref cntWin);
            //}

            //Console.WriteLine("Главный словарь");
            //agent.PrintProbabilityStateBoard();

            //cntWin = 0;
            //Console.WriteLine("После обучения:");
            //for (int cntGames = 0; cntGames < 100; cntGames++)
            //{
            //    var gameAfterTraining = new Game(agent, opponent, rnd);
            //    gameAfterTraining.PlayGameWithoutTraining(ref cntWin);
            //}
            //Console.WriteLine("Крестики выиграли {0} раз", cntWin);

            //////////////////////////////////////////////////////////////////////////
            // Игра с вводом через консоль
            //////////////////////////////////////////////////////////////////////////

            //double alpha = 0.5;
            //Random rnd = new Random();
            //Agent agent = new Agent(rnd, "x", alpha);
            //Opponent opponent = new Opponent(rnd, "o");
            //int cntWin = 0;

            //for (int cntGames = 0; cntGames < 200000; cntGames++)
            //{
            //    if (cntGames == 100000)
            //        agent.UpdateAlpha(0.05);

            //    Game game = new Game(agent, opponent, rnd);
            //    game.PlayGame(ref cntWin);
            //}

            //Console.WriteLine("Главный словарь");
            //agent.PrintProbabilityStateBoard();

            //cntWin = 0;
            //Console.WriteLine("После обучения:");
            //for (int cntGames = 0; cntGames < 10; cntGames++)
            //{
            //    var gameAfterTraining = new Game(agent, opponent, rnd);
            //    gameAfterTraining.PlayGameWithoutTrainingHUMAN(ref cntWin);
            //}
            //Console.WriteLine("Крестики выиграли {0} раз", cntWin);
        }
    }
}
