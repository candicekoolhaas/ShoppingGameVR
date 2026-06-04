using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// add the UXF namespace
using UXF;

public class ExperimentGenerator : MonoBehaviour
{
    // generate the blocks and trials for the session.
    // the session is passed as an argument by the event call.
    public void Generate(Session session)
    {
        // generate a single block with 10 trials.
        int nPractice = session.settings.GetInt("practice_ntrials");
        Block practice = session.CreateBlock(nPractice);
        practice.settings.SetValue("vmr_angle", 0);
        practice.settings.SetValue("clamped_error", false);
        practice.settings.SetValue("timeout_period", 2.0);

        int nPert = session.settings.GetInt("perturbation_ntrials");
        Block pert = session.CreateBlock(nPert);

        int nDeadapt = session.settings.GetInt("deadapt_ntrials");
        Block deadapt = session.CreateBlock(nDeadapt);
        deadapt.settings.SetValue("vmr_angle", 0);
        deadapt.settings.SetValue("clamped_error", false);
        
        //int numTrials = 10;
        //session.CreateBlock(numTrials);
    }
}