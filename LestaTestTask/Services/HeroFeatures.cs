using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Services
{
    public class HeroFeatures
    {
        public Dictionary<int, List<IFeature>> FeaturesByLevel { get; } = new();

        public void AddFeature(int level, IFeature feature)
        {
            if (!FeaturesByLevel.ContainsKey(level))
                FeaturesByLevel[level] = new List<IFeature>();

            FeaturesByLevel[level].Add(feature);
        }

    }

}
