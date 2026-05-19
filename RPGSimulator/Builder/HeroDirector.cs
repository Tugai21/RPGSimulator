using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGSimulator.Builder
{
    public class HeroDirector
    {
        public void Construct(HeroBuilder builder, string name)
        {
            builder.SetName(name);
            builder.BuildStats();
        }
    }
}
