using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem_3
{
    abstract class WalkTheDog
    {
        protected WalkTheDog walkthedog;

        public void SetWalkTheDog(WalkTheDog walkthedog)
        {
            this.walkthedog = walkthedog;
        }

        public abstract void HandleRequest();
    }

    class Son : WalkTheDog
    {
        public bool IsBusyAtSchool { get; set; }
        public override void HandleRequest()
        {
            if (!IsBusyAtSchool)
            {
                Console.WriteLine("Син пішов вигулювати собаку");
            }
            else
            {
                Console.WriteLine("Син у школі, того просить маму вигуляти собаку");
                walkthedog.HandleRequest();
            }
        }
    }

    class Mom : WalkTheDog
    {
        public bool CanWalk { get; set; }
        public override void HandleRequest()
        {
            if (CanWalk)
            {
                Console.WriteLine("Мама пішла вигулювати собаку");
            }
            else
            {
                Console.WriteLine("Мама зайнята, того просить тата вигулюти собаку");
                walkthedog.HandleRequest();
            }
        }
    }
    class Dad : WalkTheDog
    {
        public override void HandleRequest()
        {
            Console.WriteLine("Тато пішов вигулювати пса ");
        }
    }
}
