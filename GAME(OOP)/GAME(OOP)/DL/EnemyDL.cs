using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GAME_OOP_.DL
{
    public abstract class EnemyDL:CharactersDL
    {
        public virtual void Move() { }
        public virtual void Collisions() { }

    }
}
