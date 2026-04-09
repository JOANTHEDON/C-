using System.Diagnostics;

namespace Enums
{
    internal class Program
    {
        public enum PlayerAction {
            NoEnemy,
            NoPathToEnemy,
            MovingTowardEnemy,
            AttackingEnemy
        }

        private enum State {
            LookingForEnemy,
            MovingToEnemy,
            AttackingEnemy,
        }

        public enum TutorialStage {
            Stage_1, Stage_2, Stage_3
        }

        private State state;
        
        private void HandleState() {
            switch (state) {
                case State.LookingForEnemy:
                    //PlaySearchingLogic
                    break;

                case State.MovingToEnemy:
                    //PlayingMovingToEnemy
                    break;
                
                case State.AttackingEnemy:
                    //AttackingEnemy
                    break;
            }
        }
        private PlayerAction GetNextPlayerAction() {
            if (!PlayerHasEnemy()) {
                return PlayerAction.NoEnemy;
            }
            if (!HasPathToEnemy()) {
                return PlayerAction.NoPathToEnemy;
            }
            if (MovingTowardEnemy()) {
                return PlayerAction.MovingTowardEnemy;
            }
            return PlayerAction.AttackingEnemy;
        }
        private bool MovingTowardEnemy() {
            return HasPathToEnemy()  && PlayerHasEnemy();
        }
        private bool HasPathToEnemy() {
            return false;
        }

        private bool PlayerHasEnemy() {
            return false;
        }
        static void Main(string[] args){
            PlayerAction playerAction = PlayerAction.NoPathToEnemy;
            Console.WriteLine((PlayerAction)2);

            TutorialStage tutorialStage = TutorialStage.Stage_1;
            tutorialStage++;
            string tutorialStageString = tutorialStage.ToString();

            Console.WriteLine(Enum.Parse<TutorialStage>(tutorialStageString));

            foreach (TutorialStage tutorialStage1 in Enum.GetValues(typeof(TutorialStage))) {
                if (tutorialStage1.Equals(TutorialStage.Stage_2)) {
                    continue;
                }
                Console.WriteLine(tutorialStage1);
            }

        }
    }
}
