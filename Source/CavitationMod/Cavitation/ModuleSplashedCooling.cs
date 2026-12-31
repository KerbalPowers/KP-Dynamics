using System;
using System.Collections.Generic;
using UnityEngine;
using Caviation;

namespace Cavitation
{
    public class ModuleSplashedCooling : PartModule
    {
        // Ambient radiator for core heat while the vessel splashed

        const double unitsPerKW = 50;       
        const double partCoolingRate = 0.01; 

        [KSPField] public float maxCooling = 500f; 

        List<ModuleCoreHeat> cores;

        public override void OnStart(StartState state)
        {
            cores = part.FindModulesImplementing<ModuleCoreHeat>();
        }

        public void FixedUpdate()
        {
            if (!HighLogic.LoadedSceneIsFlight || vessel == null || cores == null) return;

            if (!vessel.Splashed) return;

            CoolCores();
            CoolPart();
        }

        private void CoolCores()
        {
            double budget = maxCooling * unitsPerKW * TimeWarp.fixedDeltaTime;

            foreach (ModuleCoreHeat core in cores)
            {
                // Only take heat above the goal so the core stays at its most efficient temperature
                double goalEnergy = part.thermalMass * (core.CoreTempGoal + core.CoreTempGoalAdjustment);
                double excess = core.CoreThermalEnergy - goalEnergy;
                if (!(excess > 0)) continue; 

                double removed = Math.Min(excess, budget);
                core.AddEnergyToCore(-removed);
                budget -= removed;
            }
        }

        private void CoolPart()
        {
            // Bring the part itself towards the outside temperature
            if (vessel.packed || vessel.externalTemperature <= 0) return;

            double excess = part.temperature - vessel.externalTemperature;
            if (excess > 0) part.AddThermalFlux(-excess * part.thermalMass * partCoolingRate);
        }
    }
}
